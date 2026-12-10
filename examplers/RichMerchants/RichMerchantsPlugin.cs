using F4Forge.Configuration;
using F4Forge.Net.Game.Events;
using F4Forge.Net.Logging;
using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;
using F4Forge.Net.Papyrus;
using F4Forge.Net.Plugins;
using F4Forge.Net.Saves.Events;
using F4Forge.Net.Threading;

namespace RichMerchants;

/// <summary>Raises the minimum cap balance of the base game's merchant containers.</summary>
public sealed class RichMerchantsPlugin : IPlugin
{
    private const uint CapsFormId = 0x0000000F;

    // Persistent merchant reference IDs in the base game's fixed slot 00.
    private static readonly uint[] MerchantContainerIds =
    [
        0x02F5FF, 0x03D63A, 0x03EFB2, 0x056901, 0x056904, 0x062554, 0x062558, 0x06A394,
        0x06A395, 0x072014, 0x0975E7, 0x097F69, 0x0E5274, 0x0E93CE, 0x10C040, 0x130D98,
        0x130D9C, 0x1338A4, 0x1338A6, 0x1338A8, 0x1338AA, 0x1338AC, 0x1338AE, 0x1338B0,
        0x1338B2, 0x1338B4, 0x1338B7, 0x1338E6, 0x144F33, 0x14EB99, 0x157A92, 0x157AC4,
        0x157ACC, 0x157B45, 0x15DE8D, 0x15E981, 0x161F23, 0x1679C7, 0x1679CB, 0x1679CD,
        0x1679D0, 0x168977, 0x168978, 0x16A072, 0x16A7C6, 0x16AC6D, 0x16AC6F, 0x16AC71,
        0x16AC73, 0x16E916, 0x16E91A, 0x1814F6, 0x181DE7, 0x184494, 0x18A6DB, 0x18AF94,
        0x197548, 0x19754A, 0x1994D1, 0x1A45AA, 0x1A45AB, 0x1A45AD, 0x1A9615, 0x1AC6DF,
        0x1AD494, 0x1B2C14, 0x1B2C15, 0x1B2C16, 0x1B2C18, 0x1C4036, 0x1E1F3D, 0x1E8112,
        0x1FA29A, 0x22B4A4, 0x240703, 0x249861,
    ];

    private readonly SemaphoreSlim _refreshGate = new(1, 1);

    /// <inheritdoc />
    public Task StartAsync(PluginContext context, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var minimumCaps = context.Config.Bind("Merchants", "MinimumCaps", 5000,
            new ConfigDescription("Minimum caps per merchant container after starting or loading a game. Set to 0 to disable.",
                new AcceptableValueRange<int>(0, 50_000)));
        var gameThread = new GameThread(context);
        var papyrus = new GamePapyrus(context);

        Task RefreshAsync(CancellationToken token) =>
            TopUpAsync(context, gameThread, papyrus, minimumCaps, token);

        context.Subscribe<NewGameEvent>((_, token) => RefreshAsync(token));
        context.Subscribe<SaveLoadedEvent>((loaded, token) =>
            loaded.Success ? RefreshAsync(token) : Task.CompletedTask);
        return Task.CompletedTask;
    }

