namespace F4Forge.Scaleform.Resources;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>Scaleform::GFx::Resource</c>.</summary>
public sealed class GFxResource : CommonLibObject
{
    internal GFxResource(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static GFxResource? FromHandle(nint address) => address == 0 ? null : new GFxResource(address);

    /// <summary><c>Scaleform::GFx::Resource::AddRef()</c></summary>
    public void AddRef() =>
        Bindings.Scaleform.GFxResource.AddRef(Handle);

    /// <summary><c>Scaleform::GFx::Resource::GetKey()</c></summary>
    /// <returns>An owned native value. Dispose it after use.</returns>
    public NativeValue GetKey() =>
        Bindings.Scaleform.GFxResource.GetKey(Handle);

    /// <summary><c>Scaleform::GFx::Resource::GetResourceReport()</c></summary>
    public nint GetResourceReport() =>
        Bindings.Scaleform.GFxResource.GetResourceReport(Handle);

    /// <summary><c>Scaleform::GFx::Resource::GetResourceTypeCode() const</c></summary>
    public uint GetResourceTypeCode() =>
        Bindings.Scaleform.GFxResource.GetResourceTypeCode(Handle);

    /// <summary><c>Scaleform::GFx::Resource::Release()</c></summary>
    public void Release() =>
        Bindings.Scaleform.GFxResource.Release(Handle);
}
