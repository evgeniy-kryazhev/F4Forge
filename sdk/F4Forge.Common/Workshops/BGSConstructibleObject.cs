namespace F4Forge.Workshops;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::BGSConstructibleObject</c>.</summary>
public sealed class BGSConstructibleObject : CommonLibObject, IGameForm<BGSConstructibleObject>
{
    internal BGSConstructibleObject(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSConstructibleObject? FromHandle(nint address) => address == 0 ? null : new BGSConstructibleObject(address);

    /// <summary>Views the same native address as its primary TESForm base subobject.</summary>
    public TESForm AsTESForm() => ShareLifetime(new TESForm(Handle));

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary>The native form record type used for typed game and mod lookup.</summary>
    public static int FormTypeId => 0x8F;

    /// <summary><c>RE::BGSConstructibleObject::GetCreatedItem() const</c></summary>
    public TESForm? GetCreatedItem()
    {
        var result = Bindings.BGSConstructibleObject.GetCreatedItem(Handle);
        return ShareLifetime(TESForm.FromHandle(result));
    }

    /// <summary><c>RE::BGSConstructibleObject::GetWorkshopPriority() const</c></summary>
    public ushort GetWorkshopPriority() =>
        Bindings.BGSConstructibleObject.GetWorkshopPriority(Handle);

    /// <summary><c>RE::BGSConstructibleObject::PlayerPassesConditions()</c></summary>
    public bool PlayerPassesConditions() =>
        Bindings.BGSConstructibleObject.PlayerPassesConditions(Handle);
}
