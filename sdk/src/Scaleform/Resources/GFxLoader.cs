namespace F4Forge.Scaleform.Resources;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>Scaleform::GFx::Loader</c>.</summary>
public sealed class GFxLoader : CommonLibObject
{
    internal GFxLoader(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static GFxLoader? FromHandle(nint address) => address == 0 ? null : new GFxLoader(address);

    /// <summary><c>Scaleform::GFx::Loader::CheckTagLoader(int) const</c></summary>
    public bool CheckTagLoader(int tagType) =>
        Bindings.Scaleform.GFxLoader.CheckTagLoader(Handle, tagType);

    /// <summary><c>Scaleform::GFx::Loader::CreateMovie(const char *, REX::TEnumSet&lt;Scaleform::GFx::Loader::LoadConstants, unsigned int&gt;, unsigned long long)</c></summary>
    public GFxMovieDef? CreateMovie(nint filename, nint loadConstants, ulong memoryArena) =>
        ShareLifetime(GFxMovieDef.FromHandle(Bindings.Scaleform.GFxLoader.CreateMovie(Handle, filename, loadConstants, memoryArena)));
}
