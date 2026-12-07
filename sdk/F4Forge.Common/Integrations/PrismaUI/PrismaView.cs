using System.Diagnostics.CodeAnalysis;
using System.Text;
using F4Forge.Bridge;
using Api = F4Forge.Bridge.Generated.Bindings.PRISMA_UI_FLAT_API;
using Data = F4Forge.Bridge.Generated.NativeData.PRISMA_UI_FLAT_API;
using Feature = F4Forge.Bridge.Generated.NativeEnums.PRISMA_UI_FLAT_API__ApiFeature;
using Health = F4Forge.Bridge.Generated.NativeEnums.PRISMA_UI_FLAT_API__ViewHealth;
using Host = F4Forge.Bridge.Bridge;
using Layouts = F4Forge.Bridge.Generated.NativeLayouts;
using RuntimeState = F4Forge.Bridge.Generated.NativeEnums.PRISMA_UI_FLAT_API__RuntimeState;

namespace F4Forge.Integrations.PrismaUI;

/// <summary>An HTML view owned by the plugin. Use it on the game thread and dispose it in IPlugin.Stop.</summary>
public sealed class PrismaView : IDisposable
{
    private static long _nextActionId;
    private readonly NativeValue _core;
    private readonly ulong _handle;
    private readonly Dictionary<string, IDisposable> _actions = new(StringComparer.Ordinal);
    private IDisposable? _readySubscription;
    private bool _disposed;

    private PrismaView(NativeValue core, ulong handle)
    {
        _core = core;
        _handle = handle;
    }

    /// <summary>Opens a page relative to Data/PrismaUI_F4/views. Returns false if the provider or its bridge routes are unavailable, or the page cannot be created.</summary>
    /// <param name="page">A relative path such as MyPlugin/index.html.</param>
    /// <param name="view">The opened view, or null on failure.</param>
    /// <param name="onReady">Optional setup invoked once when JavaScript is available.</param>
    /// <returns>True when the view was created and is still open.</returns>
    public static unsafe bool TryOpen(string page, [NotNullWhen(true)] out PrismaView? view,
        Action<PrismaView>? onReady = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(page);
        if (Path.IsPathRooted(page) || page.Contains(':') || page.Split('/', '\\').Contains(".."))
        {
            throw new ArgumentException("Expected a path relative to PrismaUI_F4/views.", nameof(page));
        }
        var path = Utf8(page);
        view = null;
        try
        {
            if ((RuntimeState)Api.GetRuntimeState() != RuntimeState.Ready)
            {
                return false;
            }
        }
        catch (MissingMethodException)
        {
            // Older F4Forge hosts do not publish the generated PrismaUI routes.
            return false;
        }

        var core = Api.CoreAPI.Create();
        PrismaView? opened = null;
        try
        {
            var size = (uint)Layouts.PRISMA_UI_FLAT_API__CoreAPI.Size;
            var version = Data.Get_CoreApiVersion();
            if (!Api.GetAPI((uint)Feature.Core, version, core.Address, size) ||
                Data.CoreAPI.Get_structSize(core.Address) < size || Data.CoreAPI.Get_apiVersion(core.Address) < version)
            {
                return false;
            }
            ulong handle;
            fixed (byte* pointer = path)
            {
                handle = Api.CoreAPI.CreateView(core.Address, (nint)pointer, onReady is not null);
            }
            if (handle == 0)
            {
                return false;
            }
            opened = new PrismaView(core, handle);
            opened.Show();
            if (onReady is not null)
            {
                opened.WhenReady(onReady);
            }
            if (opened._disposed)
            {
                return false;
            }
            view = opened;
            return true;
        }
        finally
        {
            if (opened is null)
            {
                core.Dispose();
            }
            else if (view is null)
            {
                opened.Dispose();
            }
        }
    }

    private void WhenReady(Action<PrismaView> setup)
    {
        void RunOnce()
        {
            if (_disposed || _readySubscription is null)
            {
                return;
            }
            _readySubscription.Dispose();
            _readySubscription = null;
            setup(this);
        }

        _readySubscription = Host.On<Host.NativeCallback>(Api.CoreAPI.CreateViewCallback1, (_, call) =>
        {
            if (call.Arguments.Span[0] == _handle)
            {
                RunOnce();
            }
        });
        // The page may already have become ready inside CreateView or Show.
        var health = (Health)Api.CoreAPI.GetViewHealth(_core.Address, _handle);
        if (health is Health.kDomReady or Health.kLive)
        {
            RunOnce();
        }
    }

