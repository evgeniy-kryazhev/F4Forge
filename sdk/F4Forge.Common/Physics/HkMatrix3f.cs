namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::hkMatrix3f</c>.</summary>
public sealed class HkMatrix3f : CommonLibObject
{
    internal HkMatrix3f(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static HkMatrix3f? FromHandle(nint address) => address == 0 ? null : new HkMatrix3f(address);

    /// <summary><c>RE::hkMatrix3f::hkMatrix3f()</c></summary>
    public static OwnedValue<HkMatrix3f> Create()
    {
        var result = Bindings.HkMatrix3f.CreateOverload7a3fd62da6d3d23b();
        return OwnedValue<HkMatrix3f>.Create(result, static address => new HkMatrix3f(address));
    }

    /// <summary><c>RE::hkMatrix3f::hkMatrix3f(const RE::hkVector4f&amp;, const RE::hkVector4f&amp;, const RE::hkVector4f&amp;)</c></summary>
    public static OwnedValue<HkMatrix3f> Create(HkVector4f vec0, HkVector4f vec1, HkVector4f vec2)
    {
        ArgumentNullException.ThrowIfNull(vec0);
        ArgumentNullException.ThrowIfNull(vec1);
        ArgumentNullException.ThrowIfNull(vec2);

        var result = Bindings.HkMatrix3f.CreateOverload52f1c508ea27b631(vec0.Handle, vec1.Handle, vec2.Handle);
        return OwnedValue<HkMatrix3f>.Create(result, static address => new HkMatrix3f(address));
    }

    /// <summary><c>RE::hkMatrix3f::hkMatrix3f(float, float, float, float, float, float, float, float, float, float, float, float)</c></summary>
    public static OwnedValue<HkMatrix3f> Create(
        float x0,
        float y0,
        float z0,
        float w0,
        float x1,
        float y1,
        float z1,
        float w1,
        float x2,
        float y2,
        float z2,
        float w2)
    {
        var result = Bindings.HkMatrix3f.CreateOverload3d58d8048d9e07af(x0, y0, z0, w0, x1, y1, z1, w1, x2, y2, z2, w2);
        return OwnedValue<HkMatrix3f>.Create(result, static address => new HkMatrix3f(address));
    }

    /// <summary><c>RE::hkMatrix3f::operator!=(const RE::hkMatrix3f&amp;) const</c></summary>
    public bool OperatorNotEqual(HkMatrix3f rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        return Bindings.HkMatrix3f.OperatorNotEqual(Handle, rhs.Handle);
    }

    /// <summary><c>RE::hkMatrix3f::operator*(const RE::hkMatrix3f&amp;) const</c></summary>
    public OwnedValue<HkMatrix3f> OperatorMultiply(HkMatrix3f rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        var result = Bindings.HkMatrix3f.OperatorMultiplyOverloadb375787175f3fe70(Handle, rhs.Handle);
        return OwnedValue<HkMatrix3f>.Create(result, static address => new HkMatrix3f(address));
    }

    /// <summary><c>RE::hkMatrix3f::operator*(float) const</c></summary>
    public OwnedValue<HkMatrix3f> OperatorMultiply(float scalar)
    {
        var result = Bindings.HkMatrix3f.OperatorMultiplyOverload1bb412a6c196c1c5(Handle, scalar);
        return OwnedValue<HkMatrix3f>.Create(result, static address => new HkMatrix3f(address));
    }

    /// <summary><c>RE::hkMatrix3f::operator==(const RE::hkMatrix3f&amp;) const</c></summary>
    public bool OperatorEqual(HkMatrix3f rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        return Bindings.HkMatrix3f.OperatorEqual(Handle, rhs.Handle);
    }

    /// <summary><c>RE::hkMatrix3f::operator[](unsigned long long)</c></summary>
    public HkVector4f OperatorIndex(ulong pos)
    {
        var result = Bindings.HkMatrix3f.OperatorIndexOverload32abaae3c1d2c843(Handle, pos);
        return ShareLifetime(new HkVector4f(result));
    }

    /// <summary><c>RE::hkMatrix3f::operator[](unsigned long long) const</c></summary>
    public HkVector4f OperatorIndexReadOnly(ulong pos)
    {
        var result = Bindings.HkMatrix3f.OperatorIndexOverload6ac38fd5bcc49eb8(Handle, pos);
        return ShareLifetime(new HkVector4f(result));
    }
}
