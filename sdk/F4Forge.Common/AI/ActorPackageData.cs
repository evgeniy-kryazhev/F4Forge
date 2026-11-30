namespace F4Forge.AI;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::ActorPackageData</c>.</summary>
public sealed class ActorPackageData : CommonLibObject
{
    internal ActorPackageData(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ActorPackageData? FromHandle(nint address) => address == 0 ? null : new ActorPackageData(address);

    /// <summary><c>RE::ActorPackageData::ClearProcedureExecState()</c></summary>
    public void ClearProcedureExecState() =>
        Bindings.ActorPackageData.ClearProcedureExecState(Handle);

    /// <summary><c>RE::ActorPackageData::GetPackageType()</c></summary>
    public int GetPackageType() =>
        Bindings.ActorPackageData.GetPackageType(Handle);

    /// <summary><c>RE::ActorPackageData::GetProcedureExecState()</c></summary>
    public nint GetProcedureExecState() =>
        Bindings.ActorPackageData.GetProcedureExecState(Handle);

    /// <summary><c>RE::ActorPackageData::InitLoadGame(RE::ActorPackageLoadFormBuffer*)</c></summary>
    public void InitLoadGame(nint loadGameBuffer) =>
        Bindings.ActorPackageData.InitLoadGame(Handle, loadGameBuffer);

    /// <summary><c>RE::ActorPackageData::LoadGame(RE::ActorPackageLoadFormBuffer*)</c></summary>
    public void LoadGame(nint loadGameBuffer) =>
        Bindings.ActorPackageData.LoadGame(Handle, loadGameBuffer);

    /// <summary><c>RE::ActorPackageData::ResetPackData(RE::TESPackage*)</c></summary>
    public void ResetPackData(TESPackage? pack) =>
        Bindings.ActorPackageData.ResetPackData(Handle, pack?.Handle ?? 0);

    /// <summary><c>RE::ActorPackageData::SaveGame(RE::BGSSaveFormBuffer*)</c></summary>
    public void SaveGame(nint saveGameBuffer) =>
        Bindings.ActorPackageData.SaveGame(Handle, saveGameBuffer);

    /// <summary><c>RE::ActorPackageData::SetProcedureExecState(RE::IProcedureTreeExecState&amp;)</c></summary>
    public void SetProcedureExecState(nint procedureExecState) =>
        Bindings.ActorPackageData.SetProcedureExecState(Handle, procedureExecState);
}
