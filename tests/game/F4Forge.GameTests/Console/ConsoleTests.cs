using F4Forge.Net.Console;
using F4Forge.Testing;

namespace F4Forge.GameTests.Console;

[GameTestSuite("Console")]
public sealed class ConsoleTests
{
    [GameTest]
    public void ExecuteReachesARegisteredHandler(GameTestContext test)
    {
        IReadOnlyList<string>? received = null;
        var handler = new GameConsole(test.Messages).AddHandler("f4ftest_probe", command => received = command.Arguments);
        test.OnCleanup(handler.Dispose);

        test.Messages.Call<bool>("console.execute", new { Command = "f4ftest_probe alpha 42" });

        test.Assert.Equal("alpha 42", string.Join(" ", test.Assert.NotNull(received)));
    }
}
