namespace F4Forge.Magic;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::EffectItem</c>.</summary>
public sealed class EffectItem : CommonLibObject
{
    internal EffectItem(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static EffectItem? FromHandle(nint address) => address == 0 ? null : new EffectItem(address);

    /// <summary><c>RE::EffectItem::GetDescription(RE::BSStringT&lt;char, 65535, RE::DynamicMemoryManagementPol&gt; *, const char *, const char *, float, float)</c></summary>
    public void GetDescription(nint buffer, nint beginTagFormat, nint endTagFormat, float magnitude, float duration) =>
        Bindings.EffectItem.GetDescription(Handle, buffer, beginTagFormat, endTagFormat, magnitude, duration);
}
