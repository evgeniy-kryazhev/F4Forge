namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::hkBool</c>.</summary>
public sealed class HkBool : CommonLibObject
{
    internal HkBool(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static HkBool? FromHandle(nint address) => address == 0 ? null : new HkBool(address);

    /// <summary><c>RE::hkBool::hkBool()</c></summary>
    public static OwnedValue<HkBool> Create()
    {
        var result = Bindings.HkBool.CreateOverload42ebdf6a13e9f1d7();
        return OwnedValue<HkBool>.Create(result, static address => new HkBool(address));
    }

    /// <summary><c>RE::hkBool::hkBool(bool)</c></summary>
    public static OwnedValue<HkBool> Create(bool @bool)
    {
        var result = Bindings.HkBool.CreateOverload2944abb9f6d71eaf(@bool);
        return OwnedValue<HkBool>.Create(result, static address => new HkBool(address));
    }

    /// <summary><c>RE::hkBool::operator bool()</c></summary>
    public bool Convert() =>
        Bindings.HkBool.Convert(Handle);

    /// <summary><c>RE::hkBool::operator!=(const RE::hkBool&amp;) const</c></summary>
    public bool OperatorNotEqual(HkBool arg0)
    {
        ArgumentNullException.ThrowIfNull(arg0);

        return Bindings.HkBool.OperatorNotEqual(Handle, arg0.Handle);
    }

    /// <summary><c>RE::hkBool::operator=(bool)</c></summary>
    public HkBool OperatorAssign(bool @bool)
    {
        var result = Bindings.HkBool.OperatorAssign(Handle, @bool);
        return ShareLifetime(new HkBool(result));
    }

    /// <summary><c>RE::hkBool::operator==(const RE::hkBool&amp;) const</c></summary>
    public bool OperatorEqual(HkBool arg0)
    {
        ArgumentNullException.ThrowIfNull(arg0);

        return Bindings.HkBool.OperatorEqual(Handle, arg0.Handle);
    }
}
