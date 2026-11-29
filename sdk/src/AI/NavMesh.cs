namespace F4Forge.AI;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::NavMesh</c>.</summary>
public sealed class NavMesh : CommonLibObject, IGameForm<NavMesh>
{
    internal NavMesh(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static NavMesh? FromHandle(nint address) => address == 0 ? null : new NavMesh(address);

    /// <summary>Views the same native address as its primary TESForm base subobject.</summary>
    public TESForm AsTESForm() => ShareLifetime(new TESForm(Handle));

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary>The native form record type used for typed game and mod lookup.</summary>
    public static int FormTypeId => 0x4C;

    /// <summary><c>RE::NavMesh::ProcessBeforeSave()</c></summary>
    public bool ProcessBeforeSave() =>
        Bindings.NavMesh.ProcessBeforeSave(Handle);

    /// <summary><c>RE::NavMesh::Save()</c></summary>
    public void Save() =>
        Bindings.NavMesh.Save(Handle);

    /// <summary><c>RE::NavMesh::SavesBefore(RE::FORM*)</c></summary>
    public bool SavesBefore(nint groupFORM) =>
        Bindings.NavMesh.SavesBeforeOverload2eaea8514b9ebf85(Handle, groupFORM);

    /// <summary><c>RE::NavMesh::SavesBefore(RE::TESForm*)</c></summary>
    public bool SavesBefore(TESForm? form) =>
        Bindings.NavMesh.SavesBeforeOverloadb713f5a523e74ced(Handle, form?.Handle ?? 0);
}
