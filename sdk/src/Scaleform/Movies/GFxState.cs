namespace F4Forge.Scaleform.Movies;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>Scaleform::GFx::State</c>.</summary>
public sealed class GFxState : CommonLibObject
{
    internal GFxState(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static GFxState? FromHandle(nint address) => address == 0 ? null : new GFxState(address);

    /// <summary><c>Scaleform::GFx::State::GetStateType() const</c></summary>
    public NativeEnums.Scaleform__GFx__State__StateType GetStateType() =>
        (NativeEnums.Scaleform__GFx__State__StateType)Bindings.Scaleform.GFxState.GetStateType(Handle);

    /// <summary><c>Scaleform::GFx::State::State(Scaleform::GFx::State::StateType)</c></summary>
    public static OwnedValue<GFxState> Create(NativeEnums.Scaleform__GFx__State__StateType type) =>
        OwnedValue<GFxState>.Create(Bindings.Scaleform.GFxState.Create((int)type), static address => new GFxState(address));
}
