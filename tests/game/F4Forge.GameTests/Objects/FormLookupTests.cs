using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;
using F4Forge.Net.Player.Queries;
using F4Forge.Testing;

namespace F4Forge.GameTests.Objects;

[GameTestSuite("Objects")]
public sealed class FormLookupTests
{
    [GameTest]
    [Covers(typeof(FormById<>))]
    public void FormByIdFindsAVanillaForm(GameTestContext test)
    {
        var stimpak = test.Assert.NotNull(test.Objects.Query(new FormById<Form>(VanillaForms.Stimpak)));
        test.Assert.Equal("ALCH", stimpak.Snapshot.Type);
    }

    [GameTest]
    [Covers(typeof(FormById<>))]
    public void FormByIdReturnsNullForAMissingForm(GameTestContext test)
    {
        test.Assert.Null(test.Objects.Query(new FormById<Form>(VanillaForms.Missing)));
    }

    [GameTest]
    [Covers(typeof(FormById<>))]
    public void FormByIdRejectsTheWrongType(GameTestContext test)
    {
        test.Assert.Throws<InvalidCastException>(() => test.Objects.Query(new FormById<Actor>(VanillaForms.Stimpak)));
    }

    [GameTest]
    [Covers(typeof(FormByPlugin<>))]
    public void FormByPluginResolvesALocalId(GameTestContext test)
    {
        var stimpak = test.Assert.NotNull(test.Objects.Query(new FormByPlugin<Form>("Fallout4.esm", VanillaForms.Stimpak)));
        test.Assert.Equal(VanillaForms.Stimpak, stimpak.FormId);
    }

    [GameTest]
    [Covers(typeof(FormByEditorId<>))]
    public void FormByEditorIdFindsAnActorValue(GameTestContext test)
    {
        var health = test.Assert.NotNull(test.Objects.Query(new FormByEditorId<ActorValue>("Health")));
        test.Assert.Equal(VanillaForms.HealthActorValue, health.FormId);
    }

    [GameTest]
    [Covers(typeof(DescribeForm))]
    public void DescribeFormMatchesTheLookup(GameTestContext test)
    {
        var player = test.Assert.NotNull(test.Objects.Query(new GetPlayer()));
        var description = test.Assert.NotNull(test.Messages.Query(new DescribeForm(player)));
        test.Assert.Equal(player.Snapshot.FormId, description.FormId);
        test.Assert.Equal(player.Snapshot.Type, description.Type);
        test.Assert.True(description.IsActor);
    }
}
