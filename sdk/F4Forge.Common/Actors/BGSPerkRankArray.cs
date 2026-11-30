namespace F4Forge.Actors;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::BGSPerkRankArray</c>.</summary>
public sealed class BGSPerkRankArray : CommonLibObject
{
    internal BGSPerkRankArray(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSPerkRankArray? FromHandle(nint address) => address == 0 ? null : new BGSPerkRankArray(address);

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary><c>RE::BGSPerkRankArray::AllocatePerkRankArray(unsigned int)</c></summary>
    public void AllocatePerkRankArray(uint count) =>
        Bindings.BGSPerkRankArray.AllocatePerkRankArray(Handle, count);

    /// <summary><c>RE::BGSPerkRankArray::ClearDataComponent()</c></summary>
    public void ClearDataComponent() =>
        Bindings.BGSPerkRankArray.ClearDataComponent(Handle);

    /// <summary><c>RE::BGSPerkRankArray::ClearPerks(bool)</c></summary>
    public void ClearPerks(bool removeFormUser) =>
        Bindings.BGSPerkRankArray.ClearPerks(Handle, removeFormUser);

    /// <summary><c>RE::BGSPerkRankArray::CopyComponent(RE::BaseFormComponent*)</c></summary>
    public void CopyComponent(BaseFormComponent? copy) =>
        Bindings.BGSPerkRankArray.CopyComponent(Handle, copy?.Handle ?? 0);

    /// <summary><c>RE::BGSPerkRankArray::InitComponent()</c></summary>
    public void InitComponent() =>
        Bindings.BGSPerkRankArray.InitComponent(Handle);

    /// <summary><c>RE::BGSPerkRankArray::InitializeDataComponent()</c></summary>
    public void InitializeDataComponent() =>
        Bindings.BGSPerkRankArray.InitializeDataComponent(Handle);
}
