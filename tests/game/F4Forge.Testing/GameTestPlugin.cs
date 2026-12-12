using F4Forge.Net.Logging;
using F4Forge.Net.Plugins;
using F4Forge.Testing.Hosting;
using F4Forge.Testing.Results;
using F4Forge.Testing.Running;

namespace F4Forge.Testing;

/// <summary>
/// Base class for a plugin that contains in-game tests. Derive one public sealed class from it
/// in the test assembly. The plugin stays idle unless <c>run.json</c> is next to its DLL.
/// </summary>
public abstract class GameTestPlugin : IPlugin
{
    private readonly CancellationTokenSource _stopping = new();
    private Task _run = Task.CompletedTask;

    /// <inheritdoc />
    public Task StartAsync(PluginContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        var settings = GameTestRunSettings.Load(context.Directory);
        if (settings is null)
        {
            context.LogInfo($"No {GameTestRunSettings.FileName}; in-game tests are idle.");
            return Task.CompletedTask;
        }

        var host = new PluginGameTestHost(context);
        var store = new GameTestResultStore(settings.ResolveOutputDirectory(context.Directory));
        var session = new GameTestSession(host, settings, store);
        // Startup must not wait for the world; the session runs in the background
        // and stops when the plugin is disposed or hot-reloaded.
        _run = Task.Run(() => session.RunAsync(GetType().Assembly, _stopping.Token), CancellationToken.None);
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        await _stopping.CancelAsync();
        try
        {
            await _run;
        }
        catch (OperationCanceledException)
        {
            // The session was stopped with the plugin.
        }
        _stopping.Dispose();
        GC.SuppressFinalize(this);
    }
}
