namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::NiFloatExtraData</c>.</summary>
public sealed class NiFloatExtraData : CommonLibObject
{
    internal NiFloatExtraData(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static NiFloatExtraData? FromHandle(nint address) => address == 0 ? null : new NiFloatExtraData(address);

    /// <summary><c>RE::NiFloatExtraData::GetValue() const</c></summary>
    public float GetValue() =>
        Bindings.NiFloatExtraData.GetValue(Handle);

    /// <summary><c>RE::NiFloatExtraData::NiFloatExtraData()</c></summary>
    public static OwnedValue<NiFloatExtraData> Create()
    {
        var result = Bindings.NiFloatExtraData.CreateOverload647d7b56b50fb0af();
        return OwnedValue<NiFloatExtraData>.Create(result, static address => new NiFloatExtraData(address));
    }

    /// <summary><c>RE::NiFloatExtraData::NiFloatExtraData(const RE::detail::BSFixedString&lt;char, false&gt; &amp;, float)</c></summary>
    public static OwnedValue<NiFloatExtraData> Create(DetailBSFixedStringOfCharAndFalse name, float @value)
    {
        ArgumentNullException.ThrowIfNull(name);

        var result = Bindings.NiFloatExtraData.CreateOverload7bb510deb6a581c7(name.Handle, @value);
        return OwnedValue<NiFloatExtraData>.Create(result, static address => new NiFloatExtraData(address));
    }

    /// <summary><c>RE::NiFloatExtraData::NiFloatExtraData(float)</c></summary>
    public static OwnedValue<NiFloatExtraData> Create(float @value)
    {
        var result = Bindings.NiFloatExtraData.CreateOverloadff1a7f18cde106b5(@value);
        return OwnedValue<NiFloatExtraData>.Create(result, static address => new NiFloatExtraData(address));
    }

    /// <summary><c>RE::NiFloatExtraData::SetValue(float)</c></summary>
    public void SetValue(float @value) =>
        Bindings.NiFloatExtraData.SetValue(Handle, @value);
}
