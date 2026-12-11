using System.Runtime.InteropServices;

namespace F4Forge.Net.Hosting;

// The retired generation can keep its shadow without rooting the load context.
internal sealed class PluginShadow(string path)
{
    private readonly List<(nint Handle, string Path)> _nativeLibraries = [];
    private bool _nativeReleaseFailed;

    internal string Path { get; } = path;

    internal nint LoadNativeLibrary(string libraryPath)
    {
        var handle = NativeLibrary.Load(libraryPath);
        try
        {
            lock (_nativeLibraries)
            {
                // Each load owns a reference, even if Windows returns the same handle.
                _nativeLibraries.Add((handle, libraryPath));
            }
        }
        catch
        {
            NativeLibrary.Free(handle);
            throw;
        }
        return handle;
    }

    internal bool Release(Action<string> report)
    {
        // The context has been collected and cannot resolve any more imports.
        // Keep these references until explicit release: a failed plugin cleanup
        // can leave native code running even after its managed context is gone.
        while (_nativeLibraries.Count > 0)
        {
            var library = _nativeLibraries[^1];
            _nativeLibraries.RemoveAt(_nativeLibraries.Count - 1);
            try
            {
                NativeLibrary.Free(library.Handle);
            }
            catch (InvalidOperationException exception)
            {
                _nativeReleaseFailed = true;
                report($"Cannot release native library '{library.Path}': {exception.Message}");
            }
        }
        if (_nativeReleaseFailed)
        {
            return false;
        }
        PluginFiles.DeleteShadow(Path, report);
        return true;
    }
}
