namespace F4Forge.Scaleform.Movies;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>Scaleform::GFx::MovieImpl::DragState</c>.</summary>
public sealed class GFxMovieImplDragState : CommonLibObject
{
    internal GFxMovieImplDragState(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static GFxMovieImplDragState? FromHandle(nint address) => address == 0 ? null : new GFxMovieImplDragState(address);

    /// <summary><c>Scaleform::GFx::MovieImpl::DragState::DragState()</c></summary>
    public static OwnedValue<GFxMovieImplDragState> Create() =>
        OwnedValue<GFxMovieImplDragState>.Create(Bindings.Scaleform.GFxMovieImplDragState.CreateOverload2569ded1f139acd1(), static address => new GFxMovieImplDragState(address));
}
