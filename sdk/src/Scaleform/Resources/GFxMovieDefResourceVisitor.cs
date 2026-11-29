namespace F4Forge.Scaleform.Resources;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>Scaleform::GFx::MovieDef::ResourceVisitor</c>.</summary>
public sealed class GFxMovieDefResourceVisitor : CommonLibObject
{
    internal GFxMovieDefResourceVisitor(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static GFxMovieDefResourceVisitor? FromHandle(nint address) => address == 0 ? null : new GFxMovieDefResourceVisitor(address);

    /// <summary><c>Scaleform::GFx::MovieDef::ResourceVisitor::Visit(Scaleform::GFx::MovieDef *, Scaleform::GFx::Resource *, Scaleform::GFx::ResourceId, const char *)</c></summary>
    public void Visit(GFxMovieDef? movieDef, GFxResource? resource, nint rid, nint exportName) =>
        Bindings.Scaleform.GFxMovieDefResourceVisitor.Visit(Handle, movieDef?.Handle ?? 0, resource?.Handle ?? 0, rid, exportName);
}
