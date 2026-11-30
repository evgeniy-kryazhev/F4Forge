using F4Forge.Actors;
using F4Forge.Bridge;
using F4Forge.Forms;
using F4Forge.World;

namespace F4Forge.Tests;

public sealed class WorldObjectTests
{
    [Fact]
    public void ActorWorldViewBorrowsTheSameReference()
    {
        Assert.Null(WorldObject.FromHandle(0));
        var actor = Assert.IsType<Actor>(Actor.FromHandle(0x1234));
        Assert.Equal(actor.Handle, actor.AsWorldObject().Handle);
    }

    [Fact]
    public void MissingDistanceTargetIsRejectedBeforeCallingTheGame()
    {
        var reference = Assert.IsType<WorldObject>(WorldObject.FromHandle(0x1234));
        Assert.Throws<ArgumentNullException>(() => reference.DistanceTo(null!));
        Assert.Throws<ArgumentNullException>(() => reference.DistanceSquaredTo(null!));
    }

    [Fact]
    public void TypedFormLookupUsesTheViewsConversionRule()
    {
        var form = Assert.IsType<GameForm>(GameForm.FromHandle(0x1234));
        var view = Assert.IsType<CustomView>(form.As<CustomView>());
        Assert.Same(form, view.Form);
    }

    private sealed record CustomView(GameForm Form) : IGameForm<CustomView>
    {
        public static int FormTypeId => throw new NotSupportedException();
        public static CustomView? FromHandle(nint handle) => throw new NotSupportedException();
        public static CustomView FromForm(GameForm form) => new(form);
    }

    [Fact]
    public void DisposedCoordinatesAreRejectedBeforeCallingTheGame()
    {
        var value = new NativeValue();
        value.Dispose();
        Assert.Throws<ObjectDisposedException>(() => WorldObject.CopyVector(value));
        Assert.Throws<ObjectDisposedException>(() => value.Address);
    }
}
