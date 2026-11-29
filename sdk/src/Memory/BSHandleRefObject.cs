namespace F4Forge.Memory;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Rendering;

/// <summary>Typed view of <c>RE::BSHandleRefObject</c>.</summary>
public sealed class BSHandleRefObject : CommonLibObject
{
    internal BSHandleRefObject(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSHandleRefObject? FromHandle(nint address) => address == 0 ? null : new BSHandleRefObject(address);

    /// <summary>Views the same native address as its primary NiRefObject base subobject.</summary>
    public NiRefObject AsNiRefObject() => ShareLifetime(new NiRefObject(Handle));

    /// <summary><c>RE::BSHandleRefObject::DecRefCount()</c></summary>
    public uint DecRefCount() =>
        Bindings.BSHandleRefObject.DecRefCount(Handle);

    /// <summary><c>RE::BSHandleRefObject::IncRefCount()</c></summary>
    public void IncRefCount() =>
        Bindings.BSHandleRefObject.IncRefCount(Handle);

    /// <summary><c>RE::BSHandleRefObject::QRefCount() const</c></summary>
    public uint QRefCount() =>
        Bindings.BSHandleRefObject.QRefCount(Handle);
}
