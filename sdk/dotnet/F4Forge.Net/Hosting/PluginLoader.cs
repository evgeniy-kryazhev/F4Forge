using System.Reflection;
using F4Forge.Net.Diagnostics;
using F4Forge.Net.Events;
using F4Forge.Net.Messaging;
using F4Forge.Net.Plugins;
using F4Forge.Net.Serialization;

namespace F4Forge.Net.Hosting;

internal sealed class PluginLoader(IMessageChannel messages, IEventChannel events, IDataSerializer serializer,
    Action<string> reportError, Action<string>? managedLog = null) : IDisposable, IAsyncDisposable
{
    private readonly object _gate = new();
    private readonly List<LoadedPlugin> _plugins = [];
    private Task _completion = Task.CompletedTask;
    private bool _stopping;

    internal enum PluginState { Starting, Running, Stopping, Failed, Stopped }

    public int Count
    {
        get
        {
            lock (_gate)
            {
                return _plugins.Count(plugin => plugin.State == PluginState.Running);
            }
        }
    }

    internal Task Completion
    {
        get
        {
            lock (_gate)
            {
                return _completion;
            }
        }
    }

    public void LoadDirectory(string directory)
    {
        System.IO.Directory.CreateDirectory(directory);
        var paths = System.IO.Directory.EnumerateFiles(directory, "*.dll", SearchOption.AllDirectories)
            .Order(StringComparer.OrdinalIgnoreCase);
        foreach (var path in paths)
        {
            try
            {
                AssemblyName name;
                try
                {
                    name = AssemblyName.GetAssemblyName(path);
                }
                catch (BadImageFormatException)
                {
                    continue;
                }
                if (name.Name == typeof(IPlugin).Assembly.GetName().Name)
                {
                    continue;
                }
                LoadPlugin(Path.GetFullPath(path));
            }
            catch (Exception exception)
            {
                Report($"{path}: {exception}");
            }
        }
    }

    private void LoadPlugin(string path)
    {
        var context = new PluginLoadContext(path);
        var lifetime = new PluginLifetime(error => Report($"Plugin '{path}': {error}"));
        using var discovery = lifetime.Enter();
        var scope = new ScopedChannel(messages, lifetime);
        var plugin = new LoadedPlugin(path, context, lifetime, scope);
        plugin.Events = new ScopedEvents(events, lifetime, entry => Record(plugin, entry), Report);
        lock (_gate)
        {
            if (_stopping)
            {
                context.Unload();
                throw new ObjectDisposedException(nameof(PluginLoader));
            }
            _plugins.Add(plugin);
        }
        try
        {
            using var stream = File.OpenRead(path);
            var assembly = context.LoadFromStream(stream);
            var entries = assembly.GetExportedTypes()
                .Where(type => type.IsClass && !type.IsAbstract && typeof(IPlugin).IsAssignableFrom(type)).ToArray();
            if (entries.Length == 0)
            {
                Stop(plugin);
                return;
            }
            if (entries.Length != 1)
            {
                throw new InvalidDataException("A plugin assembly must contain exactly one public IPlugin implementation.");
            }
            // Each startup runs immediately up to its first incomplete await.
            // Its task is reserved before constructors or plugin code can reenter stop.
            _ = StartAsync(plugin, entries[0]);
        }
        catch
        {
            plugin.State = PluginState.Failed;
            Stop(plugin);
            throw;
        }
    }

    private async Task StartAsync(LoadedPlugin plugin, Type entry)
    {
        try
        {
            await plugin.Lifetime.Run(() => TraceStartupAsync(plugin, entry)).ConfigureAwait(false);
            lock (_gate)
            {
                if (plugin.State == PluginState.Starting)
                {
                    plugin.State = PluginState.Running;
                }
            }
        }
        catch (OperationCanceledException) when (plugin.Lifetime.Token.IsCancellationRequested)
        {
            Stop(plugin);
        }
        catch (ObjectDisposedException) when (plugin.Lifetime.Token.IsCancellationRequested)
        {
            Stop(plugin);
        }
        catch (Exception exception)
        {
            Report($"{plugin.Path}: {exception}");
            plugin.State = PluginState.Failed;
            Stop(plugin);
        }
    }

    private Task TraceStartupAsync(LoadedPlugin plugin, Type entry)
    {
        return DiagnosticTrace.RunAsync(plugin.Path, "plugin.load", Path.GetFileName(plugin.Path), record => Record(plugin, record),
            () => DiagnosticTrace.RunAsync(plugin.Path, "plugin.start", entry.FullName ?? plugin.Path,
                record => Record(plugin, record), () => StartInstanceAsync(plugin, entry), plugin.Lifetime.Token),
            plugin.Lifetime.Token);
    }

    private async Task StartInstanceAsync(LoadedPlugin plugin, Type entry)
    {
        plugin.Instance = (IPlugin)Activator.CreateInstance(entry)!;
        var context = new PluginContext(Path.GetDirectoryName(plugin.Path)!, plugin.Messages, plugin.Events!,
            serializer, plugin.Path, plugin.Lifetime);
        await plugin.Instance.StartAsync(context, plugin.Lifetime.Token).ConfigureAwait(false);
    }

    private void Record(LoadedPlugin plugin, DiagnosticRecord entry)
    {
        try
        {
            // Closing a plugin revokes every native path, including diagnostics.
            // Async cleanup must remain safe even if the host is already gone.
            plugin.Messages.Call<bool>("diagnostics.record", entry);
        }
        catch (ObjectDisposedException)
        {
            (managedLog ?? System.Console.Error.WriteLine)($"Plugin '{plugin.Path}', {entry.Kind}/{entry.Name}: {entry.Message}");
        }
        catch
        {
            // Diagnostics are optional in isolated transports.
        }
    }

    private void Report(string message)
    {
        try
        {
            reportError(message);
        }
        catch
        {
            // Logging cannot break cancellation, cleanup, or a native callback.
        }
    }

    private void Stop(LoadedPlugin plugin)
    {
        lock (plugin.Gate)
        {
            if (plugin.Cleanup is not null)
            {
                return;
            }
            lock (_gate)
            {
                plugin.State = PluginState.Stopping;
            }
            // Install completion before closing: a cancellation callback can reenter.
            plugin.Cleanup = plugin.Finished.Task;
        }
        try
        {
            plugin.Lifetime.Close();
        }
        catch (Exception exception)
        {
            Report($"{plugin.Path}: cancellation cleanup failed: {exception}");
        }
        Detach(plugin, "events", () => plugin.Events?.Dispose());
        Detach(plugin, "messages", plugin.Messages.Dispose);
        _ = FinishAsync(plugin);
    }

    private void Detach(LoadedPlugin plugin, string stage, Action action)
    {
        try
        {
            DiagnosticTrace.Run(plugin.Path, "plugin.stop", stage, entry => Record(plugin, entry), () =>
            {
                action();
                return true;
            });
        }
        catch (Exception exception)
        {
            Report($"{plugin.Path}: cleanup failed ({stage}): {exception}");
        }
    }

    private async Task FinishAsync(LoadedPlugin plugin)
    {
        try
        {
            // DisposeAsync belongs to plugin code and may have a slow synchronous
            // prefix. Only registration detachment runs in the native stop call.
            var cleanup = Task.Run(() => ReleaseAsync(plugin));
            if (!cleanup.IsCompleted && await Task.WhenAny(cleanup, Task.Delay(TimeSpan.FromSeconds(5))).ConfigureAwait(false) != cleanup)
            {
                Report($"Plugin '{plugin.Path}' is still stopping after five seconds; its assembly remains retained.");
            }
            await cleanup.ConfigureAwait(false);
        }
        catch (Exception exception)
        {
            Report($"{plugin.Path}: asynchronous cleanup failed: {exception}");
        }
        finally
        {
            lock (_gate)
            {
                plugin.State = PluginState.Stopped;
                _plugins.Remove(plugin);
            }
            plugin.Finished.TrySetResult();
        }
    }

    private async Task ReleaseAsync(LoadedPlugin plugin)
    {
        await plugin.Lifetime.Completion.ConfigureAwait(false);
        try
        {
            await DiagnosticTrace.RunAsync(plugin.Path, "plugin.stop", "instance", entry => Record(plugin, entry), async () =>
            {
                if (plugin.Instance is not null)
                {
                    await plugin.Instance.DisposeAsync().ConfigureAwait(false);
                }
            }).ConfigureAwait(false);
        }
        finally
        {
            plugin.Instance = null;
            Detach(plugin, "assembly", () =>
            {
                var context = plugin.Context;
                plugin.Context = null;
                context?.Unload();
            });
        }
    }

    public void Dispose()
    {
        LoadedPlugin[] plugins;
        lock (_gate)
        {
            if (_stopping)
            {
                return;
            }
            _stopping = true;
            plugins = _plugins.ToArray();
            _completion = Task.WhenAll(plugins.Select(plugin => plugin.Finished.Task));
        }
        foreach (var plugin in plugins.Reverse())
        {
            Stop(plugin);
        }
    }

    public async ValueTask DisposeAsync()
    {
        Dispose();
        await Completion.ConfigureAwait(false);
    }

    private sealed class LoadedPlugin(string path, PluginLoadContext context, PluginLifetime lifetime, ScopedChannel messages)
    {
        internal readonly object Gate = new();
        internal readonly TaskCompletionSource Finished = new(TaskCreationOptions.RunContinuationsAsynchronously);
        internal string Path { get; } = path;
        internal PluginLoadContext? Context { get; set; } = context;
        internal PluginLifetime Lifetime { get; } = lifetime;
        internal ScopedChannel Messages { get; } = messages;
        internal ScopedEvents? Events { get; set; }
        internal IPlugin? Instance { get; set; }
        internal volatile PluginState State = PluginState.Starting;
        internal Task? Cleanup { get; set; }
    }
}
