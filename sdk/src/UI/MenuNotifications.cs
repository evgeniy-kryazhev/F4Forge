namespace F4Forge.UI;

using F4Forge.Bridge;

internal sealed class MenuNotifications(Func<nint> getUI, Action<nint> observeUI)
{
    private readonly Bridge.NamedEvent<Events.MenuOpenCloseEvent> _changes = new(Events.MenuOpenCloseEvent.Name);
    private readonly Lock _retryLock = new();
    private IDisposable? _pendingRetry;

    internal void Add(EventHandler<Events.MenuOpenCloseEvent> handler)
    {
        _changes.Add(handler);
        try
        {
            Connect();
        }
        catch
        {
            _changes.Remove(handler);
            throw;
        }
    }

    internal void Remove(EventHandler<Events.MenuOpenCloseEvent> handler) => _changes.Remove(handler);

    private void Connect()
    {
        var ui = getUI();
        if (ui == 0)
        {
            // Plugin startup can precede the UI singleton. Retry on the game's menu update thread.
            lock (_retryLock)
            {
                _pendingRetry ??= Bridge.On<Events.UIAdvanceMenusFunctionCompleteEvent>(
                    Events.UIAdvanceMenusFunctionCompleteEvent.Name, OnMenusAdvanced);
            }
            return;
        }

        // Native registration is idempotent. Do not hold a managed lock while entering the event source.
        observeUI(ui);
        lock (_retryLock)
        {
            _pendingRetry?.Dispose();
            _pendingRetry = null;
        }
    }

    private void OnMenusAdvanced(object? sender, Events.UIAdvanceMenusFunctionCompleteEvent args) => Connect();
}
