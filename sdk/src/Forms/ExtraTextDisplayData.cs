namespace F4Forge.Forms;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::ExtraTextDisplayData</c>.</summary>
public sealed class ExtraTextDisplayData : CommonLibObject
{
    internal ExtraTextDisplayData(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ExtraTextDisplayData? FromHandle(nint address) => address == 0 ? null : new ExtraTextDisplayData(address);

    /// <summary>Views the same native address as its primary BSExtraData base subobject.</summary>
    public BSExtraData AsBSExtraData() => ShareLifetime(new BSExtraData(Handle));

    /// <summary><c>RE::ExtraTextDisplayData::GetDisplayName(RE::TESBoundObject*)</c></summary>
    public DetailBSFixedStringOfCharAndTrue GetDisplayName(TESBoundObject? baseObject)
    {
        var result = Bindings.ExtraTextDisplayData.GetDisplayName(Handle, baseObject?.Handle ?? 0);
        return ShareLifetime(new DetailBSFixedStringOfCharAndTrue(result));
    }
}
