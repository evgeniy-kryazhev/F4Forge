namespace F4Forge.Geometry;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::NiTransform</c>.</summary>
public sealed class NiTransform : CommonLibObject
{
    internal NiTransform(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static NiTransform? FromHandle(nint address) => address == 0 ? null : new NiTransform(address);

    /// <summary><c>RE::NiTransform::Invert() const</c></summary>
    public OwnedValue<NiTransform> Invert()
    {
        var result = Bindings.NiTransform.Invert(Handle);
        return OwnedValue<NiTransform>.Create(result, static address => new NiTransform(address));
    }

    /// <summary><c>RE::NiTransform::MakeIdentity()</c></summary>
    public NiTransform MakeIdentity()
    {
        var result = Bindings.NiTransform.MakeIdentity(Handle);
        return ShareLifetime(new NiTransform(result));
    }

    /// <summary><c>RE::NiTransform::MakeInvert()</c></summary>
    public NiTransform MakeInvert()
    {
        var result = Bindings.NiTransform.MakeInvert(Handle);
        return ShareLifetime(new NiTransform(result));
    }

    /// <summary><c>RE::NiTransform::NiTransform()</c></summary>
    public static OwnedValue<NiTransform> Create()
    {
        var result = Bindings.NiTransform.CreateOverload8243be6143e3f175();
        return OwnedValue<NiTransform>.Create(result, static address => new NiTransform(address));
    }

    /// <summary><c>RE::NiTransform::NiTransform(const RE::NiMatrix3&amp;, const RE::NiPoint3&amp;, float)</c></summary>
    public static OwnedValue<NiTransform> Create(NiMatrix3 rotation, NiPoint3 translation, float scale)
    {
        ArgumentNullException.ThrowIfNull(rotation);
        ArgumentNullException.ThrowIfNull(translation);

        var result = Bindings.NiTransform.CreateOverloadcef9783b62387771(rotation.Handle, translation.Handle, scale);
        return OwnedValue<NiTransform>.Create(result, static address => new NiTransform(address));
    }

    /// <summary><c>RE::NiTransform::operator!=(const RE::NiTransform&amp;) const</c></summary>
    public bool OperatorNotEqual(NiTransform rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        return Bindings.NiTransform.OperatorNotEqual(Handle, rhs.Handle);
    }

    /// <summary><c>RE::NiTransform::operator*(const RE::NiPoint3&amp;) const</c></summary>
    public OwnedValue<NiPoint3> OperatorMultiply(NiPoint3 rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        var result = Bindings.NiTransform.OperatorMultiplyOverload367d82e8cd563bed(Handle, rhs.Handle);
        return OwnedValue<NiPoint3>.Create(result, static address => new NiPoint3(address));
    }

    /// <summary><c>RE::NiTransform::operator*(const RE::NiTransform&amp;) const</c></summary>
    public OwnedValue<NiTransform> OperatorMultiply(NiTransform rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        var result = Bindings.NiTransform.OperatorMultiplyOverloada78ccf70664b0346(Handle, rhs.Handle);
        return OwnedValue<NiTransform>.Create(result, static address => new NiTransform(address));
    }

    /// <summary><c>RE::NiTransform::operator==(const RE::NiTransform&amp;) const</c></summary>
    public bool OperatorEqual(NiTransform rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        return Bindings.NiTransform.OperatorEqual(Handle, rhs.Handle);
    }
}
