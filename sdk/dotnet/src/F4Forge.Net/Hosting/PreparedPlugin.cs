using System.Runtime.CompilerServices;

namespace F4Forge.Net.Hosting;

internal sealed class PreparedPlugin(string path, PluginLoadContext context, Type entry, PluginShadow? shadow) : IDisposable
{
    private PluginLoadContext? _context = context;
    private Type? _entry = entry;
    private bool _transferred;

    internal string Path { get; } = path;
    internal PluginShadow? Shadow { get; } = shadow;
    internal PluginLoadContext Context => _context!;
    internal Type Entry => _entry!;

    internal void Transfer() => _transferred = true;

    public void Dispose()
    {
        var owner = _context;
        _context = null;
        _entry = null;
        if (!_transferred)
        {
            owner?.Unload();
            // A prepared candidate has not executed plugin code or loaded native imports.
            PluginFiles.DeleteShadow(Shadow?.Path, System.Console.Error.WriteLine);
        }
    }
}

internal sealed class RetiredPlugin(WeakReference context, PluginShadow? shadow, bool cleanupFailed)
{
    internal async Task<bool> ReleaseAsync(Action<string> report, CancellationToken cancellationToken)
    {
        // Unload is cooperative. Never start the replacement if the old assembly
        // is still rooted, or if its cleanup reported an error.
        for (var attempt = 0; context.IsAlive && attempt < 20; attempt++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            Collect();
            await Task.Delay(250, cancellationToken).ConfigureAwait(false);
        }
        if (context.IsAlive || cleanupFailed)
        {
            report($"Retaining shadow directory '{shadow?.Path}': plugin unload or cleanup did not complete.");
            return false;
        }
        return shadow is null || shadow.Release(report);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void Collect() => GC.Collect();
}
