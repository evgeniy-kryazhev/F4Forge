namespace F4Forge.Scaleform.Memory;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>Scaleform::RefCountImpl</c>.</summary>
public sealed class RefCountImpl : CommonLibObject
{
    internal RefCountImpl(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static RefCountImpl? FromHandle(nint address) => address == 0 ? null : new RefCountImpl(address);

    /// <summary><c>Scaleform::RefCountImpl::AddRef()</c></summary>
    public void AddRef() =>
        Bindings.Scaleform.RefCountImpl.AddRef(Handle);

    /// <summary><c>Scaleform::RefCountImpl::Release()</c></summary>
    public void Release() =>
        Bindings.Scaleform.RefCountImpl.Release(Handle);
}
