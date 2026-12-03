using System.Collections.Immutable;
using System.Runtime.Loader;
using F4Forge.Hosting;

namespace F4Forge.Bridge;

public static partial class Bridge
{
    /// <summary>
    /// Subscribes to an event by its case-sensitive name and exact payload type.
    /// Dispose the returned subscription to stop receiving future publications.
    /// Subscriptions to handlers defined in a plugin are removed when its load context unloads.
    /// </summary>
    public static IDisposable On<T>(string name, EventHandler<T> handler)
    {
        ValidateEventName(name);
        ArgumentNullException.ThrowIfNull(handler);
        return EventSubscription<T>.Add(name, handler);
    }

    /// <summary>Subscribes to a native callback using a generated payload decoder.</summary>
    public static IDisposable On<T>(string name, Func<NativeCallback, T> decode, EventHandler<T> handler)
    {
        ValidateEventName(name);
        ArgumentNullException.ThrowIfNull(decode);
        ArgumentNullException.ThrowIfNull(handler);
        return EventSubscription<NativeCallback>.Add(name,
            (sender, callback) => handler(sender, decode(callback)), originalHandler: handler);
    }

    /// <summary>
    /// Delivers an event synchronously on the publishing thread in subscription order.
    /// Changes to subscriptions take effect on the next publication.
    /// </summary>
    /// <exception cref="AggregateException">One or more handlers failed. All handlers were called.</exception>
    public static void Publish<T>(string name, object? sender, T args)
    {
        ValidateEventName(name);
        List<Exception>? failures = null;
        foreach (var subscription in EventSubscription<T>.Snapshot(name))
        {
            try
            {
                subscription.Invoke(sender, args);
            }
            catch (Exception exception)
            {
                failures ??= [];
                failures.Add(exception);
            }
        }
        if (failures is not null)
        {
            throw new AggregateException($"Handlers for event '{name}' failed.", failures);
        }
    }

    private static void ValidateEventName(string name)
    {
        ArgumentException.ThrowIfNullOrEmpty(name);
        if (name.Contains('\0'))
        {
            throw new ArgumentException("An event name cannot contain a null character.", nameof(name));
        }
    }

    // Event accessors and disposable subscriptions can coexist on the same route.
    internal sealed class NamedEvent<T>(string name)
    {
        public void Add(EventHandler<T> handler)
        {
            ArgumentNullException.ThrowIfNull(handler);
            EventSubscription<T>.Add(name, handler, this);
        }

        public void Remove(EventHandler<T> handler)
        {
            EventSubscription<T>.RemoveLast(name, handler, this);
        }
    }

    private sealed class EventSubscription<T>(
        string name, EventHandler<T> handler, NamedEvent<T>? namedEvent, AssemblyLoadContext? owner) : IDisposable
    {
        private static readonly Lock Gate = new();
        private static readonly Dictionary<string, ImmutableArray<EventSubscription<T>>> Subscribers = new(StringComparer.Ordinal);
        private AssemblyLoadContext? _owner;
        private readonly PluginLoadContext? _plugin = owner as PluginLoadContext;

        public void Invoke(object? sender, T args)
        {
            if (_plugin is not null && !_plugin.TryEnterCallback())
            {
                return;
            }
            try
            {
                Handler(sender, args);
            }
            finally
            {
                _plugin?.ExitCallback();
            }
        }

        public EventHandler<T> Handler { get; } = handler;
        private NamedEvent<T>? Event { get; } = namedEvent;

        public static EventSubscription<T> Add(
            string name, EventHandler<T> handler, NamedEvent<T>? namedEvent = null, Delegate? originalHandler = null)
        {
            var owner = AssemblyLoadContext.GetLoadContext((originalHandler ?? handler).Method.Module.Assembly);
            var subscription = new EventSubscription<T>(name, handler, namedEvent, owner);
            lock (Gate)
            {
                if (owner is { IsCollectible: true })
                {
                    subscription._owner = owner;
                    owner.Unloading += subscription.OnUnloading;
                }
                var current = Subscribers.GetValueOrDefault(name, []);
                Subscribers[name] = current.Add(subscription);
            }
            return subscription;
        }

        public static void RemoveLast(string name, EventHandler<T> handler, NamedEvent<T> namedEvent)
        {
            lock (Gate)
            {
                if (!Subscribers.TryGetValue(name, out var current))
                {
                    return;
                }
                for (var index = current.Length - 1; index >= 0; index--)
                {
                    var subscription = current[index];
                    if (subscription.Event == namedEvent && subscription.Handler == handler)
                    {
                        subscription.Dispose();
                        return;
                    }
                }
            }
        }

        public static ImmutableArray<EventSubscription<T>> Snapshot(string name)
        {
            lock (Gate)
            {
                return Subscribers.GetValueOrDefault(name, []);
            }
        }

        private void OnUnloading(AssemblyLoadContext context)
        {
            Dispose();
        }

        public void Dispose()
        {
            lock (Gate)
            {
                if (_owner is not null)
                {
                    _owner.Unloading -= OnUnloading;
                    _owner = null;
                }
                if (!Subscribers.TryGetValue(name, out var current))
                {
                    return;
                }
                var remaining = current.Remove(this);
                if (remaining.IsEmpty)
                {
                    Subscribers.Remove(name);
                }
                else
                {
                    Subscribers[name] = remaining;
                }
            }
        }
    }
}
