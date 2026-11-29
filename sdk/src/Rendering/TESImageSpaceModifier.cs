namespace F4Forge.Rendering;

using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::TESImageSpaceModifier</c>.</summary>
public sealed class TESImageSpaceModifier : CommonLibObject, IGameForm<TESImageSpaceModifier>
{
    internal TESImageSpaceModifier(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TESImageSpaceModifier? FromHandle(nint address) => address == 0 ? null : new TESImageSpaceModifier(address);

    /// <summary>Views the same native address as its primary TESForm base subobject.</summary>
    public TESForm AsTESForm() => ShareLifetime(new TESForm(Handle));

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary>The native form record type used for typed game and mod lookup.</summary>
    public static int FormTypeId => 0x5D;
}
