namespace F4Forge.World;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::BGSLocation</c>.</summary>
public sealed class BGSLocation : CommonLibObject, IGameForm<BGSLocation>
{
    internal BGSLocation(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSLocation? FromHandle(nint address) => address == 0 ? null : new BGSLocation(address);

    /// <summary>Views the same native address as its primary TESForm base subobject.</summary>
    public TESForm AsTESForm() => ShareLifetime(new TESForm(Handle));

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary>The native form record type used for typed game and mod lookup.</summary>
    public static int FormTypeId => 0x6B;

    /// <summary><c>RE::BGSLocation::IsChild(const RE::BGSLocation*) const</c></summary>
    public bool IsChild(BGSLocation? possibleChild) =>
        Bindings.BGSLocation.IsChild(Handle, possibleChild?.Handle ?? 0);

    /// <summary><c>RE::BGSLocation::IsParent(const RE::BGSLocation*) const</c></summary>
    public bool IsParent(BGSLocation? possibleParent) =>
        Bindings.BGSLocation.IsParent(Handle, possibleParent?.Handle ?? 0);
}
