using F4Forge.Net.Saves.Events;
using F4Forge.Testing;

namespace F4Forge.GameTests.Saves;

[GameTestSuite("Saves")]
public sealed class SaveEventTests
{
    // Writes a save named F4ForgeGameTests in the test profile's save folder.
    [GameTest(TimeoutSeconds = 60)]
    [Covers(typeof(SaveSavingEvent)), Covers(typeof(SaveSavedEvent))]
    public async Task SavingPublishesSavingAndSaved(GameTestContext test)
    {
        var saving = test.ExpectEvent<SaveSavingEvent>();
        var saved = test.ExpectEvent<SaveSavedEvent>();

        await test.RunConsoleAsync("save F4ForgeGameTests");

        await saving;
        await saved;
    }
}