    private async Task TopUpAsync(PluginContext context, GameThread gameThread, GamePapyrus papyrus,
        ConfigEntry<int> minimumCaps, CancellationToken cancellationToken)
    {
        await _refreshGate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            var target = minimumCaps.Value;
            if (target == 0)
            {
                return;
            }
            var (caps, containers) = await gameThread.RunAsync(() => ResolveContainers(context), cancellationToken)
                .ConfigureAwait(false);
            if (caps is null)
            {
                context.LogWarning("Could not resolve Caps001 in Fallout4.esm.");
                return;
            }

            var toppedUp = 0;
            var alreadyAtMinimum = 0;
            var unreadable = 0;
            var unconfirmed = 0;
            var lowestBalance = int.MaxValue;
            var highestBalance = 0;
            string? firstValidRead = null;
            string? firstInvalidRead = null;
            string? firstUnconfirmedTopUp = null;
            foreach (var container in containers)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var inventory = papyrus.Object(container, "ObjectReference");
                var balance = await CallInventoryAsync(papyrus, inventory, "GetItemCount", [caps], cancellationToken)
                    .ConfigureAwait(false);
                if (balance.Kind != "int" || balance.Integer < 0)
                {
                    unreadable++;
                    firstInvalidRead ??= $"{container.FormId:X8}: {DescribeBalance(balance)}";
                    continue;
                }

                lowestBalance = Math.Min(lowestBalance, balance.Integer);
                highestBalance = Math.Max(highestBalance, balance.Integer);
                firstValidRead ??= $"{container.FormId:X8}: {balance.Integer}";
                if (balance.Integer >= target)
                {
                    alreadyAtMinimum++;
                    continue;
                }

                await CallInventoryAsync(papyrus, inventory, "AddItem", [caps, target - balance.Integer, true], cancellationToken)
                    .ConfigureAwait(false);
                var updated = await CallInventoryAsync(papyrus, inventory, "GetItemCount", [caps], cancellationToken)
                    .ConfigureAwait(false);
                if (updated.Kind == "int" && updated.Integer >= target)
                {
                    toppedUp++;
                }
                else
                {
                    unconfirmed++;
                    firstUnconfirmedTopUp ??=
                        $"{container.FormId:X8}: before {balance.Integer}, after {DescribeBalance(updated)}";
                }
            }
            var balanceRange = firstValidRead is null
                ? "unavailable"
                : $"{lowestBalance}–{highestBalance} (first: {firstValidRead})";
            context.LogInfo($"Topped up {toppedUp} of {containers.Count} merchant containers to {target} caps. " +
                $"Already at minimum: {alreadyAtMinimum}. Starting balance range: {balanceRange}.");
            if (unreadable != 0)
            {
                context.LogWarning($"GetItemCount returned an invalid cap balance for {unreadable} merchant containers " +
                    $"(first: {firstInvalidRead}).");
            }
            if (unconfirmed != 0)
            {
                context.LogWarning($"Could not confirm {unconfirmed} merchant top-ups after AddItem " +
                    $"(first: {firstUnconfirmedTopUp}).");
            }
        }
        finally
        {
            _refreshGate.Release();
        }
    }

    private static string DescribeBalance(PapyrusValue balance) =>
        balance.Kind == "int" ? balance.Integer.ToString() : $"Papyrus returned '{balance.Kind}'";

    private static async Task<PapyrusValue> CallInventoryAsync(GamePapyrus papyrus, PapyrusObject inventory,
        string function, object?[] arguments, CancellationToken cancellationToken)
    {
        try
        {
            return await papyrus.CallAsync(inventory, function, arguments, cancellationToken).ConfigureAwait(false);
        }
        catch (MessageException exception) when (!cancellationToken.IsCancellationRequested)
        {
            throw new InvalidOperationException(
                $"Papyrus ObjectReference.{function} failed for merchant container {inventory.FormId:X8} " +
                $"[{exception.Code}]: {exception.Message}", exception);
        }
    }

    private static (Form? Caps, List<Reference> Containers) ResolveContainers(PluginContext context)
    {
        var objects = new GameObjects(context.Messages);
        var caps = objects.Query(new FormById<Form>(CapsFormId));
        var containers = new List<Reference>(MerchantContainerIds.Length);
        if (caps?.Snapshot.Type != "MISC")
        {
            return (null, containers);
        }

        foreach (var containerId in MerchantContainerIds)
        {
            var form = objects.Query(new FormById<Form>(containerId));
            if (form is null || form.Snapshot.Type != "REFR" || !form.Is<Reference>())
            {
                continue;
            }
            var reference = form.As<Reference>();
            var snapshot = context.Messages.Query(new GetReferenceSnapshot(reference));
            if (objects.Query(new FormById<Form>(snapshot.BaseFormId))?.Snapshot.Type == "CONT")
            {
                containers.Add(reference);
            }
        }
        return (caps, containers);
    }

    /// <inheritdoc />
    public ValueTask DisposeAsync()
    {
        _refreshGate.Dispose();
        return ValueTask.CompletedTask;
    }
}
