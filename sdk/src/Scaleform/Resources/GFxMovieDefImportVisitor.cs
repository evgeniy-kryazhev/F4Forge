namespace F4Forge.Scaleform.Resources;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>Scaleform::GFx::MovieDef::ImportVisitor</c>.</summary>
public sealed class GFxMovieDefImportVisitor : CommonLibObject
{
    internal GFxMovieDefImportVisitor(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static GFxMovieDefImportVisitor? FromHandle(nint address) => address == 0 ? null : new GFxMovieDefImportVisitor(address);

    /// <summary><c>Scaleform::GFx::MovieDef::ImportVisitor::Visit(Scaleform::GFx::MovieDef *, Scaleform::GFx::MovieDef *, const char *)</c></summary>
    public void Visit(GFxMovieDef? parentDef, GFxMovieDef? importDef, nint importedMovieFilename) =>
        Bindings.Scaleform.GFxMovieDefImportVisitor.Visit(Handle, parentDef?.Handle ?? 0, importDef?.Handle ?? 0, importedMovieFilename);
}
