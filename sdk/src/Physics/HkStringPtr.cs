namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::hkStringPtr</c>.</summary>
public sealed class HkStringPtr : CommonLibObject
{
    internal HkStringPtr(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static HkStringPtr? FromHandle(nint address) => address == 0 ? null : new HkStringPtr(address);

    /// <summary><c>RE::hkStringPtr::c_str() const</c></summary>
    public nint CStr() =>
        Bindings.HkStringPtr.CStr(Handle);

    /// <summary><c>RE::hkStringPtr::data() const</c></summary>
    public nint Data() =>
        Bindings.HkStringPtr.Data(Handle);

    /// <summary><c>RE::hkStringPtr::empty() const</c></summary>
    public bool Empty() =>
        Bindings.HkStringPtr.Empty(Handle);

    /// <summary><c>RE::hkStringPtr::hkStringPtr()</c></summary>
    public static OwnedValue<HkStringPtr> CreateOverloada8b8cec2da6973()
    {
        var result = Bindings.HkStringPtr.CreateOverloada8b8cec2da6973();
        return OwnedValue<HkStringPtr>.Create(result, static address => new HkStringPtr(address));
    }

    /// <summary><c>RE::hkStringPtr::hkStringPtr(const char *)</c></summary>
    public static OwnedValue<HkStringPtr> Create(nint data)
    {
        var result = Bindings.HkStringPtr.CreateOverload79c8911fdc26032e(data);
        return OwnedValue<HkStringPtr>.Create(result, static address => new HkStringPtr(address));
    }

    /// <summary><c>RE::hkStringPtr::length() const</c></summary>
    public int Length() =>
        Bindings.HkStringPtr.Length(Handle);

    /// <summary><c>RE::hkStringPtr::size() const</c></summary>
    public int Size() =>
        Bindings.HkStringPtr.Size(Handle);
}
