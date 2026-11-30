namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::NiBooleanExtraData</c>.</summary>
public sealed class NiBooleanExtraData : CommonLibObject
{
    internal NiBooleanExtraData(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static NiBooleanExtraData? FromHandle(nint address) => address == 0 ? null : new NiBooleanExtraData(address);

    /// <summary><c>RE::NiBooleanExtraData::GetValue() const</c></summary>
    public bool GetValue() =>
        Bindings.NiBooleanExtraData.GetValue(Handle);

    /// <summary><c>RE::NiBooleanExtraData::NiBooleanExtraData()</c></summary>
    public static OwnedValue<NiBooleanExtraData> Create()
    {
        var result = Bindings.NiBooleanExtraData.CreateOverload9d53cab83112264b();
        return OwnedValue<NiBooleanExtraData>.Create(result, static address => new NiBooleanExtraData(address));
    }

    /// <summary><c>RE::NiBooleanExtraData::NiBooleanExtraData(bool)</c></summary>
    public static OwnedValue<NiBooleanExtraData> Create(bool @value)
    {
        var result = Bindings.NiBooleanExtraData.CreateOverload5f4066f4ed2ff470(@value);
        return OwnedValue<NiBooleanExtraData>.Create(result, static address => new NiBooleanExtraData(address));
    }

    /// <summary><c>RE::NiBooleanExtraData::NiBooleanExtraData(const RE::detail::BSFixedString&lt;char, false&gt; &amp;, bool)</c></summary>
    public static OwnedValue<NiBooleanExtraData> Create(DetailBSFixedStringOfCharAndFalse name, bool @value)
    {
        ArgumentNullException.ThrowIfNull(name);

        var result = Bindings.NiBooleanExtraData.CreateOverload5967b942822ff264(name.Handle, @value);
        return OwnedValue<NiBooleanExtraData>.Create(result, static address => new NiBooleanExtraData(address));
    }

    /// <summary><c>RE::NiBooleanExtraData::SetValue(bool)</c></summary>
    public void SetValue(bool @value) =>
        Bindings.NiBooleanExtraData.SetValue(Handle, @value);
}
