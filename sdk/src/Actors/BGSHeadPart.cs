namespace F4Forge.Actors;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::BGSHeadPart</c>.</summary>
public sealed class BGSHeadPart : CommonLibObject, IGameForm<BGSHeadPart>
{
    internal BGSHeadPart(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSHeadPart? FromHandle(nint address) => address == 0 ? null : new BGSHeadPart(address);

    /// <summary>Views the same native address as its primary TESForm base subobject.</summary>
    public TESForm AsTESForm() => ShareLifetime(new TESForm(Handle));

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary>The native form record type used for typed game and mod lookup.</summary>
    public static int FormTypeId => 0x0F;

    /// <summary><c>RE::BGSHeadPart::IsExtraPart() const</c></summary>
    public bool IsExtraPart() =>
        Bindings.BGSHeadPart.IsExtraPart(Handle);
}
