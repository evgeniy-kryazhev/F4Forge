namespace F4Forge.World;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::TESRegion</c>.</summary>
public sealed class TESRegion : CommonLibObject, IGameForm<TESRegion>
{
    internal TESRegion(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TESRegion? FromHandle(nint address) => address == 0 ? null : new TESRegion(address);

    /// <summary>Views the same native address as its primary TESForm base subobject.</summary>
    public TESForm AsTESForm() => ShareLifetime(new TESForm(Handle));

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary>The native form record type used for typed game and mod lookup.</summary>
    public static int FormTypeId => 0x3D;

    /// <summary><c>RE::TESRegion::Validate()</c></summary>
    public bool Validate() =>
        Bindings.TESRegion.Validate(Handle);
}
