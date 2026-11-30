namespace F4Forge.Scaleform.Resources;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Scaleform.Memory;
using F4Forge.Scaleform.Movies;
using F4Forge.Scaleform.Rendering;

/// <summary>Borrowed view of <c>Scaleform::GFx::MovieDef</c>.</summary>
public sealed class GFxMovieDef : CommonLibObject
{
    internal GFxMovieDef(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static GFxMovieDef? FromHandle(nint address) => address == 0 ? null : new GFxMovieDef(address);

    /// <summary><c>Scaleform::GFx::MovieDef::CreateInstance(Scaleform::GFx::MemoryContext *, bool, Scaleform::GFx::ActionControl *, Scaleform::Render::ThreadCommandQueue *)</c></summary>
    public GFxMovie? CreateInstanceWithMemoryContext(nint memContext, bool initFirstFrame, GFxActionControl? actionControl, RenderThreadCommandQueue? queue) =>
        ShareLifetime(GFxMovie.FromHandle(Bindings.Scaleform.GFxMovieDef.CreateInstanceOverloadeb14bd321ab80daa(Handle, memContext, initFirstFrame, actionControl?.Handle ?? 0, queue?.Handle ?? 0)));

    /// <summary><c>Scaleform::GFx::MovieDef::CreateInstance(bool, unsigned long long, Scaleform::GFx::ActionControl *, Scaleform::Render::ThreadCommandQueue *)</c></summary>
    public GFxMovie? CreateInstance(bool initFirstFrame, ulong memoryArena, GFxActionControl? actionControl, RenderThreadCommandQueue? queue) =>
        ShareLifetime(GFxMovie.FromHandle(Bindings.Scaleform.GFxMovieDef.CreateInstanceOverload8efcb24a006d4b3a(Handle, initFirstFrame, memoryArena, actionControl?.Handle ?? 0, queue?.Handle ?? 0)));

    /// <summary><c>Scaleform::GFx::MovieDef::CreateInstance(const Scaleform::GFx::MemoryParams &amp;, bool, Scaleform::GFx::ActionControl *, Scaleform::Render::ThreadCommandQueue *)</c></summary>
    public GFxMovie? CreateInstanceWithMemoryParams(nint memParams, bool initFirstFrame, GFxActionControl? actionControl, RenderThreadCommandQueue? queue) =>
        ShareLifetime(GFxMovie.FromHandle(Bindings.Scaleform.GFxMovieDef.CreateInstanceOverload70dd6ceaafc70112(Handle, memParams, initFirstFrame, actionControl?.Handle ?? 0, queue?.Handle ?? 0)));

    /// <summary><c>Scaleform::GFx::MovieDef::CreateMemoryContext(const char *, const Scaleform::GFx::MemoryParams &amp;, bool)</c></summary>
    public nint CreateMemoryContext(nint heapName, nint memParams, bool debugHeap) =>
        Bindings.Scaleform.GFxMovieDef.CreateMemoryContext(Handle, heapName, memParams, debugHeap);

    /// <summary><c>Scaleform::GFx::MovieDef::GetBindDataHeap() const</c></summary>
    public MemoryHeap? GetBindDataHeap() =>
        ShareLifetime(MemoryHeap.FromHandle(Bindings.Scaleform.GFxMovieDef.GetBindDataHeap(Handle)));

    /// <summary><c>Scaleform::GFx::MovieDef::GetExporterInfo() const</c></summary>
    public nint GetExporterInfo() =>
        Bindings.Scaleform.GFxMovieDef.GetExporterInfo(Handle);

    /// <summary><c>Scaleform::GFx::MovieDef::GetFileAttributes() const</c></summary>
    public NativeEnums.Scaleform__GFx__MovieDef__FileAttrFlags GetFileAttributes() =>
        (NativeEnums.Scaleform__GFx__MovieDef__FileAttrFlags)Bindings.Scaleform.GFxMovieDef.GetFileAttributes(Handle);

    /// <summary><c>Scaleform::GFx::MovieDef::GetFileURL() const</c></summary>
    public nint GetFileURL() =>
        Bindings.Scaleform.GFxMovieDef.GetFileURL(Handle);

    /// <summary><c>Scaleform::GFx::MovieDef::GetFrameCount() const</c></summary>
    public uint GetFrameCount() =>
        Bindings.Scaleform.GFxMovieDef.GetFrameCount(Handle);

    /// <summary><c>Scaleform::GFx::MovieDef::GetFrameRate() const</c></summary>
    public float GetFrameRate() =>
        Bindings.Scaleform.GFxMovieDef.GetFrameRate(Handle);

    /// <summary><c>Scaleform::GFx::MovieDef::GetFrameRect() const</c></summary>
    /// <returns>An owned native value. Dispose it after use.</returns>
    public NativeValue GetFrameRect() =>
        Bindings.Scaleform.GFxMovieDef.GetFrameRect(Handle);

    /// <summary><c>Scaleform::GFx::MovieDef::GetHeight() const</c></summary>
    public float GetHeight() =>
        Bindings.Scaleform.GFxMovieDef.GetHeight(Handle);

    /// <summary><c>Scaleform::GFx::MovieDef::GetImageHeap() const</c></summary>
    public MemoryHeap? GetImageHeap() =>
        ShareLifetime(MemoryHeap.FromHandle(Bindings.Scaleform.GFxMovieDef.GetImageHeap(Handle)));

    /// <summary><c>Scaleform::GFx::MovieDef::GetLoadDataHeap() const</c></summary>
    public MemoryHeap? GetLoadDataHeap() =>
        ShareLifetime(MemoryHeap.FromHandle(Bindings.Scaleform.GFxMovieDef.GetLoadDataHeap(Handle)));

    /// <summary><c>Scaleform::GFx::MovieDef::GetLoadingFrame() const</c></summary>
    public uint GetLoadingFrame() =>
        Bindings.Scaleform.GFxMovieDef.GetLoadingFrame(Handle);

    /// <summary><c>Scaleform::GFx::MovieDef::GetMetadata(char *, unsigned int) const</c></summary>
    public uint GetMetadata(nint buff, uint buffSize) =>
        Bindings.Scaleform.GFxMovieDef.GetMetadata(Handle, buff, buffSize);

    /// <summary><c>Scaleform::GFx::MovieDef::GetMovieDataResource() const</c></summary>
    public GFxResource? GetMovieDataResource() =>
        ShareLifetime(GFxResource.FromHandle(Bindings.Scaleform.GFxMovieDef.GetMovieDataResource(Handle)));

    /// <summary><c>Scaleform::GFx::MovieDef::GetResource(const char *) const</c></summary>
    public GFxResource? GetResource(nint exportName) =>
        ShareLifetime(GFxResource.FromHandle(Bindings.Scaleform.GFxMovieDef.GetResource(Handle, exportName)));

    /// <summary><c>Scaleform::GFx::MovieDef::GetSWFFlags() const</c></summary>
    public uint GetSWFFlags() =>
        Bindings.Scaleform.GFxMovieDef.GetSWFFlags(Handle);

    /// <summary><c>Scaleform::GFx::MovieDef::GetVersion() const</c></summary>
    public uint GetVersion() =>
        Bindings.Scaleform.GFxMovieDef.GetVersion(Handle);

    /// <summary><c>Scaleform::GFx::MovieDef::GetWidth() const</c></summary>
    public float GetWidth() =>
        Bindings.Scaleform.GFxMovieDef.GetWidth(Handle);

    /// <summary><c>Scaleform::GFx::MovieDef::VisitImportedMovies(Scaleform::GFx::MovieDef::ImportVisitor *)</c></summary>
    public void VisitImportedMovies(GFxMovieDefImportVisitor? visitor) =>
        Bindings.Scaleform.GFxMovieDef.VisitImportedMovies(Handle, visitor?.Handle ?? 0);

    /// <summary><c>Scaleform::GFx::MovieDef::VisitResources(Scaleform::GFx::MovieDef::ResourceVisitor *, Scaleform::GFx::MovieDef::VisitResourceMask)</c></summary>
    public void VisitResources(GFxMovieDefResourceVisitor? visitor, NativeEnums.Scaleform__GFx__MovieDef__VisitResourceMask visitMask) =>
        Bindings.Scaleform.GFxMovieDef.VisitResources(Handle, visitor?.Handle ?? 0, (uint)visitMask);

    /// <summary><c>Scaleform::GFx::MovieDef::WaitForFrame(unsigned int) const</c></summary>
    public void WaitForFrame(uint frame) =>
        Bindings.Scaleform.GFxMovieDef.WaitForFrame(Handle, frame);

    /// <summary><c>Scaleform::GFx::MovieDef::WaitForLoadFinish(bool) const</c></summary>
    public void WaitForLoadFinish(bool cancel) =>
        Bindings.Scaleform.GFxMovieDef.WaitForLoadFinish(Handle, cancel);
}
