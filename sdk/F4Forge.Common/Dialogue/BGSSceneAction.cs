namespace F4Forge.Dialogue;

using F4Forge.AI;
using F4Forge.Actors;
using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BGSSceneAction</c>.</summary>
public sealed class BGSSceneAction : CommonLibObject
{
    internal BGSSceneAction(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSSceneAction? FromHandle(nint address) => address == 0 ? null : new BGSSceneAction(address);

    /// <summary><c>RE::BGSSceneAction::CleanUpActionActor(RE::BGSScene*)</c></summary>
    public void CleanUpActionActor(BGSScene? scene) =>
        Bindings.BGSSceneAction.CleanUpActionActor(Handle, scene?.Handle ?? 0);

    /// <summary><c>RE::BGSSceneAction::ClearData()</c></summary>
    public void ClearData() =>
        Bindings.BGSSceneAction.ClearData(Handle);

    /// <summary><c>RE::BGSSceneAction::Copy()</c></summary>
    public void Copy() =>
        Bindings.BGSSceneAction.Copy(Handle);

    /// <summary><c>RE::BGSSceneAction::EndAction(RE::BGSScene*)</c></summary>
    public void EndAction(BGSScene? scene) =>
        Bindings.BGSSceneAction.EndAction(Handle, scene?.Handle ?? 0);

    /// <summary><c>RE::BGSSceneAction::GetActionPercentDone(const RE::BGSScene*)</c></summary>
    public float GetActionPercentDone(BGSScene? scene) =>
        Bindings.BGSSceneAction.GetActionPercentDone(Handle, scene?.Handle ?? 0);

    /// <summary><c>RE::BGSSceneAction::GetActionType() const</c></summary>
    public uint GetActionType() =>
        Bindings.BGSSceneAction.GetActionType(Handle);

    /// <summary><c>RE::BGSSceneAction::InitItem()</c></summary>
    public void InitItem() =>
        Bindings.BGSSceneAction.InitItem(Handle);

    /// <summary><c>RE::BGSSceneAction::InitLoadGame()</c></summary>
    public void InitLoadGame() =>
        Bindings.BGSSceneAction.InitLoadGame(Handle);

    /// <summary><c>RE::BGSSceneAction::IsPackageActive(RE::BGSScene*, RE::TESPackage*, RE::Actor*)</c></summary>
    public bool IsPackageActive(BGSScene? scene, TESPackage? package, Actor? actor) =>
        Bindings.BGSSceneAction.IsPackageActive(Handle, scene?.Handle ?? 0, package?.Handle ?? 0, actor?.Handle ?? 0);

    /// <summary><c>RE::BGSSceneAction::Load()</c></summary>
    public void Load() =>
        Bindings.BGSSceneAction.Load(Handle);

    /// <summary><c>RE::BGSSceneAction::LoadGame()</c></summary>
    public void LoadGame() =>
        Bindings.BGSSceneAction.LoadGame(Handle);

    /// <summary><c>RE::BGSSceneAction::OnDelete()</c></summary>
    public void OnDelete() =>
        Bindings.BGSSceneAction.OnDelete(Handle);

    /// <summary><c>RE::BGSSceneAction::QActionCanEnd()</c></summary>
    public bool QActionCanEnd() =>
        Bindings.BGSSceneAction.QActionCanEnd(Handle);

    /// <summary><c>RE::BGSSceneAction::QFaceHeadTrackTarget(const RE::BGSScene*)</c></summary>
    public bool QFaceHeadTrackTarget(BGSScene? scene) =>
        Bindings.BGSSceneAction.QFaceHeadTrackTarget(Handle, scene?.Handle ?? 0);

    /// <summary><c>RE::BGSSceneAction::QIsLooping()</c></summary>
    public bool QIsLooping() =>
        Bindings.BGSSceneAction.QIsLooping(Handle);

    /// <summary><c>RE::BGSSceneAction::ResetActionData()</c></summary>
    public void ResetActionData() =>
        Bindings.BGSSceneAction.ResetActionData(Handle);

    /// <summary><c>RE::BGSSceneAction::Revert()</c></summary>
    public void Revert() =>
        Bindings.BGSSceneAction.Revert(Handle);

    /// <summary><c>RE::BGSSceneAction::SaveGame()</c></summary>
    public void SaveGame() =>
        Bindings.BGSSceneAction.SaveGame(Handle);

    /// <summary><c>RE::BGSSceneAction::SetInput()</c></summary>
    public void SetInput() =>
        Bindings.BGSSceneAction.SetInput(Handle);

    /// <summary><c>RE::BGSSceneAction::StartAction(RE::BGSScene*)</c></summary>
    public void StartAction(BGSScene? scene) =>
        Bindings.BGSSceneAction.StartAction(Handle, scene?.Handle ?? 0);

    /// <summary><c>RE::BGSSceneAction::UpdateAction(RE::BGSScene*)</c></summary>
    public void UpdateAction(BGSScene? scene) =>
        Bindings.BGSSceneAction.UpdateAction(Handle, scene?.Handle ?? 0);
}
