namespace F4Forge.Memory;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSIntrusiveRefCounted</c>.</summary>
public sealed class BSIntrusiveRefCounted : CommonLibObject
{
    internal BSIntrusiveRefCounted(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSIntrusiveRefCounted? FromHandle(nint address) => address == 0 ? null : new BSIntrusiveRefCounted(address);

    /// <summary><c>RE::BSIntrusiveRefCounted::BSIntrusiveRefCounted()</c></summary>
    public static OwnedValue<BSIntrusiveRefCounted> Create()
    {
        var result = Bindings.BSIntrusiveRefCounted.CreateOverload82cf8a3590a76019();
        return OwnedValue<BSIntrusiveRefCounted>.Create(result, static address => new BSIntrusiveRefCounted(address));
    }

    /// <summary><c>RE::BSIntrusiveRefCounted::DecRef() const</c></summary>
    public uint DecRef() =>
        Bindings.BSIntrusiveRefCounted.DecRef(Handle);

    /// <summary><c>RE::BSIntrusiveRefCounted::IncRef() const</c></summary>
    public uint IncRef() =>
        Bindings.BSIntrusiveRefCounted.IncRef(Handle);

    /// <summary><c>RE::BSIntrusiveRefCounted::QRefCount() const</c></summary>
    public uint QRefCount() =>
        Bindings.BSIntrusiveRefCounted.QRefCount(Handle);
}
