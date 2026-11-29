using System.Reflection;
using F4Forge.Configuration;
using F4Forge.Logging;
using F4Forge.Plugins;

namespace F4Forge.Hosting;

internal sealed class PluginLoader(Action<string> writeLog, IConfigurationView? builtInView = null) : IDisposable
{
    private sealed record Candidate(PluginLoadContext Context, Type Entry, string Name);
    private sealed record RunningPlugin(PluginLoadContext Context, IPlugin Instance, PluginConfiguration Settings);

    private sealed class Slot(string path, RunningPlugin active)
    {
        public string Path { get; } = path;
        public RunningPlugin? Active { get; set; } = active;
        public Candidate? Pending { get; set; }
        private int _reloadRequested;

        public void RequestReload() => Interlocked.Exchange(ref _reloadRequested, 1);

        public bool TakeReloadRequest() => Interlocked.Exchange(ref _reloadRequested, 0) != 0;
    }

    // Discovery publishes the slots to plugin threads. Only the game thread changes plugin instances.
    private readonly Dictionary<string, Slot> _slots = new(StringComparer.OrdinalIgnoreCase);
    private readonly List<(PluginLoadContext Context, IPlugin Plugin)> _failedStarts = [];
    private bool _usingBuiltInView;

    public int LoadedPluginCount => _slots.Values.Count(slot => slot.Active is not null);

    public void LoadDirectory(string directory)
    {
        Directory.CreateDirectory(directory);
        var paths = Directory.GetFiles(directory, "*.dll", SearchOption.AllDirectories);
        Array.Sort(paths, StringComparer.OrdinalIgnoreCase);
        foreach (var path in paths)
        {
            try
            {
                var absolutePath = Path.GetFullPath(path);
                var relativePath = Path.GetRelativePath(directory, absolutePath);
                if (_slots.ContainsKey(relativePath))
                {
                    continue;
                }
                var candidate = Prepare(absolutePath);
                if (candidate is not null)
                {
                    var plugin = Start(absolutePath, candidate);
                    lock (_slots)
                    {
                        _slots.Add(relativePath, new Slot(absolutePath, plugin));
                    }
                }
            }
            catch (Exception exception)
            {
                writeLog($"{path}: {exception}");
            }
        }
        AttachViews();
    }

    internal bool RequestReload(string relativePath)
    {
        var key = relativePath.Replace(Path.AltDirectorySeparatorChar, Path.DirectorySeparatorChar);
        lock (_slots)
        {
            if (!_slots.TryGetValue(key, out var slot))
            {
                return false;
            }
            slot.RequestReload();
            return true;
        }
    }

    // The host calls this exclusively from its F4SE game-thread task.
    public void ProcessReloadCommands()
    {
        FinishFailedStarts();
        foreach (var slot in _slots.Values)
        {
            try
            {
                if (_failedStarts.Count != 0 && _failedStarts.Any(failed => failed.Context.PluginPath == slot.Path))
                {
                    continue;
                }
                if (slot.Pending is null && slot.TakeReloadRequest())
                {
                    slot.Pending = Prepare(slot.Path) ?? throw new InvalidDataException("Expected a managed plugin DLL.");
                }
                if (slot.Pending is { } candidate)
                {
                    Reload(slot, candidate);
                }
            }
            catch (Exception exception)
            {
                writeLog($"Cannot reload {slot.Path}: {exception}");
            }
        }
    }

    private void Reload(Slot slot, Candidate candidate)
    {
        if (slot.Active is { } running && !running.Context.TryBeginStop())
        {
            // Let in-flight handlers finish between ticks, including handlers waiting on the game thread.
            return;
        }
        slot.Pending = null;
        if (slot.Active is { } previous)
        {
            try
            {
                previous.Instance.Stop();
            }
            catch
            {
                candidate.Context.Unload();
                throw;
            }
            slot.Active = null;
            try
            {
                previous.Context.Unload();
            }
            catch
            {
                candidate.Context.Unload();
                AttachViews();
                throw;
            }
        }
        try
        {
            slot.Active = Start(slot.Path, candidate);
        }
        finally
        {
            // A failed Start leaves the slot available for another command after the DLL is fixed.
            AttachViews();
        }
        writeLog($"Reloaded {slot.Path}.");
    }

