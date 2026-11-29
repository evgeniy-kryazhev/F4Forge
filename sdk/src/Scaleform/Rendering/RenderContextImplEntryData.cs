namespace F4Forge.Scaleform.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>Scaleform::Render::ContextImpl::EntryData</c>.</summary>
public sealed class RenderContextImplEntryData : CommonLibObject
{
    internal RenderContextImplEntryData(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static RenderContextImplEntryData? FromHandle(nint address) => address == 0 ? null : new RenderContextImplEntryData(address);

    /// <summary><c>Scaleform::Render::ContextImpl::EntryData::ConstructCopy(Scaleform::Render::LinearHeap &amp;) const</c></summary>
    public RenderContextImplEntryData? ConstructCopy(nint heap) =>
        ShareLifetime(RenderContextImplEntryData.FromHandle(Bindings.Scaleform.RenderContextImplEntryData.ConstructCopy(Handle, heap)));

    /// <summary><c>Scaleform::Render::ContextImpl::EntryData::CopyTo(void *) const</c></summary>
    public void CopyTo(nint dest) =>
        Bindings.Scaleform.RenderContextImplEntryData.CopyTo(Handle, dest);

    /// <summary><c>Scaleform::Render::ContextImpl::EntryData::Destroy()</c></summary>
    public void Destroy() =>
        Bindings.Scaleform.RenderContextImplEntryData.Destroy(Handle);

    /// <summary><c>Scaleform::Render::ContextImpl::EntryData::PropagateUp(Scaleform::Render::ContextImpl::Entry *) const</c></summary>
    public bool PropagateUp(nint entry) =>
        Bindings.Scaleform.RenderContextImplEntryData.PropagateUp(Handle, entry);

    /// <summary><c>Scaleform::Render::ContextImpl::EntryData::ReleaseNodes() const</c></summary>
    public void ReleaseNodes() =>
        Bindings.Scaleform.RenderContextImplEntryData.ReleaseNodes(Handle);
}
