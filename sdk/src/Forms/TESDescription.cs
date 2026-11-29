namespace F4Forge.Forms;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::TESDescription</c>.</summary>
public sealed class TESDescription : CommonLibObject
{
    internal TESDescription(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TESDescription? FromHandle(nint address) => address == 0 ? null : new TESDescription(address);

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary><c>RE::TESDescription::ClearDataComponent()</c></summary>
    public void ClearDataComponent() =>
        Bindings.TESDescription.ClearDataComponent(Handle);

    /// <summary><c>RE::TESDescription::CopyComponent(RE::BaseFormComponent*)</c></summary>
    public void CopyComponent(BaseFormComponent? arg0) =>
        Bindings.TESDescription.CopyComponent(Handle, arg0?.Handle ?? 0);

    /// <summary><c>RE::TESDescription::GetDescription(RE::BSStringT&lt;char, 65535, RE::DynamicMemoryManagementPol&gt; &amp;, const RE::TESForm*)</c></summary>
    public void GetDescription(nint outString, TESForm? form) =>
        Bindings.TESDescription.GetDescription(Handle, outString, form?.Handle ?? 0);

    /// <summary><c>RE::TESDescription::InitializeDataComponent()</c></summary>
    public void InitializeDataComponent() =>
        Bindings.TESDescription.InitializeDataComponent(Handle);
}
