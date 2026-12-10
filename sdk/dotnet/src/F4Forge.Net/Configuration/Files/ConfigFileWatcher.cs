using F4Forge.Net.Plugins;

namespace F4Forge.Configuration;

internal sealed class ConfigFileWatcher : IDisposable
{
    private static readonly TimeSpan QuietPeriod = TimeSpan.FromMilliseconds(250);
    private readonly FileSystemWatcher _watcher;
    private readonly CancellationTokenSource _stop = new();
    private readonly SemaphoreSlim _wake = new(0, 1);
    private readonly string _name;
    private int _disposed;

    internal ConfigFileWatcher(string path, Func<CancellationToken, Task> reload, PluginLifetime? lifetime)
    {
        var directory = ConfigStorage.EnsureDirectory(path);
        _name = Path.GetFileName(path);
        _watcher = new FileSystemWatcher(directory, _name)
        {
            NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite | NotifyFilters.Size
        };
        try
        {
            _watcher.Changed += OnChange;
            _watcher.Created += OnChange;
            _watcher.Deleted += OnChange;
            _watcher.Renamed += OnChange;
            _watcher.Error += OnError;
            _watcher.EnableRaisingEvents = true;
            var token = _stop.Token;
            // Rescan once to cover changes between the initial read and enabling the watcher.
            Signal();
            Completion = lifetime is null
                ? Task.Run(() => RunAsync(reload, token))
                : lifetime.Run(() => Task.Run(() => RunAsync(reload, token)));
        }
        catch
        {
            _watcher.Dispose();
            _stop.Dispose();
            _wake.Dispose();
            throw;
        }
    }

    internal Task Completion { get; }

    private void OnChange(object sender, FileSystemEventArgs args)
    {
        if (StringComparer.OrdinalIgnoreCase.Equals(args.Name, _name)
            || args is RenamedEventArgs renamed && StringComparer.OrdinalIgnoreCase.Equals(renamed.OldName, _name))
        {
            Signal();
        }
    }

    private void OnError(object sender, ErrorEventArgs args) => Signal();

    private void Signal()
    {
        if (Volatile.Read(ref _disposed) != 0)
        {
            return;
        }
        try
        {
            _wake.Release();
        }
        catch (Exception exception) when (exception is SemaphoreFullException or ObjectDisposedException)
        {
            // A wakeup is already pending, or the worker was disposed.
        }
    }

    private async Task RunAsync(Func<CancellationToken, Task> reload, CancellationToken token)
    {
        try
        {
            while (true)
            {
                await _wake.WaitAsync(token).ConfigureAwait(false);
                while (await _wake.WaitAsync(QuietPeriod, token).ConfigureAwait(false))
                {
                    // Restart the quiet period after the most recent signal.
                }
                await reload(token).ConfigureAwait(false);
            }
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
        }
    }

    public void Dispose()
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0)
        {
            return;
        }
        try
        {
            _watcher.Dispose();
        }
        finally
        {
            _stop.Cancel();
            _ = ReleaseAsync();
        }
    }

    private async Task ReleaseAsync()
    {
        try
        {
            await Completion.ConfigureAwait(false);
        }
        finally
        {
            _stop.Dispose();
            _wake.Dispose();
        }
    }
}
