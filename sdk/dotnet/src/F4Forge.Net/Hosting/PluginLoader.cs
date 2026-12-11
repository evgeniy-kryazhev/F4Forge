using System.Reflection;
using F4Forge.Configuration;
using F4Forge.Configuration.DearModdingUi;
using F4Forge.Net.Diagnostics;
using F4Forge.Net.Events;
using F4Forge.Net.Messaging;
using F4Forge.Net.Plugins;
using F4Forge.Net.Serialization;

namespace F4Forge.Net.Hosting;

internal sealed class PluginLoader(IMessageChannel messages, IEventChannel events, IDataSerializer serializer,
    Action<string> reportError, Action<string>? managedLog = null, bool hotReload = false,
    ConfigurationMenu? configurationMenu = null) : IDisposable, IAsyncDisposable
{
    private readonly object _gate = new();
    private readonly List<LoadedPlugin> _plugins = [];
    private Task _completion = Task.CompletedTask;
    private bool _stopping;
    private readonly Dictionary<string, RetiredPlugin> _retired = new(StringComparer.OrdinalIgnoreCase);
    private PluginHotReload? _watcher;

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
        directory = Path.GetFullPath(directory);
        if (hotReload && serializer is JsonDataSerializer json)
        {
            json.EnableHotReload();
        }
        var watcher = hotReload ? new PluginHotReload(directory, (path, token) => ReloadAsync(directory, path, token), Report) : null;
        lock (_gate)
        {
            if (_stopping || _watcher is not null)
            {
                watcher?.Dispose();
                throw new InvalidOperationException("The plugin loader is stopping or already watching a directory.");
            }
            _watcher = watcher;
        }
        var paths = hotReload
            ? PluginFiles.Scan(directory).Where(PluginFiles.IsAssembly)
            : Directory.EnumerateFiles(directory, "*.dll", SearchOption.AllDirectories);
        foreach (var path in paths.Order(StringComparer.OrdinalIgnoreCase))
        {
            try
            {
                using var prepared = Prepare(path);
                if (prepared is not null)
                {
                    StartPrepared(prepared, directory);
                }
            }
            catch (Exception exception)
            {
                Report($"{path}: {exception}");
            }
        }
        watcher?.Start();
    }

    // Validate a replacement before revoking the old generation.
    private PreparedPlugin? Prepare(string path)
    {
        // Probe with sharing enabled in development mode. Never keep a source
        // assembly mapped in the game process.
        if (hotReload && !PluginFiles.IsManagedCandidate(path, typeof(IPlugin).Assembly.GetName().Name!))
        {
            return null;
        }
        if (!hotReload)
        {
            try
            {
                if (AssemblyName.GetAssemblyName(path).Name == typeof(IPlugin).Assembly.GetName().Name)
                {
                    return null;
                }
            }
            catch (BadImageFormatException)
            {
                return null;
            }
        }

        PluginShadow? shadow = null;
        PluginLoadContext? context = null;
        try
        {
            var loadPath = path;
            if (hotReload)
            {
                shadow = new PluginShadow(PluginFiles.CreateShadow(Path.GetDirectoryName(path)!));
                loadPath = Path.Combine(shadow.Path, Path.GetFileName(path));
            }
            context = new PluginLoadContext(loadPath, shadow);
            using var stream = File.OpenRead(loadPath);
            var assembly = context.LoadFromStream(stream);
            var entries = assembly.GetExportedTypes()
                .Where(type => type.IsClass && !type.IsAbstract && typeof(IPlugin).IsAssignableFrom(type)).ToArray();
            if (entries.Length == 0)
            {
                return null;
            }
            if (entries.Length != 1 || entries[0].GetConstructor(Type.EmptyTypes) is null)
            {
                throw new InvalidDataException("A plugin assembly must contain exactly one public IPlugin implementation with a public parameterless constructor.");
            }
            var prepared = new PreparedPlugin(path, context, entries[0], shadow);
            context = null;
            shadow = null;
            return prepared;
        }
        finally
        {
            context?.Unload();
            PluginFiles.DeleteShadow(shadow?.Path, Report);
        }
    }

    private void StartPrepared(PreparedPlugin prepared, string root)
    {
        var path = prepared.Path;
        var configPath = PluginConfigPath.ForAssembly(root, path);
        var cleanup = new CleanupStatus();
        var lifetime = new PluginLifetime(error =>
        {
            cleanup.Failed = true;
            Report($"Plugin '{path}': {error}");
        });
        using var discovery = lifetime.Enter();
        var scope = new ScopedChannel(messages, lifetime);
        var plugin = new LoadedPlugin(path, Path.GetRelativePath(root, path), configPath,
            prepared.Context, lifetime, scope, prepared.Shadow, cleanup);
        plugin.Events = new ScopedEvents(events, lifetime, entry => Record(plugin, entry), Report);
        lock (_gate)
        {
            ObjectDisposedException.ThrowIf(_stopping, this);
            if (_plugins.Any(item => StringComparer.OrdinalIgnoreCase.Equals(item.Path, path)) ||
                _retired.ContainsKey(path))
            {
                throw new InvalidOperationException("The previous plugin generation has not been released.");
            }
            _plugins.Add(plugin);
            prepared.Transfer();
        }
        _ = StartAsync(plugin, prepared.Entry);
    }

    private async Task ReloadAsync(string root, string path, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var exists = File.Exists(path);
        using var prepared = exists ? Prepare(path) : null;
        if (exists && prepared is null)
        {
            // A malformed or non-plugin replacement must not stop a running plugin.
            bool running;
            lock (_gate)
            {
                running = _plugins.Any(plugin => StringComparer.OrdinalIgnoreCase.Equals(plugin.Path, path));
            }
            if (running)
            {
                Report($"Invalid replacement for '{path}'; keeping the current plugin.");
            }
            return;
        }
        var stopped = StopForReload(path);
        try
        {
            await stopped.WaitAsync(TimeSpan.FromSeconds(5), cancellationToken).ConfigureAwait(false);
        }
        catch (TimeoutException)
        {
            Report($"Plugin '{path}' is still stopping; hot reload skipped. Deploy again after cleanup finishes.");
            return;
        }

        RetiredPlugin? retired;
        lock (_gate)
        {
            _retired.TryGetValue(path, out retired);
        }
        if (retired is not null)
        {
            if (!await retired.ReleaseAsync(Report, cancellationToken).ConfigureAwait(false))
            {
                Report($"Plugin '{path}' could not be safely unloaded; hot reload skipped.");
                return;
            }
            lock (_gate)
            {
                _retired.Remove(path);
            }
        }

        cancellationToken.ThrowIfCancellationRequested();
        if (prepared is not null)
        {
            StartPrepared(prepared, root);
        }
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    private Task StopForReload(string path)
    {
        LoadedPlugin? plugin;
        lock (_gate)
        {
            plugin = _plugins.FirstOrDefault(item => StringComparer.OrdinalIgnoreCase.Equals(item.Path, path));
        }
        if (plugin is null)
        {
            return Task.CompletedTask;
        }
        Stop(plugin);
        return plugin.Finished.Task;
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
        var config = new FileConfigStore(plugin.ConfigPath, Report, plugin.Lifetime);
        plugin.Lifetime.Own(config);
        configurationMenu?.Attach(plugin.RelativePath, config, plugin.Lifetime);
        plugin.Instance = (IPlugin)Activator.CreateInstance(entry)!;
        var context = new PluginContext(Path.GetDirectoryName(plugin.Path)!, plugin.Messages, plugin.Events!,
            serializer, plugin.Path, plugin.Lifetime, config);
        await plugin.Instance.StartAsync(context, plugin.Lifetime.Token).ConfigureAwait(false);
        config.Start();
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
            plugin.CleanupFailed = true;
            Report($"{plugin.Path}: cancellation cleanup failed: {exception}");
        }
        Detach(plugin, "events", () => plugin.Events?.Dispose());
        Detach(plugin, "messages", plugin.Messages.Dispose);
        plugin.Detached.TrySetResult();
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
            plugin.CleanupFailed = true;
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
            plugin.CleanupFailed = true;
            Report($"{plugin.Path}: asynchronous cleanup failed: {exception}");
        }
        finally
        {
            lock (_gate)
            {
                plugin.State = PluginState.Stopped;
                if (hotReload)
                {
                    _retired[plugin.Path] = new RetiredPlugin(plugin.ContextReference, plugin.Shadow, plugin.CleanupFailed);
                }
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
        PluginHotReload? watcher;
        lock (_gate)
        {
            if (_stopping)
            {
                return;
            }
            _stopping = true;
            plugins = _plugins.ToArray();
            watcher = _watcher;
            _completion = hotReload
                ? Task.Run(() => CompleteShutdownAsync(plugins.Select(plugin => plugin.Finished.Task).ToArray(), watcher))
                : Task.WhenAll(plugins.Select(plugin => plugin.Finished.Task));
        }
        watcher?.Dispose();
        foreach (var plugin in plugins.Reverse())
        {
            Stop(plugin);
            // Host stop is outside native callbacks. Join synchronous detachment,
            // not asynchronous plugin cleanup, before the transport is revoked.
            plugin.Detached.Task.GetAwaiter().GetResult();
        }
    }

    private async Task CompleteShutdownAsync(Task[] plugins, PluginHotReload? watcher)
    {
        await Task.WhenAll(plugins).ConfigureAwait(false);
        if (watcher is not null)
        {
            await watcher.Completion.ConfigureAwait(false);
        }
        RetiredPlugin[] retired;
        lock (_gate)
        {
            retired = _retired.Values.ToArray();
            _retired.Clear();
        }
        foreach (var generation in retired)
        {
            await generation.ReleaseAsync(Report, CancellationToken.None).ConfigureAwait(false);
        }
    }

    public async ValueTask DisposeAsync()
    {
        Dispose();
        await Completion.ConfigureAwait(false);
    }

    private sealed class CleanupStatus
    {
        internal volatile bool Failed;
    }

    private sealed class LoadedPlugin(string path, string relativePath, string configPath, PluginLoadContext context, PluginLifetime lifetime,
        ScopedChannel messages, PluginShadow? shadow, CleanupStatus cleanup)
    {
        internal readonly object Gate = new();
        internal readonly TaskCompletionSource Finished = new(TaskCreationOptions.RunContinuationsAsynchronously);
        internal readonly TaskCompletionSource Detached = new(TaskCreationOptions.RunContinuationsAsynchronously);
        internal WeakReference ContextReference { get; } = new(context, trackResurrection: true);
        internal PluginShadow? Shadow { get; } = shadow;
        internal bool CleanupFailed { get => cleanup.Failed; set => cleanup.Failed = value; }
        internal string Path { get; } = path;
        internal string RelativePath { get; } = relativePath;
        internal string ConfigPath { get; } = configPath;
        internal PluginLoadContext? Context { get; set; } = context;
        internal PluginLifetime Lifetime { get; } = lifetime;
        internal ScopedChannel Messages { get; } = messages;
        internal ScopedEvents? Events { get; set; }
        internal IPlugin? Instance { get; set; }
        internal volatile PluginState State = PluginState.Starting;
        internal Task? Cleanup { get; set; }
    }
}
