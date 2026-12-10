using System.Text.Json;
using F4Forge.Net.Actors.Commands;
using F4Forge.Net.Actors.Queries;
using F4Forge.Net.Messaging;
using F4Forge.Net.Native.Commands;
using F4Forge.Net.Native.Events;
using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;
using F4Forge.Net.Serialization;
using F4Forge.Net.Terminal.Events;

namespace F4Forge.Net.Tests;

public sealed class GeneratedBindingTests
{
    [Fact]
    public void GeneratedContractsUseExistingOperationExecutorAndWireFormat()
    {
        var channel = new FixtureChannel();
        var actor = new Form(channel, new FormSnapshot(42, 7, "ACHR", "", "", true, true, false)).As<Actor>();
        Assert.Equal((short)17, channel.Query(new GetActorLevel(actor)));
        Assert.True(channel.Query(new IsActorInCombat(actor)));
        Assert.False(channel.Query(new IsActorSneaking(actor)));
        Assert.Equal(100L, channel.Query(new GetGoldAmount(actor)));
        Assert.False(channel.Execute(new SetActorSneaking(actor, true)));
        Assert.Equal("actors.set_sneaking", channel.LastRoute);
        var wire = channel.LastArguments;
        Assert.Equal(42U, wire.GetProperty("formId").GetUInt32());
        Assert.Equal(7UL, wire.GetProperty("session").GetUInt64());
        Assert.True(wire.GetProperty("sneaking").GetBoolean());
        Assert.Equal(3, wire.EnumerateObject().Count());
        Assert.Equal("game.terminal.hacked", TerminalHackedEvent.EventName);
        Assert.Equal(typeof(Form).Assembly, typeof(GetActorLevel).Assembly);
    }

    [Fact]
    public void GeneratedRecordCannotBypassScopeValidationWithCopyExpression()
    {
        var first = new FixtureChannel();
        var second = new FixtureChannel();
        var snapshot = new FormSnapshot(42, 7, "ACHR", "", "", true, true, false);
        var actor = new Form(first, snapshot).As<Actor>();
        var foreign = new Form(second, snapshot).As<Actor>();
        var query = new GetActorLevel(actor);
        Assert.Throws<ArgumentException>(() => second.Query(query));
        Assert.Throws<ArgumentException>(() => first.Query(query with { Target = foreign }));
        Assert.Throws<ArgumentException>(() => first.Query(query with { Form = foreign }));
    }

    [Fact]
    public void AutomaticNativeContractsCopyFormArgumentsAndResults()
    {
        var channel = new FixtureChannel();
        var snapshot = new FormSnapshot(42, 7, "ACHR", "", "", true, true, false);
        var actor = new Form(channel, snapshot).As<Actor>();
        var other = new Form(channel, snapshot with { FormId = 43 }).As<Actor>();
        Assert.True(channel.Execute(new ActorGetHostileToActorC8ED107AE70B4083(actor, other)));
        var wire = channel.LastArguments;
        Assert.Equal(42U, wire.GetProperty("formId").GetUInt32());
        Assert.Equal(43U, wire.GetProperty("arg1").GetProperty("formId").GetUInt32());
        Assert.Equal(7UL, wire.GetProperty("arg1").GetProperty("session").GetUInt64());
        Assert.Equal(3, wire.EnumerateObject().Count());

        var foreign = new Form(new FixtureChannel(), snapshot).As<Actor>();
        Assert.Throws<ArgumentException>(() =>
            channel.Execute(new ActorGetHostileToActorC8ED107AE70B4083(actor, foreign)));
        var stale = new Form(channel, snapshot with { Session = 6 }).As<Actor>();
        Assert.Throws<ArgumentException>(() =>
            channel.Execute(new ActorGetHostileToActorC8ED107AE70B4083(actor, stale)));

        Assert.Equal(12U, channel.Execute(new TESObjectREFRGetParentCell610C2B5CB38463A3(actor))!.FormId);
        Assert.True(channel.Execute(new MainQGameDataLoaded44609BF27B93D160()));
        Assert.Equal(JsonValueKind.Null, channel.LastArguments.ValueKind);
        Assert.Equal(TESHitEvent60931DE0C777DA6B.EventName + ".enable",
            TESHitEvent60931DE0C777DA6B.ActivationMethod);
    }

    private sealed class FixtureChannel : IMessageChannel
    {
        public string? LastRoute { get; private set; }
        public JsonElement LastArguments { get; private set; }

        public TResult Call<TResult>(string method, object? arguments)
        {
            LastRoute = method;
            LastArguments = JsonSerializer.Deserialize<JsonElement>(new JsonDataSerializer().Serialize(arguments));
            object result = method switch
            {
                "actors.get_level" => (short)17,
                "actors.is_in_combat" => true,
                "actors.is_sneaking" => false,
                "forms.get_gold_amount" => 100L,
                "actors.set_sneaking" => false,
                "native.actor.get_hostile_to_actor.sc8ed107ae70b4083" => true,
                "native.tes_object_refr.get_parent_cell.s610c2b5cb38463a3" => new FormSnapshot(12, 7, "CELL", "", "", false, false, false),
                "native.main.q_game_data_loaded.s44609bf27b93d160" => true,
                _ => throw new InvalidOperationException(method)
            };
            return (TResult)result;
        }

        public IDisposable Register<TArguments, TResult>(string method, Func<TArguments, TResult> handler) =>
            throw new NotSupportedException();
    }
}
