namespace F4Forge.Scaleform.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>Scaleform::Render::ContextImpl::ContextCaptureNotify</c>.</summary>
public sealed class RenderContextImplContextCaptureNotify : CommonLibObject
{
    internal RenderContextImplContextCaptureNotify(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static RenderContextImplContextCaptureNotify? FromHandle(nint address) => address == 0 ? null : new RenderContextImplContextCaptureNotify(address);

    /// <summary><c>Scaleform::Render::ContextImpl::ContextCaptureNotify::OnCapture()</c></summary>
    public void OnCapture() =>
        Bindings.Scaleform.RenderContextImplContextCaptureNotify.OnCapture(Handle);

    /// <summary><c>Scaleform::Render::ContextImpl::ContextCaptureNotify::OnNextCapture(Scaleform::Render::ContextImpl::RenderNotify *)</c></summary>
    public void OnNextCapture(RenderContextImplRenderNotify? notify) =>
        Bindings.Scaleform.RenderContextImplContextCaptureNotify.OnNextCapture(Handle, notify?.Handle ?? 0);

    /// <summary><c>Scaleform::Render::ContextImpl::ContextCaptureNotify::OnShutdown(bool)</c></summary>
    public void OnShutdown(bool waitFlag) =>
        Bindings.Scaleform.RenderContextImplContextCaptureNotify.OnShutdown(Handle, waitFlag);
}
