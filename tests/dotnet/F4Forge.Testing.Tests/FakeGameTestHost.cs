using F4Forge.Net.Diagnostics;
using F4Forge.Net.Events;
using F4Forge.Net.Messaging;
using F4Forge.Testing.Hosting;

namespace F4Forge.Testing.Tests;

// A game without a game: channel calls are answered by a delegate, the "game thread" is
// any thread-pool thread marked while it runs a block, and events are published by tests.
internal sealed class FakeGameTestHost : IGameTestHost
{
    [ThreadStatic]
    private static bool _onGameThread;

    private readonly FakeEvents _events = new();

    public FakeGameTestHost(Func<string, object?, object?>? answer = null)
    {
        Messages = new FakeMessages(answer ?? ((_, _) => null));
    }

    public static bool OnGameThread => _onGameThread;

    public IMessageChannel Messages { get; }

    public IEventChannel Events => _events;

    public List<string> Commands { get; } = [];

    public List<string> LogLines { get; } = [];

    public List<DiagnosticRecord> Operations { get; } = [];

    public Task RunOnGameThreadAsync(Action action, CancellationToken cancellationToken)
    {
        return RunOnGameThreadAsync(() =>
        {
            action();
            return true;
        }, cancellationToken);
    }

    public Task<TResult> RunOnGameThreadAsync<TResult>(Func<TResult> action, CancellationToken cancellationToken)
    {
        return Task.Run(() =>
        {
            _onGameThread = true;
            try
            {
                return action();
            }
            finally
            {
                _onGameThread = false;
            }
        }, cancellationToken);
    }

    public Task ExecuteConsoleCommandAsync(string command, CancellationToken cancellationToken)
    {
        lock (Commands)
        {
            Commands.Add(command);
        }
        return Task.CompletedTask;
    }

    public IReadOnlyList<DiagnosticRecord> GetRecentOperations()
    {
        lock (Operations)
        {
            return Operations.AsEnumerable().Reverse().ToArray();
        }
    }

    public void Log(string message)
    {
        lock (LogLines)
        {
            LogLines.Add(message);
        }
    }

    public void RecordCall(string name, bool success = true)
    {
        lock (Operations)
        {
            Operations.Add(new DiagnosticRecord(Guid.NewGuid().ToString("N"), "", "plugin", "message.call", name,
                DateTimeOffset.UtcNow, 1, 0.1, success, "", "", ""));
        }
    }

    public void Publish<T>(string name, T data)
    {
        _events.Publish(name, data);
    }

    private sealed class FakeMessages(Func<string, object?, object?> answer) : IMessageChannel
    {
        public TResult Call<TResult>(string method, object? arguments)
        {
            return (TResult)answer(method, arguments)!;
        }

        public IDisposable Register<TArguments, TResult>(string method, Func<TArguments, TResult> handler)
        {
            throw new NotSupportedException();
        }
    }

    private sealed class FakeEvents : IEventChannel
    {
        private readonly List<(string Name, Delegate Handler)> _handlers = [];

        public void Publish<T>(string name, T data)
        {
            Action<T>[] handlers;
            lock (_handlers)
            {
                handlers = _handlers.Where(entry => entry.Name == name).Select(entry => entry.Handler).OfType<Action<T>>().ToArray();
            }
            foreach (var handler in handlers)
            {
                handler(data);
            }
        }

        public IDisposable Subscribe<T>(string name, Action<T> handler)
        {
            var entry = (name, (Delegate)handler);
            lock (_handlers)
            {
                _handlers.Add(entry);
            }
            return new Subscription(() =>
            {
                lock (_handlers)
                {
                    _handlers.Remove(entry);
                }
            });
        }

        public IDisposable Subscribe<T>(string name, Func<T, Task> handler) => throw new NotSupportedException();

        public IDisposable Subscribe<T>(string name, Func<T, CancellationToken, Task> handler) => throw new NotSupportedException();
    }

    private sealed class Subscription(Action dispose) : IDisposable
    {
        public void Dispose() => dispose();
    }
}
