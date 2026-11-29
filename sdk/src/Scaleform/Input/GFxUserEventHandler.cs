namespace F4Forge.Scaleform.Input;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Scaleform.Movies;

/// <summary>Borrowed view of <c>Scaleform::GFx::UserEventHandler</c>.</summary>
public sealed class GFxUserEventHandler : CommonLibObject
{
    internal GFxUserEventHandler(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static GFxUserEventHandler? FromHandle(nint address) => address == 0 ? null : new GFxUserEventHandler(address);

    /// <summary><c>Scaleform::GFx::UserEventHandler::HandleEvent(Scaleform::GFx::Movie *, const Scaleform::GFx::Event &amp;)</c></summary>
    public void HandleEvent(GFxMovie? pmovie, nint @event) =>
        Bindings.Scaleform.GFxUserEventHandler.HandleEvent(Handle, pmovie?.Handle ?? 0, @event);
}
