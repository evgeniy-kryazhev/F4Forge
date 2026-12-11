using System.Reflection;
using System.Runtime.Loader;
using F4Forge.Net.Plugins;

namespace F4Forge.Net.Hosting;

internal sealed class PluginLoadContext(string assemblyPath, PluginShadow? shadow) : AssemblyLoadContext(isCollectible: true)
{
    private readonly AssemblyDependencyResolver _resolver = new(assemblyPath);
    private readonly string _directory = Path.GetDirectoryName(assemblyPath)!;

    protected override Assembly? Load(AssemblyName assemblyName)
    {
        var sdkAssembly = typeof(IPlugin).Assembly;
        if (assemblyName.Name == sdkAssembly.GetName().Name)
        {
            return sdkAssembly;
        }
        var path = _resolver.ResolveAssemblyToPath(assemblyName);
        if (shadow is not null && path is not null && !PluginFiles.Contains(_directory, path))
        {
            path = null;
        }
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
        if (shadow is not null)
        {
            if (path is not null && !PluginFiles.Contains(_directory, path))
            {
                throw new DllNotFoundException($"Native dependency '{unmanagedDllName}' must be deployed with the plugin.");
            }
            if (path is null && Path.GetFileName(unmanagedDllName) == unmanagedDllName)
            {
                var filename = Path.HasExtension(unmanagedDllName) ? unmanagedDllName : unmanagedDllName + ".dll";
                var adjacent = Path.Combine(_directory, filename);
                if (File.Exists(adjacent))
                {
                    path = adjacent;
                }
            }
        }
        if (path is null)
        {
            return 0;
        }
        return shadow is null ? LoadUnmanagedDllFromPath(path) : shadow.LoadNativeLibrary(path);
    }
}
