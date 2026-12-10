using F4Forge.Configuration;
using F4Forge.Net.Diagnostics;
using F4Forge.Net.Events;
using F4Forge.Net.Messaging;
using F4Forge.Net.Serialization;
using F4Forge.Net.Threading;

namespace F4Forge.Net.Plugins;

/// <summary>Directory, configuration, shared channels, serializer, and lifetime belonging to one plugin.</summary>
public sealed class PluginContext
{
    private readonly ConfigFile? _config;

    internal PluginContext(string directory, IMessageChannel messages, IEventChannel events, IDataSerializer serializer,
        string? pluginId = null, PluginLifetime? lifetime = null, ConfigFile? config = null)
    {
        Directory = directory;
        PluginId = Path.GetFullPath(pluginId ?? directory);
        Lifetime = lifetime ?? new PluginLifetime();
        CleanupMessages = (messages as ScopedChannel)?.Transport ?? messages;
        var ownedChannels = new OwnedChannels(PluginId, messages, events, Lifetime);
        Messages = ownedChannels;
        Events = ownedChannels;
        Serializer = serializer;
        ThreadScheduler = new GameThreadScheduler(Messages, Events, Lifetime);
        _config = config;
    }

    internal PluginLifetime Lifetime { get; }
    internal string PluginId { get; }
    internal GameThreadScheduler ThreadScheduler { get; }
    // Detach must bypass closed plugin channels while the native host is still alive.
    internal IMessageChannel CleanupMessages { get; }

    /// <summary>Absolute path to the plugin directory.</summary>
    public string Directory { get; }

    /// <summary>The plugin's persistent configuration. The host stops its watcher during plugin shutdown.</summary>
    public ConfigFile Config => _config ?? throw new InvalidOperationException("The plugin context has no hosted configuration.");

    /// <summary>Shared channel with registrations owned by this plugin.</summary>
    public IMessageChannel Messages { get; }

    /// <summary>Shared events with subscriptions owned by this plugin.</summary>
    public IEventChannel Events { get; }

    /// <summary>The same serializer used for messages, events, arguments and results.</summary>
    public IDataSerializer Serializer { get; }

    /// <summary>Subscribes synchronously using the notification type's event name.</summary>
    /// <typeparam name="T">The notification contract.</typeparam>
    /// <param name="handler">Callback invoked in the publisher's thread.</param>
    /// <returns>A subscription owned by this plugin.</returns>
    public IDisposable Subscribe<T>(Action<T> handler) where T : IGameEvent
    {
        return Events.Subscribe(handler);
    }

    /// <summary>Subscribes asynchronously using the notification type's event name.</summary>
    /// <typeparam name="T">The notification contract.</typeparam>
    /// <param name="handler">Callback tracked through asynchronous completion.</param>
    /// <returns>A subscription owned by this plugin.</returns>
    public IDisposable Subscribe<T>(Func<T, Task> handler) where T : IGameEvent
    {
        return Events.Subscribe(handler);
    }

    /// <summary>Subscribes to a typed notification with cancellation on unsubscription or shutdown.</summary>
    /// <typeparam name="T">The notification contract.</typeparam>
    /// <param name="handler">Callback receiving its subscription's cancellation token.</param>
    /// <returns>A subscription owned by this plugin.</returns>
    public IDisposable Subscribe<T>(Func<T, CancellationToken, Task> handler) where T : IGameEvent
    {
        return Events.Subscribe(handler);
    }

    /// <summary>Subscribes synchronously to a named notification.</summary>
    /// <typeparam name="T">The notification payload.</typeparam>
    /// <param name="name">Event name.</param>
    /// <param name="handler">Synchronous callback; never wait on a thread that needs the channel.</param>
    /// <returns>A subscription owned by this plugin.</returns>
    public IDisposable Subscribe<T>(string name, Action<T> handler)
    {
        return Events.Subscribe(name, handler);
    }

    /// <summary>Starts an asynchronous notification without waiting for completion.</summary>
    /// <typeparam name="T">The notification payload.</typeparam>
    /// <param name="name">Event name.</param>
    /// <param name="handler">Callback invoked in the publisher's thread until its first incomplete await.</param>
    /// <returns>A subscription owned by this plugin.</returns>
    public IDisposable Subscribe<T>(string name, Func<T, Task> handler)
    {
        return Events.Subscribe(name, handler);
    }

    /// <summary>Subscribes to a named notification with cancellation on unsubscription or shutdown.</summary>
    /// <typeparam name="T">The notification payload.</typeparam>
    /// <param name="name">Event name.</param>
    /// <param name="handler">Callback receiving its subscription's cancellation token.</param>
    /// <returns>A subscription owned by this plugin.</returns>
    public IDisposable Subscribe<T>(string name, Func<T, CancellationToken, Task> handler)
    {
        return Events.Subscribe(name, handler);
    }
}
