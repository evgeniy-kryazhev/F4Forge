namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::hkVector4f</c>.</summary>
public sealed class HkVector4f : CommonLibObject
{
    internal HkVector4f(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static HkVector4f? FromHandle(nint address) => address == 0 ? null : new HkVector4f(address);

    /// <summary><c>RE::hkVector4f::Dot(const RE::hkVector4f&amp;) const</c></summary>
    public float Dot(HkVector4f v)
    {
        ArgumentNullException.ThrowIfNull(v);

        return Bindings.HkVector4f.Dot(Handle, v.Handle);
    }

    /// <summary><c>RE::hkVector4f::GetNormalized() const</c></summary>
    public OwnedValue<HkVector4f> GetNormalized()
    {
        var result = Bindings.HkVector4f.GetNormalized(Handle);
        return OwnedValue<HkVector4f>.Create(result, static address => new HkVector4f(address));
    }

    /// <summary><c>RE::hkVector4f::Length() const</c></summary>
    public float Length() =>
        Bindings.HkVector4f.Length(Handle);

    /// <summary><c>RE::hkVector4f::Normalize()</c></summary>
    public HkVector4f Normalize()
    {
        var result = Bindings.HkVector4f.Normalize(Handle);
        return ShareLifetime(new HkVector4f(result));
    }

    /// <summary><c>RE::hkVector4f::hkVector4f()</c></summary>
    public static OwnedValue<HkVector4f> Create()
    {
        var result = Bindings.HkVector4f.CreateOverloadec07af1fc2599dbb();
        return OwnedValue<HkVector4f>.Create(result, static address => new HkVector4f(address));
    }

    /// <summary><c>RE::hkVector4f::hkVector4f(float, float, float, float)</c></summary>
    public static OwnedValue<HkVector4f> Create(float x, float y, float z, float w)
    {
        var result = Bindings.HkVector4f.CreateOverloadf700490cffaf69af(x, y, z, w);
        return OwnedValue<HkVector4f>.Create(result, static address => new HkVector4f(address));
    }

    /// <summary><c>RE::hkVector4f::operator!=(const RE::hkVector4f&amp;) const</c></summary>
    public bool OperatorNotEqual(HkVector4f rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        return Bindings.HkVector4f.OperatorNotEqual(Handle, rhs.Handle);
    }

    /// <summary><c>RE::hkVector4f::operator*(const RE::hkVector4f&amp;) const</c></summary>
    public OwnedValue<HkVector4f> OperatorMultiply(HkVector4f rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        var result = Bindings.HkVector4f.OperatorMultiplyOverloada54b7a6fa9a1a9c8(Handle, rhs.Handle);
        return OwnedValue<HkVector4f>.Create(result, static address => new HkVector4f(address));
    }

    /// <summary><c>RE::hkVector4f::operator*(float) const</c></summary>
    public OwnedValue<HkVector4f> OperatorMultiply(float scalar)
    {
        var result = Bindings.HkVector4f.OperatorMultiplyOverload6ea7dcf551b4bb88(Handle, scalar);
        return OwnedValue<HkVector4f>.Create(result, static address => new HkVector4f(address));
    }

    /// <summary><c>RE::hkVector4f::operator*=(const RE::hkVector4f&amp;)</c></summary>
    public HkVector4f OperatorMultiplyAssign(HkVector4f rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        var result = Bindings.HkVector4f.OperatorMultiplyAssignOverload30d148883ec7a8ba(Handle, rhs.Handle);
        return ShareLifetime(new HkVector4f(result));
    }

    /// <summary><c>RE::hkVector4f::operator*=(float)</c></summary>
    public HkVector4f OperatorMultiplyAssign(float scalar)
    {
        var result = Bindings.HkVector4f.OperatorMultiplyAssignOverload6acdcd9bbd2c9332(Handle, scalar);
        return ShareLifetime(new HkVector4f(result));
    }

    /// <summary><c>RE::hkVector4f::operator+(const RE::hkVector4f&amp;) const</c></summary>
    public OwnedValue<HkVector4f> OperatorAdd(HkVector4f rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        var result = Bindings.HkVector4f.OperatorAdd(Handle, rhs.Handle);
        return OwnedValue<HkVector4f>.Create(result, static address => new HkVector4f(address));
    }

    /// <summary><c>RE::hkVector4f::operator+=(const RE::hkVector4f&amp;)</c></summary>
    public HkVector4f OperatorAddAssign(HkVector4f rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        var result = Bindings.HkVector4f.OperatorAddAssignOverload1c257fafa17749bd(Handle, rhs.Handle);
        return ShareLifetime(new HkVector4f(result));
    }

    /// <summary><c>RE::hkVector4f::operator+=(float)</c></summary>
    public HkVector4f OperatorAddAssign(float scalar)
    {
        var result = Bindings.HkVector4f.OperatorAddAssignOverloadeb69f6342c282ad5(Handle, scalar);
        return ShareLifetime(new HkVector4f(result));
    }

    /// <summary><c>RE::hkVector4f::operator-() const</c></summary>
    public OwnedValue<HkVector4f> OperatorSubtract()
    {
        var result = Bindings.HkVector4f.OperatorSubtractOverloadc0701f8bea26400f(Handle);
        return OwnedValue<HkVector4f>.Create(result, static address => new HkVector4f(address));
    }

    /// <summary><c>RE::hkVector4f::operator-(const RE::hkVector4f&amp;) const</c></summary>
    public OwnedValue<HkVector4f> OperatorSubtract(HkVector4f rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        var result = Bindings.HkVector4f.OperatorSubtractOverloade10ae132fa9c481f(Handle, rhs.Handle);
        return OwnedValue<HkVector4f>.Create(result, static address => new HkVector4f(address));
    }

    /// <summary><c>RE::hkVector4f::operator-=(const RE::hkVector4f&amp;)</c></summary>
    public HkVector4f OperatorSubtractAssign(HkVector4f rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        var result = Bindings.HkVector4f.OperatorSubtractAssignOverloadbcce2c149a082f53(Handle, rhs.Handle);
        return ShareLifetime(new HkVector4f(result));
    }

    /// <summary><c>RE::hkVector4f::operator-=(float)</c></summary>
    public HkVector4f OperatorSubtractAssign(float scalar)
    {
        var result = Bindings.HkVector4f.OperatorSubtractAssignOverload1a39ce53b8953693(Handle, scalar);
        return ShareLifetime(new HkVector4f(result));
    }

    /// <summary><c>RE::hkVector4f::operator/(const RE::hkVector4f&amp;) const</c></summary>
    public OwnedValue<HkVector4f> OperatorDivide(HkVector4f rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        var result = Bindings.HkVector4f.OperatorDivideOverloadb78b024b6b1773a1(Handle, rhs.Handle);
        return OwnedValue<HkVector4f>.Create(result, static address => new HkVector4f(address));
    }

    /// <summary><c>RE::hkVector4f::operator/(float) const</c></summary>
    public OwnedValue<HkVector4f> OperatorDivide(float scalar)
    {
        var result = Bindings.HkVector4f.OperatorDivideOverload204418d4a71c1b11(Handle, scalar);
        return OwnedValue<HkVector4f>.Create(result, static address => new HkVector4f(address));
    }

    /// <summary><c>RE::hkVector4f::operator/=(const RE::hkVector4f&amp;)</c></summary>
    public HkVector4f OperatorDivideAssign(HkVector4f rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        var result = Bindings.HkVector4f.OperatorDivideAssignOverload30add8dccd581db9(Handle, rhs.Handle);
        return ShareLifetime(new HkVector4f(result));
    }

    /// <summary><c>RE::hkVector4f::operator/=(float)</c></summary>
    public HkVector4f OperatorDivideAssign(float scalar)
    {
        var result = Bindings.HkVector4f.OperatorDivideAssignOverload976eccca28728d19(Handle, scalar);
        return ShareLifetime(new HkVector4f(result));
    }

    /// <summary><c>RE::hkVector4f::operator&lt;(const RE::hkVector4f&amp;) const</c></summary>
    public bool OperatorLess(HkVector4f rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        return Bindings.HkVector4f.OperatorLess(Handle, rhs.Handle);
    }

    /// <summary><c>RE::hkVector4f::operator==(const RE::hkVector4f&amp;) const</c></summary>
    public bool OperatorEqual(HkVector4f rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        return Bindings.HkVector4f.OperatorEqual(Handle, rhs.Handle);
    }

    /// <summary><c>RE::hkVector4f::operator&gt;(const RE::hkVector4f&amp;) const</c></summary>
    public bool OperatorGreater(HkVector4f rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        return Bindings.HkVector4f.OperatorGreater(Handle, rhs.Handle);
    }

    /// <summary><c>RE::hkVector4f::operator[](unsigned long long)</c></summary>
    public nint OperatorIndex(ulong pos) =>
        Bindings.HkVector4f.OperatorIndexOverloadbef6b834eede4ab6(Handle, pos);

    /// <summary><c>RE::hkVector4f::operator[](unsigned long long) const</c></summary>
    public nint OperatorIndexReadOnly(ulong pos) =>
        Bindings.HkVector4f.OperatorIndexOverloadcbf5aa62079895c9(Handle, pos);
}
