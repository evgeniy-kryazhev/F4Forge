namespace F4Forge.Net.Plugins;

/// <summary>A managed plugin entry point discovered inside its isolated assembly context.</summary>
public interface IPlugin : IAsyncDisposable
{
    /// <summary>Starts the plugin and registers its message handlers.</summary>
    /// <param name="context">Plugin-owned services; registrations are cleaned up automatically.</param>
    /// <param name="cancellationToken">Cancelled when the host stops the plugin.</param>
    Task StartAsync(PluginContext context, CancellationToken cancellationToken);
}