    private RunningPlugin Start(string path, Candidate candidate)
    {
        IPlugin? plugin = null;
        try
        {
            plugin = (IPlugin)Activator.CreateInstance(candidate.Entry)!;
            var log = new PluginLogger(candidate.Name, writeLog);
            var directory = Path.GetDirectoryName(path)!;
            var store = new ConfigurationStore(Path.Combine(directory, candidate.Name + ".settings"), log.Warn);
            var settings = new ConfigurationContext(store) { Owner = candidate.Context };
            var context = new PluginContext(directory, log, RequestReload) { Configuration = settings };
            plugin.Start(context);
            return new RunningPlugin(candidate.Context, plugin, new PluginConfiguration(candidate.Name, settings));
        }
        catch
        {
            if (plugin is null)
            {
                candidate.Context.Unload();
            }
            else if (candidate.Context.TryBeginStop())
            {
                StopFailedStart(candidate.Context, plugin);
            }
            else
            {
                // Start may have subscribed a handler that is still running on another thread.
                _failedStarts.Add((candidate.Context, plugin));
            }
            throw;
        }
    }

    private void FinishFailedStarts()
    {
        for (var index = _failedStarts.Count - 1; index >= 0; index--)
        {
            var failed = _failedStarts[index];
            if (failed.Context.TryBeginStop())
            {
                _failedStarts.RemoveAt(index);
                StopFailedStart(failed.Context, failed.Plugin);
            }
        }
    }

    private void StopFailedStart(PluginLoadContext context, IPlugin plugin)
    {
        try
        {
            plugin.Stop();
        }
        catch (Exception exception)
        {
            writeLog($"Error stopping partially initialized plugin {context.PluginPath}: {exception}");
        }
        finally
        {
            context.Unload();
        }
    }

    private void AttachViews()
    {
        var plugins = _slots.Values.Select(slot => slot.Active).OfType<RunningPlugin>().ToArray();
        var settings = Array.AsReadOnly(plugins.Select(plugin => plugin.Settings).ToArray());
        var views = plugins.Select(plugin => plugin.Instance).OfType<IConfigurationView>().ToList();
        if (builtInView is not null)
        {
            if (views.Count == 0)
            {
                views.Add(builtInView);
            }
            else if (_usingBuiltInView)
            {
                builtInView.Attach([]);
            }
        }
        _usingBuiltInView = builtInView is not null && views.Contains(builtInView);
        foreach (var view in views)
        {
            try
            {
                view.Attach(settings);
            }
            catch (Exception exception)
            {
                writeLog($"Cannot attach configuration view {view.GetType().FullName}: {exception}");
            }
        }
    }

    public void Dispose()
    {
        FinishFailedStarts();
        foreach (var slot in _slots.Values)
        {
            slot.Pending?.Context.Unload();
            if (slot.Active is not { } plugin)
            {
                continue;
            }
            try
            {
                plugin.Instance.Stop();
            }
            catch (Exception exception)
            {
                writeLog($"Cannot stop {slot.Path}: {exception}");
            }
            finally
            {
                plugin.Context.Unload();
            }
        }
        lock (_slots)
        {
            _slots.Clear();
        }
    }

    private static Candidate? Prepare(string path)
    {
        AssemblyName name;
        try
        {
            name = AssemblyName.GetAssemblyName(path);
        }
        catch (BadImageFormatException)
        {
            return null; // Native dependencies can be deployed next to the plugin.
        }
        if (AssemblyName.ReferenceMatchesDefinition(name, typeof(IPlugin).Assembly.GetName()))
        {
            return null;
        }

        var context = new PluginLoadContext(path);
        try
        {
            using var stream = File.OpenRead(path);
            var assembly = context.LoadFromStream(stream);
            var entries = assembly.GetExportedTypes()
                .Where(type => type.IsClass && !type.IsAbstract && typeof(IPlugin).IsAssignableFrom(type))
                .ToArray();
            if (entries.Length == 0)
            {
                context.Unload();
                return null;
            }
            if (entries.Length != 1)
            {
                throw new InvalidDataException("A plugin DLL must contain exactly one public IPlugin implementation.");
            }
            var entry = entries[0];
            if (entry.ContainsGenericParameters || entry.GetConstructor(Type.EmptyTypes) is null)
            {
                throw new InvalidDataException("The plugin entry must be a concrete, closed type with a public parameterless constructor.");
            }
            return new Candidate(context, entry, assembly.GetName().Name ?? Path.GetFileNameWithoutExtension(path));
        }
        catch
        {
            context.Unload();
            throw;
        }
    }
}
