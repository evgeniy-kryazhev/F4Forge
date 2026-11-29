using System.Reflection;

namespace F4Forge.Hosting;

using F4Forge.Logging;
using F4Forge.Configuration;
using F4Forge.Plugins;

internal sealed class PluginLoader(Action<string> writeLog, IConfigurationView? builtInView = null)
{
    private readonly List<IPlugin> _plugins = [];
    private readonly List<PluginConfiguration> _configurations = [];

    public int LoadedPluginCount => _plugins.Count;

    public void LoadDirectory(string directory)
    {
        Directory.CreateDirectory(directory);
        var paths = Directory.GetFiles(directory, "*.dll", SearchOption.AllDirectories);
        Array.Sort(paths, StringComparer.OrdinalIgnoreCase);

        foreach (var path in paths)
        {
            try
            {
                LoadAssembly(Path.GetFullPath(path));
            }
            catch (Exception exception)
            {
                writeLog($"{path}: {exception}");
            }
        }
        var configurations = Array.AsReadOnly(_configurations.ToArray());
        var views = _plugins.OfType<IConfigurationView>().ToList();
        if (views.Count == 0 && builtInView is not null)
        {
            views.Add(builtInView);
        }
        foreach (var view in views)
        {
            try
            {
                view.Attach(configurations);
            }
            catch (Exception exception)
            {
                writeLog($"Cannot attach configuration view {view.GetType().FullName}: {exception}");
            }
        }
    }

    private void LoadAssembly(string path)
    {
        AssemblyName name;
        try
        {
            name = AssemblyName.GetAssemblyName(path);
        }
        catch (BadImageFormatException)
        {
            return; // Native dependencies can be deployed next to the plugin.
        }
        if (AssemblyName.ReferenceMatchesDefinition(name, typeof(IPlugin).Assembly.GetName()))
        {
            return;
        }

        var context = new PluginLoadContext(path);
        var initialized = false;
        try
        {
            using var stream = File.OpenRead(path);
            var assembly = context.LoadFromStream(stream);
            var entries = assembly.GetExportedTypes()
                .Where(type => type.IsClass && !type.IsAbstract && typeof(IPlugin).IsAssignableFrom(type))
                .ToArray();
            if (entries.Length == 0)
            {
                return;
            }
            if (entries.Length != 1)
            {
                throw new InvalidDataException("A plugin DLL must contain exactly one public IPlugin implementation.");
            }

            var plugin = (IPlugin)Activator.CreateInstance(entries[0])!;
            var pluginName = name.Name ?? Path.GetFileNameWithoutExtension(path);
            var log = new PluginLogger(pluginName, writeLog);
            var directory = Path.GetDirectoryName(path)!;
            var settingsDirectory = Path.Combine(directory, pluginName + ".settings");
            var configuration = new ConfigurationContext(new ConfigurationStore(settingsDirectory, log.Warn));
            var pluginContext = new PluginContext(directory, log) { Configuration = configuration };
            plugin.Start(pluginContext);
            _plugins.Add(plugin);
            _configurations.Add(new PluginConfiguration(pluginName, configuration));
            initialized = true;
        }
        finally
        {
            if (!initialized)
            {
                context.Unload();
            }
        }
    }
}
