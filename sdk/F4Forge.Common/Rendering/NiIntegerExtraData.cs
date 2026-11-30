namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::NiIntegerExtraData</c>.</summary>
public sealed class NiIntegerExtraData : CommonLibObject
{
    internal NiIntegerExtraData(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static NiIntegerExtraData? FromHandle(nint address) => address == 0 ? null : new NiIntegerExtraData(address);

    /// <summary><c>RE::NiIntegerExtraData::GetValue() const</c></summary>
    public int GetValue() =>
        Bindings.NiIntegerExtraData.GetValue(Handle);

    /// <summary><c>RE::NiIntegerExtraData::NiIntegerExtraData()</c></summary>
    public static OwnedValue<NiIntegerExtraData> Create()
    {
        var result = Bindings.NiIntegerExtraData.CreateOverloadd769a7441b566d67();
        return OwnedValue<NiIntegerExtraData>.Create(result, static address => new NiIntegerExtraData(address));
    }

    /// <summary><c>RE::NiIntegerExtraData::NiIntegerExtraData(const RE::detail::BSFixedString&lt;char, false&gt; &amp;, int)</c></summary>
    public static OwnedValue<NiIntegerExtraData> Create(DetailBSFixedStringOfCharAndFalse name, int @value)
    {
        ArgumentNullException.ThrowIfNull(name);

        var result = Bindings.NiIntegerExtraData.CreateOverloadf2ce8bc218807ae9(name.Handle, @value);
        return OwnedValue<NiIntegerExtraData>.Create(result, static address => new NiIntegerExtraData(address));
    }

    /// <summary><c>RE::NiIntegerExtraData::NiIntegerExtraData(int)</c></summary>
    public static OwnedValue<NiIntegerExtraData> Create(int @value)
    {
        var result = Bindings.NiIntegerExtraData.CreateOverload7c3d663566380fb5(@value);
        return OwnedValue<NiIntegerExtraData>.Create(result, static address => new NiIntegerExtraData(address));
    }

    /// <summary><c>RE::NiIntegerExtraData::SetValue(int)</c></summary>
    public void SetValue(int @value) =>
        Bindings.NiIntegerExtraData.SetValue(Handle, @value);
}
