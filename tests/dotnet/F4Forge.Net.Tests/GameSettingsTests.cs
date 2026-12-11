using System.Runtime.InteropServices;
using System.Text.Json;
using F4Forge.Net.Game.Settings;
using F4Forge.Net.Interop;
using F4Forge.Net.Plugins;

namespace F4Forge.Net.Tests;

public sealed partial class GameSettingsTests : IDisposable
{
    private readonly NativeChannel _channel = new(Create());

    [LibraryImport("F4Forge.TestTransport", EntryPoint = "TestCreate")]
    private static partial ChannelBinding Create();

    [LibraryImport("F4Forge.TestTransport", EntryPoint = "TestDestroy")]
    private static partial void Destroy();

    [Fact]
    public async Task GameSettingsSendsTheBatchAndReadsTheNativeSnapshot()
    {
        var threadChecks = 0;
        using var thread = _channel.Register<object?, bool>("threading.is_game_thread", _ =>
        {
            threadChecks++;
            return true;
        });
        using var batch = _channel.Register<JsonElement, int>("game.settings.set_floats", arguments =>
        {
            Assert.Equal(0, arguments.GetProperty("collection").GetInt32());
            var updates = arguments.GetProperty("updates");
            Assert.Equal(2, updates.GetArrayLength());
            Assert.Equal("fSweetSpotHard", updates[0].GetProperty("name").GetString());
            Assert.Equal(800f, updates[0].GetProperty("value").GetSingle());
            Assert.Equal("fLockpickSkillSweetSpotBase", updates[1].GetProperty("name").GetString());
            Assert.Equal(0.2f, updates[1].GetProperty("value").GetSingle());
            return updates.GetArrayLength();
        });
        using var read = _channel.Register<JsonElement, object?>("game.settings.get", arguments =>
        {
            Assert.Equal(3, arguments.GetProperty("collection").GetInt32());
            return arguments.GetProperty("name").GetString() == "aColor:Display"
                ? new
                {
                    name = "aColor:Display",
                    collection = 2,
                    isPreference = true,
                    value = new { kind = 8, color = new { red = 0, green = 127, blue = 255, alpha = 128 } }
                }
                : null;
        });
        var context = new PluginContext(Path.GetTempPath(), _channel, _channel, _channel.Serializer);
        var settings = new GameSettings(context);

        Assert.Equal(2, await settings.SetFloatsAsync(SettingCollection.Game,
            [new("fSweetSpotHard", 800f), new("fLockpickSkillSweetSpotBase", 0.2f)]));
        Assert.Equal(new SettingSnapshot("aColor:Display", SettingCollection.IniPreferences, true,
            new SettingValue(SettingKind.Rgba, Color: new SettingColor(0, 127, 255, 128))),
            await settings.GetAsync(SettingCollection.EffectiveIni, "aColor:Display"));
        Assert.Null(await settings.GetAsync(SettingCollection.EffectiveIni, "aMissing:Display"));
        Assert.Equal(3, threadChecks);
    }

    public void Dispose() => Destroy();
}
