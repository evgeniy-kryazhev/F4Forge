using F4Forge.Configuration;
using F4Forge.Plugins;

namespace F4Forge.Tests;

public sealed class ConfigurationTests
{
    public class BaseSettings : IConfiguration
    {
        public bool Enabled { get; set; } = true;
    }

    public sealed class Settings : BaseSettings
    {
        private int _radius = 12;
        public int Radius
        {
            get => _radius;
            set => _radius = Math.Clamp(value, 0, 100);
        }

        public static int StaticValue { get; set; }
        public int Field = 5;
        public int ReadOnly => 1;
        public int PrivateSetter { get; private set; }
        public int InitialOnly { get; init; }
        public int this[int index]
        {
            get => index;
            set { }
        }
    }

    [Fact]
    public void FactoryReturnsSharedInstanceAndReflectionSelectsOnlyEditableProperties()
    {
        var context = new PluginContext().Configuration;
        var supplied = new Settings();
        var registered = context.AddConfiguration(() => supplied);
        Assert.Same(supplied, registered);
        Assert.Same(registered, context.AddConfiguration<Settings>(() => throw new InvalidOperationException()));
        var section = Assert.Single(context.Sections);
        Assert.Same(registered, section.Instance);
        Assert.Equal(["Enabled", "Radius"], section.Properties.Select(property => property.Name));
    }

    [Fact]
    public void ContextEditsPublishActualValuesWhileDirectAssignmentsStaySilent()
    {
        var context = new ConfigurationContext();
        var settings = context.AddConfiguration<Settings>();
        var changes = new List<ConfigurationChangedEventArgs>();
        context.Changed += (sender, change) =>
        {
            Assert.Same(context, sender);
            Assert.Same(settings, change.Configuration);
            Assert.Equal(settings.Radius, change.NewValue);
            changes.Add(change);
        };
        settings.Radius = 20;
        Assert.True(context.SetValue(settings, nameof(settings.Radius), 105));
        Assert.False(context.SetValue(settings, nameof(settings.Radius), 101));
        Assert.False(context.SetValue(settings, nameof(settings.Radius), 100));
        var change = Assert.Single(changes);
        Assert.Equal(nameof(settings.Radius), change.PropertyName);
        Assert.Equal(20, change.OldValue);
        Assert.Equal(100, context.GetValue(settings, nameof(settings.Radius)));
    }

    [Fact]
    public void InvalidEditsDoNotNotifyOrMutate()
    {
        var context = new ConfigurationContext();
        var settings = context.AddConfiguration<Settings>();
        context.Changed += (_, _) => Assert.Fail("Unexpected notification.");
        Assert.Throws<ArgumentException>(() => context.SetValue(new Settings(), "Radius", 1));
        Assert.Throws<ArgumentException>(() => context.SetValue(settings, "PrivateSetter", 1));
        Assert.Throws<ArgumentException>(() => context.SetValue(settings, "Radius", null));
        Assert.Throws<ArgumentException>(() => context.SetValue(settings, "Radius", "2"));
        Assert.Equal(12, settings.Radius);
    }

    [Fact]
    public void ContextPersistsEditsAndRestoresThemBeforeReturningTheInstance()
    {
        var directory = Directory.CreateTempSubdirectory("F4Forge-configuration-");
        try
        {
            var warnings = new List<string>();
            ConfigurationContext CreateContext() => new(new ConfigurationStore(directory.FullName, warnings.Add));
            var first = CreateContext();
            var initial = first.AddConfiguration<Settings>();
            first.SetValue(initial, nameof(initial.Radius), 35);
            var second = CreateContext();
            second.Changed += (_, _) => Assert.Fail("Restoring settings should precede publication.");
            var restored = second.AddConfiguration<Settings>();
            Assert.Equal(35, restored.Radius);
            Assert.True(restored.Enabled);
            Assert.Empty(warnings);
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }
}
