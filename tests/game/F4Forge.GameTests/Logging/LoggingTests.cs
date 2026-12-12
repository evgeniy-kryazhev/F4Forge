using F4Forge.Net.Logging.Commands;
using F4Forge.Net.Operations;
using F4Forge.Testing;

namespace F4Forge.GameTests.Logging;

[GameTestSuite("Logging")]
public sealed class LoggingTests
{
    [GameTest]
    [Covers(typeof(WriteLog))]
    public void WriteLogAcceptsEveryLevel(GameTestContext test)
    {
        foreach (var level in new[] { "info", "warning", "error" })
        {
            test.Assert.True(test.Messages.Execute(new WriteLog(level, "F4Forge.GameTests", $"Game test log line ({level}).")));
        }
    }
}
