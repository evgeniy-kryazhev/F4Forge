using F4Forge.Configuration;
using F4Forge.Plugins;

namespace F4Forge.Tests.MenuFixture;

public sealed class MenuPlugin : IPlugin
{
    public void Start(PluginContext context)
    {
        context.Configuration.AddConfiguration<MenuSettings>();
    }
}

internal sealed class MenuSettings : IConfiguration
{
    public bool EnableMarker { get; set; }
}
