using F4Forge.Net.Plugins;

namespace F4ForgePlugin;

/// <summary>Entry point discovered by the F4Forge host.</summary>
public sealed class Plugin : IPlugin
{
    /// <inheritdoc />
    public Task StartAsync(PluginContext context, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public ValueTask DisposeAsync()
    {
        return ValueTask.CompletedTask;
    }
}
