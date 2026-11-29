namespace F4Forge.Geometry;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::NiPoint2</c>.</summary>
public sealed class NiPoint2 : CommonLibObject
{
    internal NiPoint2(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static NiPoint2? FromHandle(nint address) => address == 0 ? null : new NiPoint2(address);

    /// <summary><c>RE::NiPoint2::NiPoint2()</c></summary>
    public static OwnedValue<NiPoint2> Create()
    {
        var result = Bindings.NiPoint2.CreateOverload57d12ea652edd783();
        return OwnedValue<NiPoint2>.Create(result, static address => new NiPoint2(address));
    }

    /// <summary><c>RE::NiPoint2::NiPoint2(float, float)</c></summary>
    public static OwnedValue<NiPoint2> Create(float x, float y)
    {
        var result = Bindings.NiPoint2.CreateOverloadd8e6a54ae93ad247(x, y);
        return OwnedValue<NiPoint2>.Create(result, static address => new NiPoint2(address));
    }

    /// <summary><c>RE::NiPoint2::operator!=(const RE::NiPoint2&amp;) const</c></summary>
    public bool OperatorNotEqual(NiPoint2 rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        return Bindings.NiPoint2.OperatorNotEqual(Handle, rhs.Handle);
    }

    /// <summary><c>RE::NiPoint2::operator*(const RE::NiPoint2&amp;) const</c></summary>
    public OwnedValue<NiPoint2> OperatorMultiplyOverloada5eff6805fd14b8(NiPoint2 rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        var result = Bindings.NiPoint2.OperatorMultiplyOverloada5eff6805fd14b8(Handle, rhs.Handle);
        return OwnedValue<NiPoint2>.Create(result, static address => new NiPoint2(address));
    }

    /// <summary><c>RE::NiPoint2::operator*(float) const</c></summary>
    public OwnedValue<NiPoint2> OperatorMultiply(float scalar)
    {
        var result = Bindings.NiPoint2.OperatorMultiplyOverload6fd489fa53043c55(Handle, scalar);
        return OwnedValue<NiPoint2>.Create(result, static address => new NiPoint2(address));
    }

    /// <summary><c>RE::NiPoint2::operator*=(const RE::NiPoint2&amp;)</c></summary>
    public NiPoint2 OperatorMultiplyAssign(NiPoint2 rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        var result = Bindings.NiPoint2.OperatorMultiplyAssignOverload6202ecb100e180fc(Handle, rhs.Handle);
        return ShareLifetime(new NiPoint2(result));
    }

    /// <summary><c>RE::NiPoint2::operator*=(float)</c></summary>
    public NiPoint2 OperatorMultiplyAssignOverload180732af3ab40c5(float scalar)
    {
        var result = Bindings.NiPoint2.OperatorMultiplyAssignOverload180732af3ab40c5(Handle, scalar);
        return ShareLifetime(new NiPoint2(result));
    }

    /// <summary><c>RE::NiPoint2::operator+(const RE::NiPoint2&amp;) const</c></summary>
    public OwnedValue<NiPoint2> OperatorAdd(NiPoint2 rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        var result = Bindings.NiPoint2.OperatorAdd(Handle, rhs.Handle);
        return OwnedValue<NiPoint2>.Create(result, static address => new NiPoint2(address));
    }

    /// <summary><c>RE::NiPoint2::operator+=(const RE::NiPoint2&amp;)</c></summary>
    public NiPoint2 OperatorAddAssign(NiPoint2 rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        var result = Bindings.NiPoint2.OperatorAddAssignOverload27083b6d1fc5fc0b(Handle, rhs.Handle);
        return ShareLifetime(new NiPoint2(result));
    }

    /// <summary><c>RE::NiPoint2::operator+=(float)</c></summary>
    public NiPoint2 OperatorAddAssign(float scalar)
    {
        var result = Bindings.NiPoint2.OperatorAddAssignOverload2a0f7fd2460d1c62(Handle, scalar);
        return ShareLifetime(new NiPoint2(result));
    }

    /// <summary><c>RE::NiPoint2::operator-() const</c></summary>
    public OwnedValue<NiPoint2> OperatorSubtract()
    {
        var result = Bindings.NiPoint2.OperatorSubtractOverload295494d335c09f4c(Handle);
        return OwnedValue<NiPoint2>.Create(result, static address => new NiPoint2(address));
    }

    /// <summary><c>RE::NiPoint2::operator-(const RE::NiPoint2&amp;) const</c></summary>
    public OwnedValue<NiPoint2> OperatorSubtract(NiPoint2 rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        var result = Bindings.NiPoint2.OperatorSubtractOverloadedd631d4986b2127(Handle, rhs.Handle);
        return OwnedValue<NiPoint2>.Create(result, static address => new NiPoint2(address));
    }

    /// <summary><c>RE::NiPoint2::operator-=(const RE::NiPoint2&amp;)</c></summary>
    public NiPoint2 OperatorSubtractAssign(NiPoint2 rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        var result = Bindings.NiPoint2.OperatorSubtractAssignOverload2b390d6472fa7149(Handle, rhs.Handle);
        return ShareLifetime(new NiPoint2(result));
    }

    /// <summary><c>RE::NiPoint2::operator-=(float)</c></summary>
    public NiPoint2 OperatorSubtractAssign(float scalar)
    {
        var result = Bindings.NiPoint2.OperatorSubtractAssignOverload61c64558fbb08ae0(Handle, scalar);
        return ShareLifetime(new NiPoint2(result));
    }

    /// <summary><c>RE::NiPoint2::operator/(const RE::NiPoint2&amp;) const</c></summary>
    public OwnedValue<NiPoint2> OperatorDivide(NiPoint2 rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        var result = Bindings.NiPoint2.OperatorDivideOverloadc61de322e70ab6f9(Handle, rhs.Handle);
        return OwnedValue<NiPoint2>.Create(result, static address => new NiPoint2(address));
    }

    /// <summary><c>RE::NiPoint2::operator/(float) const</c></summary>
    public OwnedValue<NiPoint2> OperatorDivide(float scalar)
    {
        var result = Bindings.NiPoint2.OperatorDivideOverloadd0bc09a737258264(Handle, scalar);
        return OwnedValue<NiPoint2>.Create(result, static address => new NiPoint2(address));
    }

    /// <summary><c>RE::NiPoint2::operator/=(const RE::NiPoint2&amp;)</c></summary>
    public NiPoint2 OperatorDivideAssignOverloaddc35df5934a0087(NiPoint2 rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        var result = Bindings.NiPoint2.OperatorDivideAssignOverloaddc35df5934a0087(Handle, rhs.Handle);
        return ShareLifetime(new NiPoint2(result));
    }

    /// <summary><c>RE::NiPoint2::operator/=(float)</c></summary>
    public NiPoint2 OperatorDivideAssign(float scalar)
    {
        var result = Bindings.NiPoint2.OperatorDivideAssignOverloade30028b03ad22a16(Handle, scalar);
        return ShareLifetime(new NiPoint2(result));
    }

    /// <summary><c>RE::NiPoint2::operator&lt;(const RE::NiPoint2&amp;) const</c></summary>
    public bool OperatorLess(NiPoint2 rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        return Bindings.NiPoint2.OperatorLess(Handle, rhs.Handle);
    }

    /// <summary><c>RE::NiPoint2::operator==(const RE::NiPoint2&amp;) const</c></summary>
    public bool OperatorEqual(NiPoint2 rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        return Bindings.NiPoint2.OperatorEqual(Handle, rhs.Handle);
    }

    /// <summary><c>RE::NiPoint2::operator&gt;(const RE::NiPoint2&amp;) const</c></summary>
    public bool OperatorGreater(NiPoint2 rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        return Bindings.NiPoint2.OperatorGreater(Handle, rhs.Handle);
    }

    /// <summary><c>RE::NiPoint2::operator[](unsigned long long)</c></summary>
    public nint OperatorIndex(ulong pos) =>
        Bindings.NiPoint2.OperatorIndexOverloadbdb2c961e140a7f3(Handle, pos);

    /// <summary><c>RE::NiPoint2::operator[](unsigned long long) const</c></summary>
    public nint OperatorIndexReadOnly(ulong pos) =>
        Bindings.NiPoint2.OperatorIndexOverloade3f30944f48eb5e8(Handle, pos);
}
