namespace F4Forge.Magic;

using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::EnchantmentItem</c>.</summary>
public sealed class EnchantmentItem : CommonLibObject, IGameForm<EnchantmentItem>
{
    internal EnchantmentItem(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static EnchantmentItem? FromHandle(nint address) => address == 0 ? null : new EnchantmentItem(address);

    /// <summary>Views the same native address as its primary MagicItem base subobject.</summary>
    public MagicItem AsMagicItem() => ShareLifetime(new MagicItem(Handle));

    /// <summary>Views the same native address as its primary TESBoundObject base subobject.</summary>
    public TESBoundObject AsTESBoundObject() => ShareLifetime(new TESBoundObject(Handle));

    /// <summary>Views the same native address as its primary TESObject base subobject.</summary>
    public TESObject AsTESObject() => ShareLifetime(new TESObject(Handle));

    /// <summary>Views the same native address as its primary TESForm base subobject.</summary>
    public TESForm AsTESForm() => ShareLifetime(new TESForm(Handle));

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary>The native form record type used for typed game and mod lookup.</summary>
    public static int FormTypeId => 0x18;
}
