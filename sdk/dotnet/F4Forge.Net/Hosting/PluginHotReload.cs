using System.Diagnostics;

namespace F4Forge.Net.Hosting;

// One worker serializes all deployment changes. FileSystemWatcher is a wakeup,
// not the source of truth; periodic rescans recover missed and overflowed events.
internal sealed class PluginHotReload : IDisposable
{
    private static readonly TimeSpan QuietPeriod = TimeSpan.FromMilliseconds(750);
    private readonly string _root;
    private readonly Func<string, CancellationToken, Task> _reload;
    private readonly Action<string> _report;
    private readonly FileSystemWatcher _watcher;
    private readonly CancellationTokenSource _stop = new();
    private readonly SemaphoreSlim _wake = new(0, 1);
    private readonly object _gate = new();
    private readonly TaskCompletionSource _completed = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private Dictionary<string, string> _baseline;
    private bool _started;
    private bool _disposed;

    internal PluginHotReload(string root, Func<string, CancellationToken, Task> reload, Action<string> report)
    {
        _root = root;
        _reload = reload;
        _report = report;
        try
        {
            _baseline = PluginFiles.Capture(root);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            _baseline = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            _report($"Initial hot reload scan could not complete: {exception.Message}");
        }
        _watcher = new FileSystemWatcher(root)
        {
            IncludeSubdirectories = true,
            NotifyFilter = NotifyFilters.FileName | NotifyFilters.DirectoryName | NotifyFilters.LastWrite | NotifyFilters.Size
        };
        _watcher.Changed += OnChange;
        _watcher.Created += OnChange;
        _watcher.Deleted += OnChange;
        _watcher.Renamed += OnChange;
        _watcher.Error += OnError;
        _watcher.EnableRaisingEvents = true;
    }

    internal Task Completion => _completed.Task;

    internal void Start()
    {
        lock (_gate)
        {
            if (_disposed || _started)
            {
                return;
            }
            _started = true;
            _ = Task.Run(RunAsync);
        }
    }

    private void OnChange(object sender, FileSystemEventArgs args) => Wake();
    private void OnError(object sender, ErrorEventArgs args) => Wake();

    private void Wake()
    {
        try
        {
            _wake.Release();
        }
        catch (SemaphoreFullException)
        {
            // A rescan is already pending.
        }
    }

    private async Task RunAsync()
    {
        var token = _stop.Token;
        Dictionary<string, string>? candidate = null;
        long observed = 0;
        try
        {
            while (!token.IsCancellationRequested)
            {
                // Do not repeatedly open every DLL while idle or while a build
                // is actively writing. Missed notifications are still recovered
                // by a periodic content scan.
                var signaled = await _wake.WaitAsync(candidate is null
                    ? TimeSpan.FromSeconds(5) : QuietPeriod, token).ConfigureAwait(false);
                if (signaled)
                {
                    await Task.Delay(QuietPeriod, token).ConfigureAwait(false);
                    _wake.Wait(0);
                }
                try
                {
                    var current = PluginFiles.Capture(_root);
                    if (PluginFiles.Same(_baseline, current))
                    {
                        candidate = null;
                        continue;
                    }
                    if (candidate is null || !PluginFiles.Same(candidate, current))
                    {
                        candidate = current;
                        observed = Stopwatch.GetTimestamp();
                        continue;
                    }
                    if (Stopwatch.GetElapsedTime(observed) < QuietPeriod)
                    {
                        continue;
                    }

                    var changed = _baseline.Keys.Concat(current.Keys).Distinct(StringComparer.OrdinalIgnoreCase)
                        .Where(path => !_baseline.TryGetValue(path, out var oldHash) ||
                            !current.TryGetValue(path, out var newHash) || oldHash != newHash).ToArray();
                    var assemblies = _baseline.Keys.Concat(current.Keys).Distinct(StringComparer.OrdinalIgnoreCase)
                        .Where(PluginFiles.IsAssembly)
                        .Where(path => changed.Any(file => PluginFiles.Contains(Path.GetDirectoryName(path)!, file)))
                        .OrderBy(path => current.ContainsKey(path) ? 1 : 0)
                        .ThenBy(path => path, StringComparer.OrdinalIgnoreCase).ToArray();

                    _baseline = current;
                    candidate = null;
                    foreach (var path in assemblies)
                    {
                        token.ThrowIfCancellationRequested();
                        try
                        {
                            await ReloadWithRetryAsync(path, token).ConfigureAwait(false);
                        }
                        catch (Exception exception) when (!token.IsCancellationRequested)
                        {
                            _report($"Hot reload failed for '{path}': {exception}");
                        }
                    }
                }
                catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
                {
                    // A deployment may temporarily disappear or be locked by the
                    // compiler. Require a fresh stable observation after failure.
                    candidate = null;
                }
            }
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
        }
        catch (Exception exception)
        {
            _report($"Hot reload watcher stopped: {exception}");
        }
        finally
        {
            _completed.TrySetResult();
        }
    }

    private async Task ReloadWithRetryAsync(string path, CancellationToken token)
    {
        for (var attempt = 0; ; attempt++)
        {
            try
            {
                await _reload(path, token).ConfigureAwait(false);
                return;
            }
            catch (Exception exception) when (attempt < 3 &&
                (exception is IOException or UnauthorizedAccessException))
            {
                await Task.Delay(250, token).ConfigureAwait(false);
            }
        }
    }

    public void Dispose()
    {
        lock (_gate)
        {
            if (_disposed)
            {
                return;
            }
            _disposed = true;
            _watcher.Dispose();
            _stop.Cancel();
            if (!_started)
            {
                _completed.TrySetResult();
            }
        }
    }
}
