using System.Text.Json;
using F4Forge.Net.Actors.Commands;
using F4Forge.Net.Actors.Queries;
using F4Forge.Net.Messaging;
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
                _ => throw new InvalidOperationException(method)
            };
            return (TResult)result;
        }

        public IDisposable Register<TArguments, TResult>(string method, Func<TArguments, TResult> handler) =>
            throw new NotSupportedException();
    }
}
