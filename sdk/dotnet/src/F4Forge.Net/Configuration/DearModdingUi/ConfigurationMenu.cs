using System.Security.Cryptography;
using System.Text;
using F4Forge.Net.Interop;
using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;
using F4Forge.Net.Plugins;
using F4Forge.Net.UI.DearModdingUi;
using F4Forge.Net.UI.DearModdingUi.Queries;

namespace F4Forge.Configuration.DearModdingUi;

internal sealed class ConfigurationMenu(NativeChannel channel, Action<string> report)
{
    private readonly object _gate = new();
    private readonly Dictionary<string, PageRegistration> _registeredPages = new(StringComparer.Ordinal);

    internal void Attach(string relativePath, ConfigStore config, PluginLifetime lifetime)
    {
        var path = relativePath.Replace('\\', '/');
        var digest = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(path.ToUpperInvariant())));
        var label = ConfigurationControl.Label(Path.ChangeExtension(path, null));
        Attach(new PageRegistration($"f4forge.plugin.{digest}", label, "settings", "Settings",
            $"Configuration for {label}."), config, lifetime);
    }

    internal void AttachFramework(FrameworkConfiguration configuration)
    {
        var summary = FrameworkConfiguration.HotReloadDescription;
        if (configuration.HotReloadForced)
        {
            summary += " F4FORGE_HOT_RELOAD=1 currently forces this option on.";
        }
        Attach(new PageRegistration("f4forge", "F4Forge", "hot-reload", "Hot Reload", summary,
            new CategoryRegistration("development", "Development")), configuration.Config, configuration.Lifetime);
    }

    private void Attach(PageRegistration registration, ConfigStore config, PluginLifetime lifetime)
    {
        ConfigurationPage? page = null;
        try
        {
            var status = ReadStatus();
            if (!status.CanUpdate)
            {
                return;
            }

            PageRegistration? registered;
            lock (_gate)
            {
                _registeredPages.TryGetValue(registration.Owner, out registered);
            }
            if (registered is null && status.State != "pending" && !status.RegistrationOpen)
            {
                return;
            }

            registration = registered ?? registration;
            page = new ConfigurationPage(this, channel, config, lifetime, registration, report);
            page.Register();
            lock (_gate)
            {
                _registeredPages.TryAdd(registration.Owner, registration);
            }
            lifetime.Own(page);
            page.Refresh();
        }
        catch (MessageException exception) when (exception.Code == "method_not_found" && page is null)
        {
            // The optional native routes may be absent from the host.
        }
        catch (ObjectDisposedException) when (lifetime.Token.IsCancellationRequested)
        {
            page?.Dispose();
        }
        catch (Exception exception)
        {
            page?.Dispose();
            report($"Could not register the settings page for '{config.StorageName}': {exception.Message}");
        }
    }

    internal DearModdingUiStatus ReadStatus() => channel.Query(new GetDearModdingUiStatus());

    internal void Execute(ICommand<bool> command)
    {
        if (!channel.Execute(command))
        {
            throw new InvalidOperationException($"Dear Modding UI declined '{command.MethodName}'.");
        }
    }

    internal sealed record PageRegistration(string Owner, string ClientLabel, string Id, string Label, string Summary,
        CategoryRegistration? Category = null);

    internal sealed record CategoryRegistration(string Id, string Label);
}
