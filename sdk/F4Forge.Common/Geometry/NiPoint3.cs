namespace F4Forge.Geometry;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::NiPoint3</c>.</summary>
public sealed class NiPoint3 : CommonLibObject
{
    internal NiPoint3(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static NiPoint3? FromHandle(nint address) => address == 0 ? null : new NiPoint3(address);

    /// <summary><c>RE::NiPoint3::Cross(const RE::NiPoint3&amp;) const</c></summary>
    public OwnedValue<NiPoint3> Cross(NiPoint3 point)
    {
        ArgumentNullException.ThrowIfNull(point);

        var result = Bindings.NiPoint3.Cross(Handle, point.Handle);
        return OwnedValue<NiPoint3>.Create(result, static address => new NiPoint3(address));
    }

    /// <summary><c>RE::NiPoint3::Dot(const RE::NiPoint3&amp;) const</c></summary>
    public float Dot(NiPoint3 point)
    {
        ArgumentNullException.ThrowIfNull(point);

        return Bindings.NiPoint3.Dot(Handle, point.Handle);
    }

    /// <summary><c>RE::NiPoint3::GetDistance(const RE::NiPoint3&amp;) const</c></summary>
    public float GetDistance(NiPoint3 point)
    {
        ArgumentNullException.ThrowIfNull(point);

        return Bindings.NiPoint3.GetDistance(Handle, point.Handle);
    }

    /// <summary><c>RE::NiPoint3::GetSquaredDistance(const RE::NiPoint3&amp;) const</c></summary>
    public float GetSquaredDistance(NiPoint3 point)
    {
        ArgumentNullException.ThrowIfNull(point);

        return Bindings.NiPoint3.GetSquaredDistance(Handle, point.Handle);
    }

    /// <summary><c>RE::NiPoint3::GetZAngleFromVector() const</c></summary>
    public float GetZAngleFromVector() =>
        Bindings.NiPoint3.GetZAngleFromVector(Handle);

    /// <summary><c>RE::NiPoint3::Length() const</c></summary>
    public float Length() =>
        Bindings.NiPoint3.Length(Handle);

    /// <summary><c>RE::NiPoint3::NiPoint3()</c></summary>
    public static OwnedValue<NiPoint3> Create()
    {
        var result = Bindings.NiPoint3.CreateOverloadbc70f9c5e84ca077();
        return OwnedValue<NiPoint3>.Create(result, static address => new NiPoint3(address));
    }

    /// <summary><c>RE::NiPoint3::NiPoint3(const RE::NiPoint2&amp;)</c></summary>
    public static OwnedValue<NiPoint3> Create(NiPoint2 point)
    {
        ArgumentNullException.ThrowIfNull(point);

        var result = Bindings.NiPoint3.CreateOverload866e5ba67e283cf4(point.Handle);
        return OwnedValue<NiPoint3>.Create(result, static address => new NiPoint3(address));
    }

    /// <summary><c>RE::NiPoint3::NiPoint3(float, float, float)</c></summary>
    public static OwnedValue<NiPoint3> Create(float x, float y, float z)
    {
        var result = Bindings.NiPoint3.CreateOverload168a402f2dd8565d(x, y, z);
        return OwnedValue<NiPoint3>.Create(result, static address => new NiPoint3(address));
    }

    /// <summary><c>RE::NiPoint3::SqrLength() const</c></summary>
    public float SqrLength() =>
        Bindings.NiPoint3.SqrLength(Handle);

    /// <summary><c>RE::NiPoint3::UnitCross(const RE::NiPoint3&amp;) const</c></summary>
    public OwnedValue<NiPoint3> UnitCross(NiPoint3 point)
    {
        ArgumentNullException.ThrowIfNull(point);

        var result = Bindings.NiPoint3.UnitCross(Handle, point.Handle);
        return OwnedValue<NiPoint3>.Create(result, static address => new NiPoint3(address));
    }

    /// <summary><c>RE::NiPoint3::Unitize()</c></summary>
    public float Unitize() =>
        Bindings.NiPoint3.Unitize(Handle);

    /// <summary><c>RE::NiPoint3::operator!=(const RE::NiPoint3&amp;) const</c></summary>
    public bool OperatorNotEqual(NiPoint3 rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        return Bindings.NiPoint3.OperatorNotEqual(Handle, rhs.Handle);
    }

    /// <summary><c>RE::NiPoint3::operator*(const RE::NiPoint3&amp;) const</c></summary>
    public OwnedValue<NiPoint3> OperatorMultiply(NiPoint3 rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        var result = Bindings.NiPoint3.OperatorMultiplyOverload8a40e26d8ada2df4(Handle, rhs.Handle);
        return OwnedValue<NiPoint3>.Create(result, static address => new NiPoint3(address));
    }

    /// <summary><c>RE::NiPoint3::operator*(float) const</c></summary>
    public OwnedValue<NiPoint3> OperatorMultiply(float scalar)
    {
        var result = Bindings.NiPoint3.OperatorMultiplyOverload5f822ee1d8daaab6(Handle, scalar);
        return OwnedValue<NiPoint3>.Create(result, static address => new NiPoint3(address));
    }

    /// <summary><c>RE::NiPoint3::operator*=(const RE::NiPoint3&amp;)</c></summary>
    public NiPoint3 OperatorMultiplyAssign(NiPoint3 rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        var result = Bindings.NiPoint3.OperatorMultiplyAssignOverload898266c96b3bbed6(Handle, rhs.Handle);
        return ShareLifetime(new NiPoint3(result));
    }

    /// <summary><c>RE::NiPoint3::operator*=(float)</c></summary>
    public NiPoint3 OperatorMultiplyAssign(float scalar)
    {
        var result = Bindings.NiPoint3.OperatorMultiplyAssignOverload43e40166f7e3d0d4(Handle, scalar);
        return ShareLifetime(new NiPoint3(result));
    }

    /// <summary><c>RE::NiPoint3::operator+(const RE::NiPoint3&amp;) const</c></summary>
    public OwnedValue<NiPoint3> OperatorAdd(NiPoint3 rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        var result = Bindings.NiPoint3.OperatorAdd(Handle, rhs.Handle);
        return OwnedValue<NiPoint3>.Create(result, static address => new NiPoint3(address));
    }

    /// <summary><c>RE::NiPoint3::operator+=(const RE::NiPoint3&amp;)</c></summary>
    public NiPoint3 OperatorAddAssign(NiPoint3 rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        var result = Bindings.NiPoint3.OperatorAddAssignOverloadae325acbbc095615(Handle, rhs.Handle);
        return ShareLifetime(new NiPoint3(result));
    }

    /// <summary><c>RE::NiPoint3::operator+=(float)</c></summary>
    public NiPoint3 OperatorAddAssign(float scalar)
    {
        var result = Bindings.NiPoint3.OperatorAddAssignOverloade4ccce85a0971547(Handle, scalar);
        return ShareLifetime(new NiPoint3(result));
    }

    /// <summary><c>RE::NiPoint3::operator-() const</c></summary>
    public OwnedValue<NiPoint3> OperatorSubtract()
    {
        var result = Bindings.NiPoint3.OperatorSubtractOverloadc6bb01e4a8a42c1d(Handle);
        return OwnedValue<NiPoint3>.Create(result, static address => new NiPoint3(address));
    }

    /// <summary><c>RE::NiPoint3::operator-(const RE::NiPoint3&amp;) const</c></summary>
    public OwnedValue<NiPoint3> OperatorSubtract(NiPoint3 rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        var result = Bindings.NiPoint3.OperatorSubtractOverload171754621373553b(Handle, rhs.Handle);
        return OwnedValue<NiPoint3>.Create(result, static address => new NiPoint3(address));
    }

    /// <summary><c>RE::NiPoint3::operator-=(const RE::NiPoint3&amp;)</c></summary>
    public NiPoint3 OperatorSubtractAssign(NiPoint3 rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        var result = Bindings.NiPoint3.OperatorSubtractAssignOverloadfb3b64785399054f(Handle, rhs.Handle);
        return ShareLifetime(new NiPoint3(result));
    }

    /// <summary><c>RE::NiPoint3::operator-=(float)</c></summary>
    public NiPoint3 OperatorSubtractAssign(float scalar)
    {
        var result = Bindings.NiPoint3.OperatorSubtractAssignOverload94e8a0b9421c59d1(Handle, scalar);
        return ShareLifetime(new NiPoint3(result));
    }

    /// <summary><c>RE::NiPoint3::operator/(const RE::NiPoint3&amp;) const</c></summary>
    public OwnedValue<NiPoint3> OperatorDivide(NiPoint3 rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        var result = Bindings.NiPoint3.OperatorDivideOverloadef75ec2132849621(Handle, rhs.Handle);
        return OwnedValue<NiPoint3>.Create(result, static address => new NiPoint3(address));
    }

    /// <summary><c>RE::NiPoint3::operator/(float) const</c></summary>
    public OwnedValue<NiPoint3> OperatorDivide(float scalar)
    {
        var result = Bindings.NiPoint3.OperatorDivideOverloadfa79babebbe97227(Handle, scalar);
        return OwnedValue<NiPoint3>.Create(result, static address => new NiPoint3(address));
    }

    /// <summary><c>RE::NiPoint3::operator/=(const RE::NiPoint3&amp;)</c></summary>
    public NiPoint3 OperatorDivideAssign(NiPoint3 rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        var result = Bindings.NiPoint3.OperatorDivideAssignOverload64981f8a869cd761(Handle, rhs.Handle);
        return ShareLifetime(new NiPoint3(result));
    }

    /// <summary><c>RE::NiPoint3::operator/=(float)</c></summary>
    public NiPoint3 OperatorDivideAssign(float scalar)
    {
        var result = Bindings.NiPoint3.OperatorDivideAssignOverload9145ffc2f37512eb(Handle, scalar);
        return ShareLifetime(new NiPoint3(result));
    }

    /// <summary><c>RE::NiPoint3::operator&lt;(const RE::NiPoint3&amp;) const</c></summary>
    public bool OperatorLess(NiPoint3 rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        return Bindings.NiPoint3.OperatorLess(Handle, rhs.Handle);
    }

    /// <summary><c>RE::NiPoint3::operator==(const RE::NiPoint3&amp;) const</c></summary>
    public bool OperatorEqual(NiPoint3 rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        return Bindings.NiPoint3.OperatorEqual(Handle, rhs.Handle);
    }

    /// <summary><c>RE::NiPoint3::operator&gt;(const RE::NiPoint3&amp;) const</c></summary>
    public bool OperatorGreater(NiPoint3 rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        return Bindings.NiPoint3.OperatorGreater(Handle, rhs.Handle);
    }

    /// <summary><c>RE::NiPoint3::operator[](unsigned long long)</c></summary>
    public nint OperatorIndex(ulong pos) =>
        Bindings.NiPoint3.OperatorIndexOverloade95102207af1131c(Handle, pos);

    /// <summary><c>RE::NiPoint3::operator[](unsigned long long) const</c></summary>
    public nint OperatorIndexReadOnly(ulong pos) =>
        Bindings.NiPoint3.OperatorIndexOverloada3b83aa516d54527(Handle, pos);
}