    /// <summary>Shows the page.</summary>
    public void Show() => Api.CoreAPI.Show(_core.Address, _handle);

    /// <summary>Returns input to the game and hides the page.</summary>
    public void Hide()
    {
        if (Api.CoreAPI.HasFocus(_core.Address, _handle))
        {
            Api.CoreAPI.Unfocus(_core.Address, _handle);
        }
        Api.CoreAPI.Hide(_core.Address, _handle);
    }

    /// <summary>Requests keyboard and mouse input for this view.</summary>
    /// <param name="pauseGame">Whether to pause gameplay while focused.</param>
    /// <returns>Whether PrismaUI granted focus.</returns>
    public bool Focus(bool pauseGame = false) => Api.CoreAPI.Focus(_core.Address, _handle, pauseGame, false);

    /// <summary>Calls a named JavaScript function in a ready page.</summary>
    /// <param name="functionName">The function exposed by the page.</param>
    /// <param name="argument">A UTF-8 string passed as data, including JSON if desired.</param>
    public unsafe void Call(string functionName, string argument)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(functionName);
        fixed (byte* name = Utf8(functionName))
        fixed (byte* value = Utf8(argument))
        {
            Api.CoreAPI.InteropCall(_core.Address, _handle, (nint)name, (nint)value);
        }
    }

    /// <summary>Registers a named JavaScript action on a ready page. The handler runs on the game thread until the view is disposed.</summary>
    /// <param name="functionName">The name JavaScript calls.</param>
    /// <param name="handler">The action to invoke.</param>
    /// <returns>Whether PrismaUI supports and accepted the binding.</returns>
    public unsafe bool BindAction(string functionName, Action handler)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        ArgumentException.ThrowIfNullOrWhiteSpace(functionName);
        ArgumentNullException.ThrowIfNull(handler);
        var nameBytes = Utf8(functionName);
        if (_actions.ContainsKey(functionName))
        {
            throw new ArgumentException("This action is already bound on this view.", nameof(functionName));
        }

        using var table = Api.GameThreadAPI.Create();
        var size = (uint)Layouts.PRISMA_UI_FLAT_API__GameThreadAPI.Size;
        var version = Data.Get_GameThreadApiVersion();
        if (!Api.GetAPI((uint)Feature.GameThread, version, table.Address, size) ||
            Data.GameThreadAPI.Get_structSize(table.Address) < size || Data.GameThreadAPI.Get_apiVersion(table.Address) < version)
        {
            return false;
        }

        // All views share the bridge event. PrismaUI returns this action's ID with each callback.
        var cookie = Interlocked.Increment(ref _nextActionId);
        var subscription = Host.On<Host.NativeCallback>(Api.GameThreadAPI.BindGameThreadUIEventCallback2, (_, call) =>
        {
            if (!_disposed && call.Arguments.Span[1] == (ulong)cookie)
            {
                handler();
            }
        });
        var bound = false;
        try
        {
            fixed (byte* name = nameBytes)
            {
                if (!Api.GameThreadAPI.BindGameThreadUIEvent(table.Address, _handle, (nint)name, true, (nint)cookie))
                {
                    return false;
                }
            }
            _actions.Add(functionName, subscription);
            bound = true;
            return true;
        }
        finally
        {
            if (!bound)
            {
                subscription.Dispose();
            }
        }
    }

    private static byte[] Utf8(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        if (text.Contains('\0'))
        {
            throw new ArgumentException("PrismaUI strings cannot contain a null character.", nameof(text));
        }
        return Encoding.UTF8.GetBytes(text + '\0');
    }

    /// <summary>Unsubscribes callbacks and destroys the native view. Safe to call more than once.</summary>
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }
        _disposed = true;
        _readySubscription?.Dispose();
        foreach (var subscription in _actions.Values)
        {
            subscription.Dispose();
        }
        _actions.Clear();
        try
        {
            Api.CoreAPI.Destroy(_core.Address, _handle);
        }
        finally
        {
            _core.Dispose();
        }
    }
}
