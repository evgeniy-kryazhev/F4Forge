namespace F4Forge.Camera;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Rendering;

/// <summary>Typed view of <c>RE::TESCamera</c>.</summary>
public sealed class TESCamera : CommonLibObject
{
    internal TESCamera(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TESCamera? FromHandle(nint address) => address == 0 ? null : new TESCamera(address);

    /// <summary><c>RE::TESCamera::SetCameraRoot(RE::NiNode*)</c></summary>
    public void SetCameraRoot(NiNode? cameraRoot) =>
        Bindings.TESCamera.SetCameraRoot(Handle, cameraRoot?.Handle ?? 0);

    /// <summary><c>RE::TESCamera::SetEnabled(bool)</c></summary>
    public void SetEnabled(bool enabled) =>
        Bindings.TESCamera.SetEnabled(Handle, enabled);

    /// <summary><c>RE::TESCamera::Update()</c></summary>
    public void Update() =>
        Bindings.TESCamera.Update(Handle);
}
