namespace F4Forge.Geometry;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::NiMatrix3</c>.</summary>
public sealed class NiMatrix3 : CommonLibObject
{
    internal NiMatrix3(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static NiMatrix3? FromHandle(nint address) => address == 0 ? null : new NiMatrix3(address);

    /// <summary><c>RE::NiMatrix3::FromEulerAnglesXYZ(const RE::NiPoint3&amp;)</c></summary>
    public void FromEulerAnglesXYZ(NiPoint3 point)
    {
        ArgumentNullException.ThrowIfNull(point);

        Bindings.NiMatrix3.FromEulerAnglesXYZOverload9744d91583978d54(Handle, point.Handle);
    }

    /// <summary><c>RE::NiMatrix3::FromEulerAnglesXYZ(float, float, float)</c></summary>
    public void FromEulerAnglesXYZ(float x, float y, float z) =>
        Bindings.NiMatrix3.FromEulerAnglesXYZOverloadbba263131c353c7a(Handle, x, y, z);

    /// <summary><c>RE::NiMatrix3::FromEulerAnglesXZY(float, float, float)</c></summary>
    public void FromEulerAnglesXZY(float x, float z, float y) =>
        Bindings.NiMatrix3.FromEulerAnglesXZY(Handle, x, z, y);

    /// <summary><c>RE::NiMatrix3::FromEulerAnglesYXZ(float, float, float)</c></summary>
    public void FromEulerAnglesYXZ(float y, float x, float z) =>
        Bindings.NiMatrix3.FromEulerAnglesYXZ(Handle, y, x, z);

    /// <summary><c>RE::NiMatrix3::FromEulerAnglesYZX(float, float, float)</c></summary>
    public void FromEulerAnglesYZX(float y, float z, float x) =>
        Bindings.NiMatrix3.FromEulerAnglesYZX(Handle, y, z, x);

    /// <summary><c>RE::NiMatrix3::FromEulerAnglesZXY(float, float, float)</c></summary>
    public void FromEulerAnglesZXY(float z, float x, float y) =>
        Bindings.NiMatrix3.FromEulerAnglesZXY(Handle, z, x, y);

    /// <summary><c>RE::NiMatrix3::FromEulerAnglesZYX(float, float, float)</c></summary>
    public void FromEulerAnglesZYX(float z, float y, float x) =>
        Bindings.NiMatrix3.FromEulerAnglesZYX(Handle, z, y, x);

    /// <summary><c>RE::NiMatrix3::MakeIdentity()</c></summary>
    public void MakeIdentity() =>
        Bindings.NiMatrix3.MakeIdentity(Handle);

    /// <summary><c>RE::NiMatrix3::NiMatrix3()</c></summary>
    public static OwnedValue<NiMatrix3> Create()
    {
        var result = Bindings.NiMatrix3.CreateOverloadf3a1def2a3a0bea9();
        return OwnedValue<NiMatrix3>.Create(result, static address => new NiMatrix3(address));
    }

    /// <summary><c>RE::NiMatrix3::NiMatrix3(const RE::NiPoint4&amp;, const RE::NiPoint4&amp;, const RE::NiPoint4&amp;)</c></summary>
    public static OwnedValue<NiMatrix3> Create(NiPoint4 point0, NiPoint4 point1, NiPoint4 point2)
    {
        ArgumentNullException.ThrowIfNull(point0);
        ArgumentNullException.ThrowIfNull(point1);
        ArgumentNullException.ThrowIfNull(point2);

        var result = Bindings.NiMatrix3.CreateOverload2d870091d75e1696(point0.Handle, point1.Handle, point2.Handle);
        return OwnedValue<NiMatrix3>.Create(result, static address => new NiMatrix3(address));
    }

    /// <summary><c>RE::NiMatrix3::NiMatrix3(float, float, float, float, float, float, float, float, float, float, float, float)</c></summary>
    public static OwnedValue<NiMatrix3> Create(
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
        var result = Bindings.NiMatrix3.CreateOverload43cde82cdfe0223d(x0, y0, z0, w0, x1, y1, z1, w1, x2, y2, z2, w2);
        return OwnedValue<NiMatrix3>.Create(result, static address => new NiMatrix3(address));
    }

    /// <summary><c>RE::NiMatrix3::ToEulerAnglesXYZ(RE::NiPoint3&amp;) const</c></summary>
    public bool ToEulerAnglesXYZ(NiPoint3 point)
    {
        ArgumentNullException.ThrowIfNull(point);

        return Bindings.NiMatrix3.ToEulerAnglesXYZOverloadc645406b09e6a0f9(Handle, point.Handle);
    }

    /// <summary><c>RE::NiMatrix3::ToEulerAnglesXYZ(float &amp;, float &amp;, float &amp;) const</c></summary>
    public unsafe bool ToEulerAnglesXYZ(ref float x, ref float y, ref float z)
    {
        fixed (float* xPointer = &x)
        fixed (float* yPointer = &y)
        fixed (float* zPointer = &z)
        {
            return Bindings.NiMatrix3.ToEulerAnglesXYZOverloadce04271777581864(Handle, (nint)xPointer, (nint)yPointer, (nint)zPointer);
        }
    }

    /// <summary><c>RE::NiMatrix3::ToEulerAnglesXZY(float &amp;, float &amp;, float &amp;) const</c></summary>
    public unsafe bool ToEulerAnglesXZY(ref float x, ref float z, ref float y)
    {
        fixed (float* xPointer = &x)
        fixed (float* zPointer = &z)
        fixed (float* yPointer = &y)
        {
            return Bindings.NiMatrix3.ToEulerAnglesXZY(Handle, (nint)xPointer, (nint)zPointer, (nint)yPointer);
        }
    }

    /// <summary><c>RE::NiMatrix3::ToEulerAnglesYXZ(float &amp;, float &amp;, float &amp;) const</c></summary>
    public unsafe bool ToEulerAnglesYXZ(ref float y, ref float x, ref float z)
    {
        fixed (float* yPointer = &y)
        fixed (float* xPointer = &x)
        fixed (float* zPointer = &z)
        {
            return Bindings.NiMatrix3.ToEulerAnglesYXZ(Handle, (nint)yPointer, (nint)xPointer, (nint)zPointer);
        }
    }

    /// <summary><c>RE::NiMatrix3::ToEulerAnglesYZX(float &amp;, float &amp;, float &amp;) const</c></summary>
    public unsafe bool ToEulerAnglesYZX(ref float y, ref float z, ref float x)
    {
        fixed (float* yPointer = &y)
        fixed (float* zPointer = &z)
        fixed (float* xPointer = &x)
        {
            return Bindings.NiMatrix3.ToEulerAnglesYZX(Handle, (nint)yPointer, (nint)zPointer, (nint)xPointer);
        }
    }

    /// <summary><c>RE::NiMatrix3::ToEulerAnglesZXY(float &amp;, float &amp;, float &amp;) const</c></summary>
    public unsafe bool ToEulerAnglesZXY(ref float z, ref float y, ref float x)
    {
        fixed (float* zPointer = &z)
        fixed (float* yPointer = &y)
        fixed (float* xPointer = &x)
        {
            return Bindings.NiMatrix3.ToEulerAnglesZXY(Handle, (nint)zPointer, (nint)yPointer, (nint)xPointer);
        }
    }

    /// <summary><c>RE::NiMatrix3::ToEulerAnglesZYX(float &amp;, float &amp;, float &amp;) const</c></summary>
    public unsafe bool ToEulerAnglesZYX(ref float z, ref float y, ref float x)
    {
        fixed (float* zPointer = &z)
        fixed (float* yPointer = &y)
        fixed (float* xPointer = &x)
        {
            return Bindings.NiMatrix3.ToEulerAnglesZYX(Handle, (nint)zPointer, (nint)yPointer, (nint)xPointer);
        }
    }

    /// <summary><c>RE::NiMatrix3::Transpose() const</c></summary>
    public OwnedValue<NiMatrix3> Transpose()
    {
        var result = Bindings.NiMatrix3.Transpose(Handle);
        return OwnedValue<NiMatrix3>.Create(result, static address => new NiMatrix3(address));
    }

    /// <summary><c>RE::NiMatrix3::operator!=(const RE::NiMatrix3&amp;) const</c></summary>
    public bool OperatorNotEqual(NiMatrix3 rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        return Bindings.NiMatrix3.OperatorNotEqual(Handle, rhs.Handle);
    }

    /// <summary><c>RE::NiMatrix3::operator*(const RE::NiMatrix3&amp;) const</c></summary>
    public OwnedValue<NiMatrix3> OperatorMultiply(NiMatrix3 rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        var result = Bindings.NiMatrix3.OperatorMultiplyOverload25fa099b1effbb02(Handle, rhs.Handle);
        return OwnedValue<NiMatrix3>.Create(result, static address => new NiMatrix3(address));
    }

    /// <summary><c>RE::NiMatrix3::operator*(const RE::NiPoint3&amp;) const</c></summary>
    public OwnedValue<NiPoint3> OperatorMultiply(NiPoint3 rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        var result = Bindings.NiMatrix3.OperatorMultiplyOverloadaf3da7df97060743(Handle, rhs.Handle);
        return OwnedValue<NiPoint3>.Create(result, static address => new NiPoint3(address));
    }

    /// <summary><c>RE::NiMatrix3::operator*(float) const</c></summary>
    public OwnedValue<NiMatrix3> OperatorMultiply(float scalar)
    {
        var result = Bindings.NiMatrix3.OperatorMultiplyOverload1b6f525d328bad01(Handle, scalar);
        return OwnedValue<NiMatrix3>.Create(result, static address => new NiMatrix3(address));
    }

    /// <summary><c>RE::NiMatrix3::operator==(const RE::NiMatrix3&amp;) const</c></summary>
    public bool OperatorEqual(NiMatrix3 rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        return Bindings.NiMatrix3.OperatorEqual(Handle, rhs.Handle);
    }

    /// <summary><c>RE::NiMatrix3::operator[](unsigned long long)</c></summary>
    public NiPoint4 OperatorIndex(ulong pos)
    {
        var result = Bindings.NiMatrix3.OperatorIndexOverload98bf946faaa04cbf(Handle, pos);
        return ShareLifetime(new NiPoint4(result));
    }

    /// <summary><c>RE::NiMatrix3::operator[](unsigned long long) const</c></summary>
    public NiPoint4 OperatorIndexReadOnly(ulong pos)
    {
        var result = Bindings.NiMatrix3.OperatorIndexOverload10559d2cad83c82c(Handle, pos);
        return ShareLifetime(new NiPoint4(result));
    }
}
