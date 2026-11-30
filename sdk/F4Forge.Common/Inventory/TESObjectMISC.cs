namespace F4Forge.Inventory;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::TESObjectMISC</c>.</summary>
public sealed class TESObjectMISC : CommonLibObject, IGameForm<TESObjectMISC>
{
    internal TESObjectMISC(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TESObjectMISC? FromHandle(nint address) => address == 0 ? null : new TESObjectMISC(address);

    /// <summary>Views the same native address as its primary TESBoundObject base subobject.</summary>
    public TESBoundObject AsTESBoundObject() => ShareLifetime(new TESBoundObject(Handle));

    /// <summary>Views the same native address as its primary TESObject base subobject.</summary>
    public TESObject AsTESObject() => ShareLifetime(new TESObject(Handle));

    /// <summary>Views the same native address as its primary TESForm base subobject.</summary>
    public TESForm AsTESForm() => ShareLifetime(new TESForm(Handle));

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary>The native form record type used for typed game and mod lookup.</summary>
    public static int FormTypeId => 0x23;

    /// <summary><c>RE::TESObjectMISC::IsLooseMod() const</c></summary>
    public bool IsLooseMod() =>
        Bindings.TESObjectMISC.IsLooseMod(Handle);

    /// <summary><c>RE::TESObjectMISC::LoadImpl(RE::TESFile*, RE::CHUNK_ID)</c></summary>
    public void LoadImpl(TESFile? arg0, int arg1) =>
        Bindings.TESObjectMISC.LoadImpl(Handle, arg0?.Handle ?? 0, arg1);

    /// <summary><c>RE::TESObjectMISC::SaveImpl()</c></summary>
    public void SaveImpl() =>
        Bindings.TESObjectMISC.SaveImpl(Handle);
}
