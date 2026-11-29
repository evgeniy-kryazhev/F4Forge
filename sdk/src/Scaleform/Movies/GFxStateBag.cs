namespace F4Forge.Scaleform.Movies;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>Scaleform::GFx::StateBag</c>.</summary>
public sealed class GFxStateBag : CommonLibObject
{
    internal GFxStateBag(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static GFxStateBag? FromHandle(nint address) => address == 0 ? null : new GFxStateBag(address);

    /// <summary><c>Scaleform::GFx::StateBag::GetStateAddRef(Scaleform::GFx::State::StateType) const</c></summary>
    public GFxState? GetStateAddRef(NativeEnums.Scaleform__GFx__State__StateType stateType) =>
        ShareLifetime(GFxState.FromHandle(Bindings.Scaleform.GFxStateBag.GetStateAddRef(Handle, (int)stateType)));

    /// <summary><c>Scaleform::GFx::StateBag::GetStatesAddRef(Scaleform::GFx::State **, const Scaleform::GFx::State::StateType *, unsigned int) const</c></summary>
    public void GetStatesAddRef(nint states, nint stateTypes, uint count) =>
        Bindings.Scaleform.GFxStateBag.GetStatesAddRef(Handle, states, stateTypes, count);

    /// <summary><c>Scaleform::GFx::StateBag::SetState(Scaleform::GFx::State::StateType, Scaleform::GFx::State *)</c></summary>
    public void SetState(NativeEnums.Scaleform__GFx__State__StateType stateType, GFxState? state) =>
        Bindings.Scaleform.GFxStateBag.SetState(Handle, (int)stateType, state?.Handle ?? 0);
}
