namespace F4Forge.Inventory;

using F4Forge.Actors;
using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::TESObjectARMO</c>.</summary>
public sealed class TESObjectARMO : CommonLibObject, IGameForm<TESObjectARMO>
{
    internal TESObjectARMO(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TESObjectARMO? FromHandle(nint address) => address == 0 ? null : new TESObjectARMO(address);

    /// <summary>Views the same native address as its primary TESBoundObject base subobject.</summary>
    public TESBoundObject AsTESBoundObject() => ShareLifetime(new TESBoundObject(Handle));

    /// <summary>Views the same native address as its primary TESObject base subobject.</summary>
    public TESObject AsTESObject() => ShareLifetime(new TESObject(Handle));

    /// <summary>Views the same native address as its primary TESForm base subobject.</summary>
    public TESForm AsTESForm() => ShareLifetime(new TESForm(Handle));

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary>The native form record type used for typed game and mod lookup.</summary>
    public static int FormTypeId => 0x1D;

    /// <summary><c>RE::TESObjectARMO::Protects(const RE::ActorValueInfo*, bool)</c></summary>
    public bool Protects(ActorValueInfo? condition, bool only) =>
        Bindings.TESObjectARMO.Protects(Handle, condition?.Handle ?? 0, only);
}
