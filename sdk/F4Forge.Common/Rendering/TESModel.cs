namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::TESModel</c>.</summary>
public sealed class TESModel : CommonLibObject
{
    internal TESModel(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TESModel? FromHandle(nint address) => address == 0 ? null : new TESModel(address);

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary><c>RE::TESModel::ClearDataComponent()</c></summary>
    public void ClearDataComponent() =>
        Bindings.TESModel.ClearDataComponent(Handle);

    /// <summary><c>RE::TESModel::CopyComponent(RE::BaseFormComponent*)</c></summary>
    public void CopyComponent(BaseFormComponent? arg0) =>
        Bindings.TESModel.CopyComponent(Handle, arg0?.Handle ?? 0);

    /// <summary><c>RE::TESModel::GetAsModelMaterialSwap()</c></summary>
    public nint GetAsModelMaterialSwap() =>
        Bindings.TESModel.GetAsModelMaterialSwap(Handle);

    /// <summary><c>RE::TESModel::GetModel() const</c></summary>
    public nint GetModel() =>
        Bindings.TESModel.GetModel(Handle);

    /// <summary><c>RE::TESModel::InitializeDataComponent()</c></summary>
    public void InitializeDataComponent() =>
        Bindings.TESModel.InitializeDataComponent(Handle);

    /// <summary><c>RE::TESModel::SetModel(const char *)</c></summary>
    public void SetModel(nint model) =>
        Bindings.TESModel.SetModel(Handle, model);
}
