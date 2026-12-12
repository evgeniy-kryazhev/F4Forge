using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;
using F4Forge.Net.Player.Queries;
using F4Forge.Testing;

namespace F4Forge.GameTests.Player;

[GameTestSuite("Player")]
public sealed class PlayerTests
{
    [GameTest]
    [Covers(typeof(GetPlayer)), Covers(typeof(GetReferenceSnapshot))]
    public void PlayerIsAnActorInACell(GameTestContext test)
    {
        var player = test.Assert.NotNull(test.Objects.Query(new GetPlayer()));
        test.Assert.Equal(VanillaForms.Player, player.FormId);

        var snapshot = test.Messages.Query(new GetReferenceSnapshot(player));
        test.Assert.True(snapshot.CellFormId != 0, "The player has no parent cell.");
        test.Assert.True(float.IsFinite(snapshot.Position.X) && float.IsFinite(snapshot.Position.Y));
    }
}
