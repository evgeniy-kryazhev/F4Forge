namespace F4Forge.Camera;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Geometry;

/// <summary>Typed view of <c>RE::ThirdPersonState</c>.</summary>
public sealed class ThirdPersonState : CommonLibObject
{
    internal ThirdPersonState(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ThirdPersonState? FromHandle(nint address) => address == 0 ? null : new ThirdPersonState(address);

    /// <summary>Views the same native address as its primary TESCameraState base subobject.</summary>
    public TESCameraState AsTESCameraState() => ShareLifetime(new TESCameraState(Handle));

    /// <summary><c>RE::ThirdPersonState::GetFreeRotationMode() const</c></summary>
    public bool GetFreeRotationMode() =>
        Bindings.ThirdPersonState.GetFreeRotationMode(Handle);

    /// <summary><c>RE::ThirdPersonState::HandleLookInput(const RE::NiPoint2&amp;)</c></summary>
    public void HandleLookInput(NiPoint2 input)
    {
        ArgumentNullException.ThrowIfNull(input);

        Bindings.ThirdPersonState.HandleLookInput(Handle, input.Handle);
    }

    /// <summary><c>RE::ThirdPersonState::ProcessWeaponDrawnChange(bool)</c></summary>
    public void ProcessWeaponDrawnChange(bool drawn) =>
        Bindings.ThirdPersonState.ProcessWeaponDrawnChange(Handle, drawn);

    /// <summary><c>RE::ThirdPersonState::SetFreeRotationMode(bool, bool)</c></summary>
    public void SetFreeRotationMode(bool cameraEnable, bool modifyRotation) =>
        Bindings.ThirdPersonState.SetFreeRotationMode(Handle, cameraEnable, modifyRotation);

    /// <summary><c>RE::ThirdPersonState::UpdateRotation()</c></summary>
    public void UpdateRotation() =>
        Bindings.ThirdPersonState.UpdateRotation(Handle);
}
