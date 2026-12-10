using F4Forge.Net.Diagnostics;
using F4Forge.Net.Plugins;

namespace F4Forge.Net.Events;

internal sealed class AsyncNotification<T> : IDisposable, IConcurrentDisposal
{
    private readonly PluginLifetime _delivery = new();
    private readonly PluginLifetime _owner;
    private Func<T, CancellationToken, Task>? _handler;
    private readonly string? _pluginId;
    private readonly string _name;
    private readonly Action<DiagnosticRecord> _record;
    private readonly Action<string> _report;
    private readonly CancellationTokenRegistration _shutdown;
    private IDisposable? _subscription;

    internal AsyncNotification(PluginLifetime owner, string name, Func<T, CancellationToken, Task> handler,
        Func<Action<T>, IDisposable> subscribe, Action<DiagnosticRecord> record, Action<string> report)
    {
        _owner = owner;
        _handler = handler;
        _pluginId = DiagnosticTrace.CurrentOwner;
        _name = name;
        _record = record;
        _report = report;
        _shutdown = owner.Token.Register(_delivery.Close);
        try
        {
            // Cancellation callbacks registered by the plugin also belong to its
            // lifetime, even when the notification itself has already finished.
            _ = owner.Run(() => _delivery.Completion);
            _subscription = subscribe(Invoke);
        }
        catch
        {
            _shutdown.Dispose();
            _delivery.Close();
            throw;
        }
    }

    private void Invoke(T value)
    {
        var handler = Volatile.Read(ref _handler);
        if (handler is null)
        {
            return;
        }
        try
        {
            // Both lifetimes reserve the callback before its synchronous prefix.
            // DeliverAsync observes failures before the owner releases its lease.
            _ = _owner.Run(() => DeliverAsync(value, handler));
        }
        catch (ObjectDisposedException)
        {
            // Unsubscription won the race against a captured publisher snapshot.
        }
    }

    private async Task DeliverAsync(T value, Func<T, CancellationToken, Task> handler)
    {
        try
        {
            await _delivery.Run(() => DiagnosticTrace.RunAsync(_pluginId, "event.handle.async", _name, _record,
                () => handler(value, _delivery.Token), _delivery.Token)).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (_delivery.Token.IsCancellationRequested)
        {
        }
        catch (ObjectDisposedException) when (_delivery.Token.IsCancellationRequested)
        {
        }
        catch (Exception exception)
        {
            try
            {
                _report($"Plugin '{_pluginId}', async event '{_name}': {exception}");
            }
            catch
            {
                // Error reporting must not create an unobserved task failure.
            }
        }
    }

    public void Dispose()
    {
        var subscription = Volatile.Read(ref _subscription);
        try
        {
            StopDelivery();
            subscription?.Dispose();
        }
        finally
        {
            Volatile.Write(ref _subscription, null);
            _shutdown.Dispose();
        }
    }

    void IConcurrentDisposal.JoinDisposal()
    {
        StopDelivery();
        (Volatile.Read(ref _subscription) as IConcurrentDisposal)?.JoinDisposal();
    }

    private void StopDelivery()
    {
        Interlocked.Exchange(ref _handler, null);
        _delivery.Close();
    }
}
