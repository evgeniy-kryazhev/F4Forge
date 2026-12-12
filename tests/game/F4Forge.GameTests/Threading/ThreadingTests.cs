using F4Forge.Testing;

namespace F4Forge.GameTests.Threading;

[GameTestSuite("Threading")]
public sealed class ThreadingTests
{
    private const string IsGameThread = "threading.is_game_thread";

    [GameTest]
    public void SynchronousTestsRunOnTheGameThread(GameTestContext test)
    {
        test.Assert.True(test.Messages.Call<bool>(IsGameThread, null));
    }

    [GameTest]
    public async Task GameReturnsToTheGameThread(GameTestContext test)
    {
        test.Assert.False(test.Messages.Call<bool>(IsGameThread, null), "The async body should start off the game thread.");
        test.Assert.True(await test.Game(() => test.Messages.Call<bool>(IsGameThread, null)));
    }
}
