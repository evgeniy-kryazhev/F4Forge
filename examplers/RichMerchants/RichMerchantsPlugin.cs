using F4Forge.Configuration;
using F4Forge.Net.Inventory.Queries;
using F4Forge.Net.Logging;
using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;
using F4Forge.Net.Plugins;
using F4Forge.Net.Threading;
using F4Forge.Net.UI;
using F4Forge.Net.UI.Commands;
using F4Forge.Net.UI.Events;

namespace RichMerchants;

/// <summary>Tops up the active merchant's caps when barter opens.</summary>
public sealed class RichMerchantsPlugin : IPlugin
{
    private const uint CapsFormId = 0x0000000F;
    private const int VendorLookupAttempts = 20;
    private static readonly TimeSpan VendorLookupInterval = TimeSpan.FromMilliseconds(100);
    private static readonly TimeSpan GameThreadTimeout = TimeSpan.FromSeconds(3);
    private int _barterVersion;

    /// <inheritdoc />
    public Task StartAsync(PluginContext context, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var minimumCaps = context.Config.Bind("Merchants", "MinimumCaps", 5000,
            new ConfigDescription("Minimum caps for the active merchant when barter opens. Set to 0 to disable.",
                new AcceptableValueRange<int>(0, 50_000)));
        var barter = new GameBarterMenu(context);
        var gameThread = new GameThread(context);

        context.Subscribe<MenuChangedEvent>((menu, token) =>
        {
            if (menu.MenuName != "BarterMenu")
            {
                return Task.CompletedTask;
            }
            var version = Interlocked.Increment(ref _barterVersion);
            // Return from the engine's menu callback before querying or mutating the inventory.
            return menu.Opening ? Task.Run(() => TopUpOnOpenAsync(version, token), token) : Task.CompletedTask;
        });
        context.LogInfo($"Listening for BarterMenu openings (MinimumCaps = {minimumCaps.Value}).");
        return Task.CompletedTask;

        async Task TopUpOnOpenAsync(int version, CancellationToken token)
        {
            if (!IsCurrentBarter(version))
            {
                return;
            }
            context.LogInfo("BarterMenu opened; checking the active merchant inventory.");
            using var dispatch = CancellationTokenSource.CreateLinkedTokenSource(token);
            for (var attempt = 0; attempt < VendorLookupAttempts && IsCurrentBarter(version); attempt++)
            {
                dispatch.CancelAfter(GameThreadTimeout);
                try
                {
                    if (await gameThread.RunAsync(
                        () => TryTopUp(context, barter, minimumCaps.Value, version, dispatch.Token), dispatch.Token)
                        .ConfigureAwait(false))
                    {
                        return;
                    }
                }
                catch (OperationCanceledException) when (!token.IsCancellationRequested)
                {
                    if (IsCurrentBarter(version))
                    {
                        context.LogWarning("Timed out waiting for the game thread to check the merchant inventory.");
                    }
                    return;
                }
                dispatch.CancelAfter(Timeout.InfiniteTimeSpan);
                if (attempt + 1 < VendorLookupAttempts)
                {
                    await Task.Delay(VendorLookupInterval, token).ConfigureAwait(false);
                }
            }
            if (IsCurrentBarter(version))
            {
                context.LogWarning("BarterMenu did not report an active merchant inventory after opening.");
            }
        }
    }

    private bool IsCurrentBarter(int version) => version == Volatile.Read(ref _barterVersion);

    // Return false only while the current opening has no inventory reference yet.
    private bool TryTopUp(PluginContext context, GameBarterMenu barter, int target, int version,
        CancellationToken cancellationToken)
    {
        if (!IsCurrentBarter(version))
        {
            return true;
        }
        if (target == 0)
        {
            context.LogInfo("Merchant top-ups are disabled (MinimumCaps = 0).");
            return true;
        }
        if (barter.GetActiveBarterVendor()?.VendorContainerFormId is not uint containerId)
        {
            return false;
        }

        var objects = new GameObjects(context.Messages);
        var caps = objects.Query(new FormById<Form>(CapsFormId));
        if (caps?.Snapshot.Type != "MISC")
        {
            context.LogWarning("Could not resolve Caps001 in Fallout4.esm.");
            return true;
        }
        var container = objects.Query(new FormById<Reference>(containerId));
        if (container is null)
        {
            context.LogWarning($"Could not resolve active merchant inventory {containerId:X8}.");
            return true;
        }

        var query = new GetItemCount(container, caps);
        if (context.Messages.Query(query) is not uint balance)
        {
            context.LogWarning($"Could not read the cap balance of merchant inventory {containerId:X8}.");
            return true;
        }
        if (balance >= target)
        {
            context.LogInfo($"Merchant inventory {containerId:X8} has {balance} caps; minimum is {target}.");
            return true;
        }

        cancellationToken.ThrowIfCancellationRequested();
        if (!IsCurrentBarter(version))
        {
            return true;
        }

        var change = context.Messages.Execute(new AddBarterVendorCaps(containerId, target - (int)balance));
        if (change is null)
        {
            return false;
        }
        if (change.VendorCapsAfter >= target)
        {
            context.LogInfo($"Topped up merchant inventory {containerId:X8} from {change.VendorCapsBefore} " +
                $"to {change.VendorCapsAfter} caps; open trade has {change.TradeCapsAfter} caps.");
        }
        else
        {
            context.LogWarning($"Could not confirm the cap top-up for merchant inventory {containerId:X8}: " +
                $"before {change.VendorCapsBefore}, after {change.VendorCapsAfter}, target {target}.");
        }
        if (!change.TradeRefreshed && change.VendorCapsAfter > change.VendorCapsBefore && IsCurrentBarter(version))
        {
            context.LogWarning($"Could not refresh the open trade for merchant inventory {containerId:X8}.");
        }
        return true;
    }

    /// <inheritdoc />
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;
}
