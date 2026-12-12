using F4Forge.Net.Actors.Commands;
using F4Forge.Net.Actors.Queries;
using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;
using F4Forge.Net.Player.Queries;
using F4Forge.Testing;

namespace F4Forge.GameTests.Actors;

[GameTestSuite("Actors")]
public sealed class ActorValueTests
{
    [GameTest]
    [Covers(typeof(GetActorValue))]
    public void PlayerHasHealth(GameTestContext test)
    {
        var (player, health) = PlayerHealth(test);
        test.Assert.True(test.Messages.Query(new GetActorValue(player, health)) > 0);
        test.Assert.True(test.Messages.Query(new GetActorValue(player, health, ActorValueKind.Base)) > 0);
    }

    [GameTest]
    [Covers(typeof(SetActorBaseValue)), Covers(typeof(GetActorValue))]
    public void SetActorBaseValueChangesTheBase(GameTestContext test)
    {
        var (player, health) = PlayerHealth(test);
        var original = test.Messages.Query(new GetActorValue(player, health, ActorValueKind.Base));
        test.OnCleanup(() => test.Messages.Execute(new SetActorBaseValue(player, health, original)));

        test.Assert.True(test.Messages.Execute(new SetActorBaseValue(player, health, original + 25)));
        test.Assert.Near(original + 25, test.Messages.Query(new GetActorValue(player, health, ActorValueKind.Base)));
    }

    private static (Actor Player, ActorValue Health) PlayerHealth(GameTestContext test)
    {
        var player = test.Assert.NotNull(test.Objects.Query(new GetPlayer()));
        var health = test.Assert.NotNull(test.Objects.Query(new FormById<ActorValue>(VanillaForms.HealthActorValue)));
        return (player, health);
    }
}
