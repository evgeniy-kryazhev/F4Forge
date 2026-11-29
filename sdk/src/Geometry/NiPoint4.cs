namespace F4Forge.Geometry;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::NiPoint4</c>.</summary>
public sealed class NiPoint4 : CommonLibObject
{
    internal NiPoint4(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static NiPoint4? FromHandle(nint address) => address == 0 ? null : new NiPoint4(address);

    /// <summary><c>RE::NiPoint4::NiPoint4()</c></summary>
    public static OwnedValue<NiPoint4> Create()
    {
        var result = Bindings.NiPoint4.CreateOverload85e155c29c5e1057();
        return OwnedValue<NiPoint4>.Create(result, static address => new NiPoint4(address));
    }

    /// <summary><c>RE::NiPoint4::NiPoint4(const RE::NiPoint2&amp;)</c></summary>
    public static OwnedValue<NiPoint4> Create(NiPoint2 point)
    {
        ArgumentNullException.ThrowIfNull(point);

        var result = Bindings.NiPoint4.CreateOverloadc27ad5335c7b6054(point.Handle);
        return OwnedValue<NiPoint4>.Create(result, static address => new NiPoint4(address));
    }

    /// <summary><c>RE::NiPoint4::NiPoint4(const RE::NiPoint3&amp;)</c></summary>
    public static OwnedValue<NiPoint4> Create(NiPoint3 point)
    {
        ArgumentNullException.ThrowIfNull(point);

        var result = Bindings.NiPoint4.CreateOverloadb9a884335770a3f3(point.Handle);
        return OwnedValue<NiPoint4>.Create(result, static address => new NiPoint4(address));
    }

    /// <summary><c>RE::NiPoint4::NiPoint4(float, float, float, float)</c></summary>
    public static OwnedValue<NiPoint4> Create(float x, float y, float z, float w)
    {
        var result = Bindings.NiPoint4.CreateOverloadf356fb605470b133(x, y, z, w);
        return OwnedValue<NiPoint4>.Create(result, static address => new NiPoint4(address));
    }

    /// <summary><c>RE::NiPoint4::operator!=(const RE::NiPoint4&amp;) const</c></summary>
    public bool OperatorNotEqual(NiPoint4 rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        return Bindings.NiPoint4.OperatorNotEqual(Handle, rhs.Handle);
    }

    /// <summary><c>RE::NiPoint4::operator*(const RE::NiPoint4&amp;) const</c></summary>
    public OwnedValue<NiPoint4> OperatorMultiply(NiPoint4 rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        var result = Bindings.NiPoint4.OperatorMultiplyOverloadc1590c95e003eeb8(Handle, rhs.Handle);
        return OwnedValue<NiPoint4>.Create(result, static address => new NiPoint4(address));
    }

    /// <summary><c>RE::NiPoint4::operator*(float) const</c></summary>
    public OwnedValue<NiPoint4> OperatorMultiply(float scalar)
    {
        var result = Bindings.NiPoint4.OperatorMultiplyOverload5e6e68bb854e11e7(Handle, scalar);
        return OwnedValue<NiPoint4>.Create(result, static address => new NiPoint4(address));
    }

    /// <summary><c>RE::NiPoint4::operator*=(const RE::NiPoint4&amp;)</c></summary>
    public NiPoint4 OperatorMultiplyAssign(NiPoint4 rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        var result = Bindings.NiPoint4.OperatorMultiplyAssignOverloadf9e61484472b29b0(Handle, rhs.Handle);
        return ShareLifetime(new NiPoint4(result));
    }

    /// <summary><c>RE::NiPoint4::operator*=(float)</c></summary>
    public NiPoint4 OperatorMultiplyAssign(float scalar)
    {
        var result = Bindings.NiPoint4.OperatorMultiplyAssignOverloadb9c3668cec64ddab(Handle, scalar);
        return ShareLifetime(new NiPoint4(result));
    }

    /// <summary><c>RE::NiPoint4::operator+(const RE::NiPoint4&amp;) const</c></summary>
    public OwnedValue<NiPoint4> OperatorAdd(NiPoint4 rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        var result = Bindings.NiPoint4.OperatorAdd(Handle, rhs.Handle);
        return OwnedValue<NiPoint4>.Create(result, static address => new NiPoint4(address));
    }

    /// <summary><c>RE::NiPoint4::operator+=(const RE::NiPoint4&amp;)</c></summary>
    public NiPoint4 OperatorAddAssign(NiPoint4 rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        var result = Bindings.NiPoint4.OperatorAddAssignOverload4e748d4f966f10af(Handle, rhs.Handle);
        return ShareLifetime(new NiPoint4(result));
    }

    /// <summary><c>RE::NiPoint4::operator+=(float)</c></summary>
    public NiPoint4 OperatorAddAssign(float scalar)
    {
        var result = Bindings.NiPoint4.OperatorAddAssignOverloadbfae406934e4da68(Handle, scalar);
        return ShareLifetime(new NiPoint4(result));
    }

    /// <summary><c>RE::NiPoint4::operator-() const</c></summary>
    public OwnedValue<NiPoint4> OperatorSubtractOverloadec7fb12052501ae()
    {
        var result = Bindings.NiPoint4.OperatorSubtractOverloadec7fb12052501ae(Handle);
        return OwnedValue<NiPoint4>.Create(result, static address => new NiPoint4(address));
    }

    /// <summary><c>RE::NiPoint4::operator-(const RE::NiPoint4&amp;) const</c></summary>
    public OwnedValue<NiPoint4> OperatorSubtractOverloade97655f932a5003(NiPoint4 rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        var result = Bindings.NiPoint4.OperatorSubtractOverloade97655f932a5003(Handle, rhs.Handle);
        return OwnedValue<NiPoint4>.Create(result, static address => new NiPoint4(address));
    }

    /// <summary><c>RE::NiPoint4::operator-=(const RE::NiPoint4&amp;)</c></summary>
    public NiPoint4 OperatorSubtractAssign(NiPoint4 rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        var result = Bindings.NiPoint4.OperatorSubtractAssignOverloade2695604812180cd(Handle, rhs.Handle);
        return ShareLifetime(new NiPoint4(result));
    }

    /// <summary><c>RE::NiPoint4::operator-=(float)</c></summary>
    public NiPoint4 OperatorSubtractAssignOverloadac34491d474d9ca(float scalar)
    {
        var result = Bindings.NiPoint4.OperatorSubtractAssignOverloadac34491d474d9ca(Handle, scalar);
        return ShareLifetime(new NiPoint4(result));
    }

    /// <summary><c>RE::NiPoint4::operator/(const RE::NiPoint4&amp;) const</c></summary>
    public OwnedValue<NiPoint4> OperatorDivide(NiPoint4 rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        var result = Bindings.NiPoint4.OperatorDivideOverloadf6cebe7b0e028c95(Handle, rhs.Handle);
        return OwnedValue<NiPoint4>.Create(result, static address => new NiPoint4(address));
    }

    /// <summary><c>RE::NiPoint4::operator/(float) const</c></summary>
    public OwnedValue<NiPoint4> OperatorDivide(float scalar)
    {
        var result = Bindings.NiPoint4.OperatorDivideOverloada67af096faf73d76(Handle, scalar);
        return OwnedValue<NiPoint4>.Create(result, static address => new NiPoint4(address));
    }

    /// <summary><c>RE::NiPoint4::operator/=(const RE::NiPoint4&amp;)</c></summary>
    public NiPoint4 OperatorDivideAssign(NiPoint4 rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        var result = Bindings.NiPoint4.OperatorDivideAssignOverload1fd1851edfaa036b(Handle, rhs.Handle);
        return ShareLifetime(new NiPoint4(result));
    }

    /// <summary><c>RE::NiPoint4::operator/=(float)</c></summary>
    public NiPoint4 OperatorDivideAssign(float scalar)
    {
        var result = Bindings.NiPoint4.OperatorDivideAssignOverload6a5f3db88c4b0c94(Handle, scalar);
        return ShareLifetime(new NiPoint4(result));
    }

    /// <summary><c>RE::NiPoint4::operator&lt;(const RE::NiPoint4&amp;) const</c></summary>
    public bool OperatorLess(NiPoint4 rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        return Bindings.NiPoint4.OperatorLess(Handle, rhs.Handle);
    }

    /// <summary><c>RE::NiPoint4::operator==(const RE::NiPoint4&amp;) const</c></summary>
    public bool OperatorEqual(NiPoint4 rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        return Bindings.NiPoint4.OperatorEqual(Handle, rhs.Handle);
    }

    /// <summary><c>RE::NiPoint4::operator&gt;(const RE::NiPoint4&amp;) const</c></summary>
    public bool OperatorGreater(NiPoint4 rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        return Bindings.NiPoint4.OperatorGreater(Handle, rhs.Handle);
    }

    /// <summary><c>RE::NiPoint4::operator[](unsigned long long)</c></summary>
    public nint OperatorIndex(ulong pos) =>
        Bindings.NiPoint4.OperatorIndexOverloadd7b9ccf55e4aed4d(Handle, pos);

    /// <summary><c>RE::NiPoint4::operator[](unsigned long long) const</c></summary>
    public nint OperatorIndexReadOnly(ulong pos) =>
        Bindings.NiPoint4.OperatorIndexOverload507d53c31e37b682(Handle, pos);
}
