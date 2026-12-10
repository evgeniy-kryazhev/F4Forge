namespace F4Forge.Net.Plugins;

internal sealed class PluginLifetime
{
    private readonly object _gate = new();
    private readonly CancellationTokenSource _cancellation = new();
    private readonly TaskCompletionSource _drained = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private readonly LinkedList<OwnedRegistration> _resources = new();
    private int _active;
    private bool _closed;
    private bool _detaching;
    private readonly Action<string> _reportError;

    internal PluginLifetime(Action<string>? reportError = null)
    {
        _reportError = reportError ?? System.Console.Error.WriteLine;
    }

    internal CancellationToken Token => _cancellation.Token;
    internal Task Completion => _drained.Task;

    internal IDisposable Enter()
    {
        var lease = new Lease(this);
        lock (_gate)
        {
            ObjectDisposedException.ThrowIf(_closed, this);
            _active++;
        }
        return lease;
    }

    internal IDisposable Own(IDisposable resource)
    {
        try
        {
            lock (_gate)
            {
                ObjectDisposedException.ThrowIf(_closed, this);
                var registration = new OwnedRegistration(this, resource);
                _resources.AddLast(registration.Node);
                return registration;
            }
        }
        catch
        {
            resource.Dispose();
            throw;
        }
    }

    internal IDisposable Own(Action dispose) => Own(new CleanupAction(dispose));

    // Reserve before invoking user code: shutdown must include the synchronous
    // prefix as well as every continuation of an accepted operation.
    internal Task Run(Func<Task> action)
    {
        var lease = Enter();
        return RunReservedAsync(action, lease);
    }

    private static async Task RunReservedAsync(Func<Task> action, IDisposable lease)
    {
        using (lease)
        {
            await action().ConfigureAwait(false);
        }
    }

    public void Close()
    {
        lock (_gate)
        {
            if (_closed)
            {
                return;
            }
            _closed = true;
            _detaching = true;
            _active++;
        }
        // User cancellation callbacks may do I/O. CancelAsync marks the token
        // immediately without running those callbacks on the engine thread.
        _ = ObserveCancellationAsync(_cancellation.CancelAsync());
        List<Exception>? failures = null;
        try
        {
            while (TakeLast() is { } registration)
            {
                try
                {
                    registration.Dispose();
                }
                catch (Exception exception)
                {
                    (failures ??= []).Add(exception);
                }
            }
        }
        finally
        {
            lock (_gate)
            {
                _detaching = false;
                SignalIfDrained();
            }
        }
        if (failures is not null)
        {
            throw new AggregateException("One or more owned resources could not be detached.", failures);
        }
    }

    private OwnedRegistration? TakeLast()
    {
        lock (_gate)
        {
            var last = _resources.Last;
            if (last is not null)
            {
                _resources.RemoveLast();
            }
            return last?.Value;
        }
    }

    private async Task ObserveCancellationAsync(Task cancellation)
    {
        try
        {
            await cancellation.ConfigureAwait(false);
        }
        catch (AggregateException exception)
        {
            try
            {
                _reportError($"Cancellation callback failed: {exception}");
            }
            catch
            {
                // A logger cannot prevent other registrations detaching.
            }
        }
        finally
        {
            Leave();
        }
    }

    public void ThrowIfClosed()
    {
        lock (_gate)
        {
            ObjectDisposedException.ThrowIf(_closed, this);
        }
    }

    private void Leave()
    {
        lock (_gate)
        {
            _active--;
            SignalIfDrained();
        }
    }

    private void SignalIfDrained()
    {
        if (_closed && !_detaching && _active == 0)
        {
            _drained.TrySetResult();
        }
    }

    private sealed class OwnedRegistration : IDisposable
    {
        private PluginLifetime? _owner;
        private IDisposable? _resource;
        private bool _disposing;

        internal OwnedRegistration(PluginLifetime owner, IDisposable resource)
        {
            _owner = owner;
            _resource = resource;
            Node = new(this);
        }

        internal LinkedListNode<OwnedRegistration> Node { get; }

        public void Dispose()
        {
            var owner = Volatile.Read(ref _owner);
            if (owner is null)
            {
                return;
            }

            IDisposable resource;
            bool first;
            lock (owner._gate)
            {
                if (_resource is null)
                {
                    return;
                }
                resource = _resource;
                first = !_disposing;
                if (first)
                {
                    _disposing = true;
                    owner._active++;
                }
            }

            if (!first)
            {
                // Only the native barrier can safely be joined from a callback
                // that the disposing thread may itself be waiting on.
                (resource as IConcurrentDisposal)?.JoinDisposal();
                return;
            }

            try
            {
                resource.Dispose();
            }
            finally
            {
                lock (owner._gate)
                {
                    if (Node.List is not null)
                    {
                        owner._resources.Remove(Node);
                    }
                    _resource = null;
                    Volatile.Write(ref _owner, null);
                    owner._active--;
                    owner.SignalIfDrained();
                }
            }
        }
    }

    private sealed class CleanupAction(Action dispose) : IDisposable
    {
        public void Dispose() => dispose();
    }

    private sealed class Lease(PluginLifetime lifetime) : IDisposable
    {
        private PluginLifetime? _lifetime = lifetime;

        public void Dispose()
        {
            Interlocked.Exchange(ref _lifetime, null)?.Leave();
        }
    }
}
