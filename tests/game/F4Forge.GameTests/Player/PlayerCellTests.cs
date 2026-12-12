using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;
using F4Forge.Net.Player.Events;
using F4Forge.Net.Player.Queries;
using F4Forge.Testing;

namespace F4Forge.GameTests.Player;

[GameTestSuite("Player")]
public sealed class PlayerCellTests
{
    // Every installation has the Commonwealth worldspace and the QASmoke test cell.
    private const string ElsewhereCommand = "cow Commonwealth 0 0";
    private const string ReturnCommand = "coc QASmoke";

    [GameTest(TimeoutSeconds = 60)]
    [Covers(typeof(PlayerCellChangedEvent))]
    public async Task ChangingCellPublishesPlayerCellChanged(GameTestContext test)
    {
        var startCell = await test.Game(() => CurrentCell(test));
        // Fallback only: the test returns by itself so the next test does not start during a load.
        test.OnCleanup(() => test.Messages.Call<bool>("console.execute", new { Command = ReturnCommand }));

        var left = test.ExpectEvent<PlayerCellChangedEvent>(change => change.NewCellFormId != startCell);
        await test.RunConsoleAsync(ElsewhereCommand);
        var away = await left;
        test.Assert.Equal(startCell, away.PreviousCellFormId);

        var returned = test.ExpectEvent<PlayerCellChangedEvent>(change => change.PreviousCellFormId == away.NewCellFormId);
        await test.RunConsoleAsync(ReturnCommand);
        var back = await returned;
        test.Assert.True(back.NewCellFormId != 0, "The player returned to no cell.");
    }

    private static uint CurrentCell(GameTestContext test)
    {
        var player = test.Assert.NotNull(test.Objects.Query(new GetPlayer()));
        return test.Messages.Query(new GetReferenceSnapshot(player)).CellFormId;
    }
}
