using F4Forge.Configuration;
using F4Forge.Plugins;

namespace F4Forge.Tests.MenuFixture;

public sealed class MenuPlugin : IPlugin
{
    public void Start(PluginContext context)
    {
        context.Configuration.AddConfiguration<MenuSettings>();
        context.Configuration.Changed += (_, change) =>
        {
            if (change.PropertyName == nameof(MenuSettings.EnableMarker) && change.NewValue is true)
            {
                if (!context.RequestReload("HelloWorld.dll"))
                {
                    throw new InvalidOperationException("HelloWorld is missing from the host.");
                }
            }
        };
    }
}

internal sealed class MenuSettings : IConfiguration
{
    public bool EnableMarker { get; set; }
}
