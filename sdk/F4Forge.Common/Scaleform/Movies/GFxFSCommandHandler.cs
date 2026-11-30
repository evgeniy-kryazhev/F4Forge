namespace F4Forge.Scaleform.Movies;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>Scaleform::GFx::FSCommandHandler</c>.</summary>
public sealed class GFxFSCommandHandler : CommonLibObject
{
    internal GFxFSCommandHandler(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static GFxFSCommandHandler? FromHandle(nint address) => address == 0 ? null : new GFxFSCommandHandler(address);

    /// <summary><c>Scaleform::GFx::FSCommandHandler::HandleEvent(Scaleform::GFx::Movie *, const Scaleform::GFx::Event &amp;)</c></summary>
    public void HandleEvent(GFxMovie? pmovie, nint @event) =>
        Bindings.Scaleform.GFxFSCommandHandler.HandleEvent(Handle, pmovie?.Handle ?? 0, @event);
}
