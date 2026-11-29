namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::NiBinaryExtraData</c>.</summary>
public sealed class NiBinaryExtraData : CommonLibObject
{
    internal NiBinaryExtraData(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static NiBinaryExtraData? FromHandle(nint address) => address == 0 ? null : new NiBinaryExtraData(address);

    /// <summary><c>RE::NiBinaryExtraData::GetValue(void **, unsigned int *) const</c></summary>
    public void GetValue(nint @value, nint size) =>
        Bindings.NiBinaryExtraData.GetValue(Handle, @value, size);

    /// <summary><c>RE::NiBinaryExtraData::NiBinaryExtraData()</c></summary>
    public static OwnedValue<NiBinaryExtraData> Create()
    {
        var result = Bindings.NiBinaryExtraData.CreateOverloadb0ad0da84e37912f();
        return OwnedValue<NiBinaryExtraData>.Create(result, static address => new NiBinaryExtraData(address));
    }

    /// <summary><c>RE::NiBinaryExtraData::NiBinaryExtraData(const RE::detail::BSFixedString&lt;char, false&gt; &amp;, void *, unsigned int)</c></summary>
    public static OwnedValue<NiBinaryExtraData> Create(DetailBSFixedStringOfCharAndFalse name, nint @value, uint size)
    {
        ArgumentNullException.ThrowIfNull(name);

        var result = Bindings.NiBinaryExtraData.CreateOverload797be5e7985b7faf(name.Handle, @value, size);
        return OwnedValue<NiBinaryExtraData>.Create(result, static address => new NiBinaryExtraData(address));
    }

    /// <summary><c>RE::NiBinaryExtraData::NiBinaryExtraData(void *, unsigned int)</c></summary>
    public static OwnedValue<NiBinaryExtraData> Create(nint @value, uint size)
    {
        var result = Bindings.NiBinaryExtraData.CreateOverload11fdce146e485bf1(@value, size);
        return OwnedValue<NiBinaryExtraData>.Create(result, static address => new NiBinaryExtraData(address));
    }

    /// <summary><c>RE::NiBinaryExtraData::SetValue(void *, unsigned int)</c></summary>
    public void SetValue(nint @value, uint size) =>
        Bindings.NiBinaryExtraData.SetValue(Handle, @value, size);
}
