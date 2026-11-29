namespace F4Forge.Camera;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Geometry;
using F4Forge.World;

/// <summary>Typed view of <c>RE::PlayerCamera</c>.</summary>
public sealed class PlayerCamera : CommonLibObject
{
    internal PlayerCamera(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static PlayerCamera? FromHandle(nint address) => address == 0 ? null : new PlayerCamera(address);

    /// <summary>Views the same native address as its primary TESCamera base subobject.</summary>
    public TESCamera AsTESCamera() => ShareLifetime(new TESCamera(Handle));

    /// <summary><c>RE::PlayerCamera::GetCameraCurrentState() const</c></summary>
    public NativeValue GetCameraCurrentState() =>
        Bindings.PlayerCamera.GetCameraCurrentState(Handle);

    /// <summary><c>RE::PlayerCamera::GetCameraPosition(RE::NiPoint3&amp;, bool) const</c></summary>
    public bool GetCameraPosition(NiPoint3 position, bool addPlayerPos)
    {
        ArgumentNullException.ThrowIfNull(position);

        return Bindings.PlayerCamera.GetCameraPosition(Handle, position.Handle, addPlayerPos);
    }

    /// <summary>Reads camera coordinates into a managed vector and reports the engine's success flag.</summary>
    public unsafe bool TryGetPosition(out System.Numerics.Vector3 position, bool addPlayerPosition = true)
    {
        System.Numerics.Vector3 coordinates = default;
        var found = Bindings.PlayerCamera.GetCameraPosition(Handle, (nint)(&coordinates), addPlayerPosition);
        position = coordinates;
        return found;
    }

    /// <summary><c>RE::PlayerCamera::GetSingleton()</c></summary>
    public static PlayerCamera? GetSingleton()
    {
        var result = Bindings.PlayerCamera.GetSingleton();
        return PlayerCamera.FromHandle(result);
    }

    /// <summary><c>RE::PlayerCamera::GetState(RE::CameraStates::CameraState) const</c></summary>
    public NativeValue GetState(int state) =>
        Bindings.PlayerCamera.GetState(Handle, state);

    /// <summary><c>RE::PlayerCamera::PopState()</c></summary>
    public TESCameraState? PopState()
    {
        var result = Bindings.PlayerCamera.PopState(Handle);
        return ShareLifetime(TESCameraState.FromHandle(result));
    }

    /// <summary><c>RE::PlayerCamera::PushState(RE::CameraStates::CameraState)</c></summary>
    public TESCameraState? PushState(int state)
    {
        var result = Bindings.PlayerCamera.PushState(Handle, state);
        return ShareLifetime(TESCameraState.FromHandle(result));
    }

    /// <summary><c>RE::PlayerCamera::QCameraEquals(RE::CameraStates::CameraState) const</c></summary>
    public bool QCameraEquals(int state) =>
        Bindings.PlayerCamera.QCameraEquals(Handle, state);

    /// <summary><c>RE::PlayerCamera::SetState(RE::TESCameraState*)</c></summary>
    public void SetState(TESCameraState? newstate) =>
        Bindings.PlayerCamera.SetState(Handle, newstate?.Handle ?? 0);

    /// <summary><c>RE::PlayerCamera::StartFurnitureMode(RE::TESObjectREFR*)</c></summary>
    public void StartFurnitureMode(TESObjectREFR? furniture) =>
        Bindings.PlayerCamera.StartFurnitureMode(Handle, furniture?.Handle ?? 0);

    /// <summary><c>RE::PlayerCamera::StartPipboyMode(bool)</c></summary>
    public void StartPipboyMode(bool forcePipboyModeCamera) =>
        Bindings.PlayerCamera.StartPipboyMode(Handle, forcePipboyModeCamera);

    /// <summary><c>RE::PlayerCamera::StopPipboyMode()</c></summary>
    public void StopPipboyMode() =>
        Bindings.PlayerCamera.StopPipboyMode(Handle);

    /// <summary><c>RE::PlayerCamera::ToggleFreeCameraMode(bool)</c></summary>
    public void ToggleFreeCameraMode(bool freezeTime) =>
        Bindings.PlayerCamera.ToggleFreeCameraMode(Handle, freezeTime);
}
