namespace F4Forge.Scaleform.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>Scaleform::Render::ContextImpl::RenderNotify</c>.</summary>
public sealed class RenderContextImplRenderNotify : CommonLibObject
{
    internal RenderContextImplRenderNotify(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static RenderContextImplRenderNotify? FromHandle(nint address) => address == 0 ? null : new RenderContextImplRenderNotify(address);

    /// <summary><c>Scaleform::Render::ContextImpl::RenderNotify::ContextReleased(Scaleform::Render::ContextImpl::Context *)</c></summary>
    public void ContextReleased(nint context) =>
        Bindings.Scaleform.RenderContextImplRenderNotify.ContextReleased(Handle, context);

    /// <summary><c>Scaleform::Render::ContextImpl::RenderNotify::EntryChanges(Scaleform::Render::ContextImpl::Context &amp;, Scaleform::Render::PagedItemBuffer&lt;Scaleform::Render::ContextImpl::EntryChange, 63&gt; &amp;, bool)</c></summary>
    public void EntryChanges(nint arg0, nint arg1, bool forceUpdateImages) =>
        Bindings.Scaleform.RenderContextImplRenderNotify.EntryChanges(Handle, arg0, arg1, forceUpdateImages);

    /// <summary><c>Scaleform::Render::ContextImpl::RenderNotify::EntryDestroy(Scaleform::Render::ContextImpl::Entry *)</c></summary>
    public void EntryDestroy(nint arg0) =>
        Bindings.Scaleform.RenderContextImplRenderNotify.EntryDestroy(Handle, arg0);

    /// <summary><c>Scaleform::Render::ContextImpl::RenderNotify::EntryFlush(Scaleform::Render::ContextImpl::Entry *)</c></summary>
    public void EntryFlush(nint arg0) =>
        Bindings.Scaleform.RenderContextImplRenderNotify.EntryFlush(Handle, arg0);

    /// <summary><c>Scaleform::Render::ContextImpl::RenderNotify::NewCapture(Scaleform::Render::ContextImpl::Context *, bool)</c></summary>
    public void NewCapture(nint context, bool hasChanges) =>
        Bindings.Scaleform.RenderContextImplRenderNotify.NewCapture(Handle, context, hasChanges);

    /// <summary><c>Scaleform::Render::ContextImpl::RenderNotify::ServiceQueues()</c></summary>
    public void ServiceQueues() =>
        Bindings.Scaleform.RenderContextImplRenderNotify.ServiceQueues(Handle);
}
