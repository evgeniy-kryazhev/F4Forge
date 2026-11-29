namespace F4Forge.Resources;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSResource::ICacheDriveOp</c>.</summary>
public sealed class BSResourceICacheDriveOp : CommonLibObject
{
    internal BSResourceICacheDriveOp(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSResourceICacheDriveOp? FromHandle(nint address) => address == 0 ? null : new BSResourceICacheDriveOp(address);

    /// <summary><c>RE::BSResource::ICacheDriveOp::OnComplete(RE::BSResource::CacheDrive &amp;)</c></summary>
    public void OnComplete(nint pCacheDrive) =>
        Bindings.BSResourceICacheDriveOp.OnComplete(Handle, pCacheDrive);

    /// <summary><c>RE::BSResource::ICacheDriveOp::OnError(RE::BSResource::CacheDrive &amp;)</c></summary>
    public void OnError(nint pCacheDrive) =>
        Bindings.BSResourceICacheDriveOp.OnError(Handle, pCacheDrive);

    /// <summary><c>RE::BSResource::ICacheDriveOp::OnInit(RE::BSResource::CacheDrive &amp;)</c></summary>
    public void OnInit(nint pCacheDrive) =>
        Bindings.BSResourceICacheDriveOp.OnInit(Handle, pCacheDrive);

    /// <summary><c>RE::BSResource::ICacheDriveOp::OnPacketWrite(RE::BSResource::CacheDrive &amp;, unsigned long long)</c></summary>
    public void OnPacketWrite(nint pCacheDrive, ulong v) =>
        Bindings.BSResourceICacheDriveOp.OnPacketWrite(Handle, pCacheDrive, v);

    /// <summary><c>RE::BSResource::ICacheDriveOp::OnValid(RE::BSResource::CacheDrive &amp;)</c></summary>
    public void OnValid(nint pCacheDrive) =>
        Bindings.BSResourceICacheDriveOp.OnValid(Handle, pCacheDrive);
}
