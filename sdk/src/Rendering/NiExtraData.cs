namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::NiExtraData</c>.</summary>
public sealed class NiExtraData : CommonLibObject
{
    internal NiExtraData(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static NiExtraData? FromHandle(nint address) => address == 0 ? null : new NiExtraData(address);

    /// <summary>Views the same native address as its primary NiObject base subobject.</summary>
    public NiObject AsNiObject() => ShareLifetime(new NiObject(Handle));

    /// <summary>Views the same native address as its primary NiRefObject base subobject.</summary>
    public NiRefObject AsNiRefObject() => ShareLifetime(new NiRefObject(Handle));

    /// <summary><c>RE::NiExtraData::GetName() const</c></summary>
    public DetailBSFixedStringOfCharAndFalse GetName()
    {
        var result = Bindings.NiExtraData.GetName(Handle);
        return ShareLifetime(new DetailBSFixedStringOfCharAndFalse(result));
    }

    /// <summary><c>RE::NiExtraData::IsCloneable() const</c></summary>
    public bool IsCloneable() =>
        Bindings.NiExtraData.IsCloneable(Handle);

    /// <summary><c>RE::NiExtraData::IsStreamable() const</c></summary>
    public bool IsStreamable() =>
        Bindings.NiExtraData.IsStreamable(Handle);

    /// <summary><c>RE::NiExtraData::KeepForExport() const</c></summary>
    public bool KeepForExport() =>
        Bindings.NiExtraData.KeepForExport(Handle);

    /// <summary><c>RE::NiExtraData::KeepForExporterOnly() const</c></summary>
    public bool KeepForExporterOnly() =>
        Bindings.NiExtraData.KeepForExporterOnly(Handle);

    /// <summary><c>RE::NiExtraData::SetName(const RE::detail::BSFixedString&lt;char, false&gt; &amp;)</c></summary>
    public void SetName(DetailBSFixedStringOfCharAndFalse name)
    {
        ArgumentNullException.ThrowIfNull(name);

        Bindings.NiExtraData.SetName(Handle, name.Handle);
    }
}
