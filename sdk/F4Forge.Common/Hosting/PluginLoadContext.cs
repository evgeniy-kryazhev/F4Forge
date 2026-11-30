using System.Reflection;
using System.Runtime.Loader;

namespace F4Forge.Hosting;

using F4Forge.Plugins;

internal sealed class PluginLoadContext(string assemblyPath) : AssemblyLoadContext(isCollectible: true)
{
    private readonly AssemblyDependencyResolver _resolver = new(assemblyPath);
    private readonly string _directory = Path.GetDirectoryName(assemblyPath)!;
    internal string PluginPath { get; } = assemblyPath;
    private readonly Lock _callbackGate = new();
    private int _activeCallbacks;
    private bool _stopping;

    // A publisher may already hold a snapshot of the old handlers when Unload removes them.
    internal bool TryEnterCallback()
    {
        lock (_callbackGate)
        {
            if (_stopping)
            {
                return false;
            }
            _activeCallbacks++;
            return true;
        }
    }

    internal void ExitCallback()
    {
        lock (_callbackGate)
        {
            _activeCallbacks--;
        }
    }

    internal bool TryBeginStop()
    {
        lock (_callbackGate)
        {
            _stopping = true;
            return _activeCallbacks == 0;
        }
    }

    protected override Assembly? Load(AssemblyName assemblyName)
    {
        var sdkAssembly = typeof(IPlugin).Assembly;
        if (assemblyName.Name == sdkAssembly.GetName().Name)
        {
            return sdkAssembly;
        }
        var path = _resolver.ResolveAssemblyToPath(assemblyName);
        if (path is null)
        {
            var adjacentAssembly = Path.Combine(_directory, assemblyName.Name + ".dll");
            if (File.Exists(adjacentAssembly))
            {
                path = adjacentAssembly;
            }
        }
        if (path is null)
        {
            return null;
        }
        // Dependency DLLs must remain replaceable, just like the plugin's main DLL.
        using var assemblyStream = File.OpenRead(path);
        return LoadFromStream(assemblyStream);
    }

    protected override nint LoadUnmanagedDll(string unmanagedDllName)
    {
        var path = _resolver.ResolveUnmanagedDllToPath(unmanagedDllName);
        return path is null ? 0 : LoadUnmanagedDllFromPath(path);
    }
}
