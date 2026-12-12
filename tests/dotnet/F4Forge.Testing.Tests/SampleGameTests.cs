using F4Forge.Net.Actors.Queries;
using F4Forge.Net.Saves.Events;

namespace F4Forge.Testing.Tests;

// Discovered by the catalog tests; executed by the runner tests through a fake host.
[GameTestSuite("Sample")]
public sealed class SampleGameTests
{
    public static readonly List<string> Cleanups = [];
    public static bool RanOnGameThread;

    [GameTest]
    [Covers(typeof(GetActorValue))]
    [CoversNative("RE::Actor::GetActorValue")]
    public void Passes(GameTestContext test)
    {
        RanOnGameThread = FakeGameTestHost.OnGameThread;
        test.Assert.Equal(2, 1 + 1);
    }

    [GameTest]
    public void FailsAnExpectation(GameTestContext test)
    {
        test.Assert.Equal(3, 1 + 1);
    }

    [GameTest]
    public void Throws(GameTestContext test)
    {
        throw new InvalidOperationException("Boom");
    }

    [GameTest]
    public void Skips(GameTestContext test)
    {
        test.Skip("Optional mod missing");
    }

    [GameTest(TimeoutSeconds = 0.2)]
    public async Task NeverFinishes(GameTestContext test)
    {
        await Task.Delay(Timeout.Infinite, CancellationToken.None);
    }

    [GameTest(TimeoutSeconds = 0.2)]
    [Covers(typeof(SaveLoadedEvent))]
    public async Task WaitsForAnEventThatNeverComes(GameTestContext test)
    {
        await test.ExpectEvent<SaveLoadedEvent>();
    }

    [GameTest(TimeoutSeconds = 2)]
    public async Task ReceivesAnEvent(GameTestContext test)
    {
        var loaded = test.ExpectEvent<SaveLoadedEvent>(notification => notification.SaveName == "Test");
        await test.RunConsoleAsync("load Test");
        var notification = await loaded;
        test.Assert.True(notification.Success);
    }

    [GameTest]
    public void CleansUpInReverseOrder(GameTestContext test)
    {
        test.OnCleanup(() => Cleanups.Add("first"));
        test.OnCleanup(() => Cleanups.Add("second"));
    }

    [GameTest]
    public void FailsInCleanup(GameTestContext test)
    {
        test.OnCleanup(() => throw new InvalidOperationException("Cannot restore"));
    }
}

[GameTestSuite("Invalid")]
public sealed class InvalidGameTests
{
    [GameTest]
    public void WrongParameters()
    {
    }

    [GameTest]
    public int WrongReturnType(GameTestContext test) => 0;
}

[GameTestSuite("Duplicate")]
public sealed class DuplicateGameTestsA
{
    [GameTest]
    public void Same(GameTestContext test)
    {
    }
}

[GameTestSuite("Duplicate")]
public sealed class DuplicateGameTestsB
{
    [GameTest]
    public void Same(GameTestContext test)
    {
    }
}
