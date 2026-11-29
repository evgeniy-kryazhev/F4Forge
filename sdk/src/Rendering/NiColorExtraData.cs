namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Geometry;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::NiColorExtraData</c>.</summary>
public sealed class NiColorExtraData : CommonLibObject
{
    internal NiColorExtraData(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static NiColorExtraData? FromHandle(nint address) => address == 0 ? null : new NiColorExtraData(address);

    /// <summary><c>RE::NiColorExtraData::GetValue() const</c></summary>
    public NiColorA GetValue()
    {
        var result = Bindings.NiColorExtraData.GetValue(Handle);
        return ShareLifetime(new NiColorA(result));
    }

    /// <summary><c>RE::NiColorExtraData::NiColorExtraData()</c></summary>
    public static OwnedValue<NiColorExtraData> Create()
    {
        var result = Bindings.NiColorExtraData.CreateOverloade6a678571c01a6ef();
        return OwnedValue<NiColorExtraData>.Create(result, static address => new NiColorExtraData(address));
    }

    /// <summary><c>RE::NiColorExtraData::NiColorExtraData(const RE::NiColorA&amp;)</c></summary>
    public static OwnedValue<NiColorExtraData> Create(NiColorA @value)
    {
        ArgumentNullException.ThrowIfNull(@value);

        var result = Bindings.NiColorExtraData.CreateOverload22f949de7b7cb12a(@value.Handle);
        return OwnedValue<NiColorExtraData>.Create(result, static address => new NiColorExtraData(address));
    }

    /// <summary><c>RE::NiColorExtraData::NiColorExtraData(const RE::detail::BSFixedString&lt;char, false&gt; &amp;, const RE::NiColorA&amp;)</c></summary>
    public static OwnedValue<NiColorExtraData> Create(DetailBSFixedStringOfCharAndFalse name, NiColorA @value)
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(@value);

        var result = Bindings.NiColorExtraData.CreateOverloade69016bec2157298(name.Handle, @value.Handle);
        return OwnedValue<NiColorExtraData>.Create(result, static address => new NiColorExtraData(address));
    }

    /// <summary><c>RE::NiColorExtraData::SetValue(const RE::NiColor&amp;)</c></summary>
    public void SetValue(NiColor @value)
    {
        ArgumentNullException.ThrowIfNull(@value);

        Bindings.NiColorExtraData.SetValueOverload418da8a8f36936da(Handle, @value.Handle);
    }

    /// <summary><c>RE::NiColorExtraData::SetValue(const RE::NiColorA&amp;)</c></summary>
    public void SetValue(NiColorA @value)
    {
        ArgumentNullException.ThrowIfNull(@value);

        Bindings.NiColorExtraData.SetValueOverloadf251cb1763e9ed33(Handle, @value.Handle);
    }
}
