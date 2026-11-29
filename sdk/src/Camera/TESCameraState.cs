namespace F4Forge.Camera;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Geometry;

/// <summary>Typed view of <c>RE::TESCameraState</c>.</summary>
public sealed class TESCameraState : CommonLibObject
{
    internal TESCameraState(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TESCameraState? FromHandle(nint address) => address == 0 ? null : new TESCameraState(address);

    /// <summary><c>RE::TESCameraState::Begin()</c></summary>
    public void Begin() =>
        Bindings.TESCameraState.Begin(Handle);

    /// <summary><c>RE::TESCameraState::End()</c></summary>
    public void End() =>
        Bindings.TESCameraState.End(Handle);

    /// <summary><c>RE::TESCameraState::GetRotation(RE::NiQuaternion&amp;) const</c></summary>
    public void GetRotation(nint rotation) =>
        Bindings.TESCameraState.GetRotation(Handle, rotation);

    /// <summary><c>RE::TESCameraState::GetTranslation(RE::NiPoint3&amp;) const</c></summary>
    public void GetTranslation(NiPoint3 translation)
    {
        ArgumentNullException.ThrowIfNull(translation);

        Bindings.TESCameraState.GetTranslation(Handle, translation.Handle);
    }

    /// <summary><c>RE::TESCameraState::LoadGame(RE::BGSLoadFormBuffer*)</c></summary>
    public void LoadGame(nint loadGameBuffer) =>
        Bindings.TESCameraState.LoadGame(Handle, loadGameBuffer);

    /// <summary><c>RE::TESCameraState::Revert(RE::BGSLoadFormBuffer*)</c></summary>
    public void Revert(nint loadGameBuffer) =>
        Bindings.TESCameraState.Revert(Handle, loadGameBuffer);

    /// <summary><c>RE::TESCameraState::SaveGame(RE::BGSSaveFormBuffer*)</c></summary>
    public void SaveGame(nint saveGameBuffer) =>
        Bindings.TESCameraState.SaveGame(Handle, saveGameBuffer);

    /// <summary><c>RE::TESCameraState::Update(RE::BSTSmartPointer&lt;RE::TESCameraState, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public void Update(nint nextState) =>
        Bindings.TESCameraState.Update(Handle, nextState);
}
