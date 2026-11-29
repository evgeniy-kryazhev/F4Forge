namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::NiStringExtraData</c>.</summary>
public sealed class NiStringExtraData : CommonLibObject
{
    internal NiStringExtraData(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static NiStringExtraData? FromHandle(nint address) => address == 0 ? null : new NiStringExtraData(address);

    /// <summary><c>RE::NiStringExtraData::GetValue() const</c></summary>
    public DetailBSFixedStringOfCharAndFalse GetValue()
    {
        var result = Bindings.NiStringExtraData.GetValue(Handle);
        return ShareLifetime(new DetailBSFixedStringOfCharAndFalse(result));
    }

    /// <summary><c>RE::NiStringExtraData::NiStringExtraData()</c></summary>
    public static OwnedValue<NiStringExtraData> Create()
    {
        var result = Bindings.NiStringExtraData.CreateOverload8085fe6a1bccc7c3();
        return OwnedValue<NiStringExtraData>.Create(result, static address => new NiStringExtraData(address));
    }

    /// <summary><c>RE::NiStringExtraData::NiStringExtraData(const RE::detail::BSFixedString&lt;char, false&gt; &amp;)</c></summary>
    public static OwnedValue<NiStringExtraData> Create(DetailBSFixedStringOfCharAndFalse @value)
    {
        ArgumentNullException.ThrowIfNull(@value);

        var result = Bindings.NiStringExtraData.CreateOverloade4f8c768076ff7ed(@value.Handle);
        return OwnedValue<NiStringExtraData>.Create(result, static address => new NiStringExtraData(address));
    }

    /// <summary><c>RE::NiStringExtraData::NiStringExtraData(const RE::detail::BSFixedString&lt;char, false&gt; &amp;, const RE::detail::BSFixedString&lt;char, false&gt; &amp;)</c></summary>
    public static OwnedValue<NiStringExtraData> Create(
        DetailBSFixedStringOfCharAndFalse name,
        DetailBSFixedStringOfCharAndFalse @value)
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(@value);

        var result = Bindings.NiStringExtraData.CreateOverloadf845c875bbfd630b(name.Handle, @value.Handle);
        return OwnedValue<NiStringExtraData>.Create(result, static address => new NiStringExtraData(address));
    }

    /// <summary><c>RE::NiStringExtraData::SetValue(const RE::detail::BSFixedString&lt;char, false&gt; &amp;)</c></summary>
    public void SetValue(DetailBSFixedStringOfCharAndFalse @value)
    {
        ArgumentNullException.ThrowIfNull(@value);

        Bindings.NiStringExtraData.SetValue(Handle, @value.Handle);
    }
}
