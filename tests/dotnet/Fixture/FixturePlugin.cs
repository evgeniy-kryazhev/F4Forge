using F4Forge.Tests.FixtureDependency;

namespace F4Forge.Tests.Fixture;

using F4Forge.Actors;
using F4Forge.Bridge;
using F4Forge.Configuration;
using F4Forge.Plugins;

public sealed class FixturePlugin : IPlugin, IConfigurationView
{
    private sealed class Settings : IConfiguration
    {
        public int Radius { get; set; } = 12;
    }

    private string? _viewReport;

    public void Start(PluginContext context)
    {
        var directory = context.Directory;
        if (File.Exists(Path.Combine(directory, "configuration-view")))
        {
            _viewReport = Path.Combine(directory, "configuration-view.txt");
            var settings = context.Configuration.AddConfiguration<Settings>();
            context.Configuration.Changed += (_, _) =>
                File.WriteAllText(Path.Combine(directory, "live-radius.txt"), settings.Radius.ToString());
        }
        if (File.Exists(Path.Combine(directory, "death-probe")))
        {
            void OnDeath(Actor actor)
            {
                File.AppendAllLines(Path.Combine(directory, "deaths.txt"), [actor.Handle.ToString("X")]);
                ActorEvents.OnDeath -= OnDeath;
            }
            ActorEvents.OnDeath += OnDeath;
        }
        if (File.Exists(Path.Combine(directory, "fail-start")))
        {
            Bridge.On<int>("FailedPluginProbe", (_, _) =>
            {
                throw new InvalidOperationException("A failed plugin received an event after unloading.");
            });
            throw new InvalidOperationException("Fixture initialization failed.");
        }

        var marker = Path.Combine(directory, "initialized.txt");
        File.AppendAllLines(marker, [FixtureValues.Identity(directory)]);
    }

    public void Attach(IReadOnlyList<PluginConfiguration> plugins)
    {
        if (_viewReport is null)
        {
            return;
        }
        File.WriteAllLines(_viewReport, plugins.Select(plugin => plugin.PluginName));
        foreach (var plugin in plugins)
        {
            foreach (var section in plugin.Context.Sections)
            {
                plugin.Context.SetValue(section.Instance, nameof(Settings.Radius), 27);
            }
        }
    }
}
