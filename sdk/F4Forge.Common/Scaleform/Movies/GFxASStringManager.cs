namespace F4Forge.Scaleform.Movies;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>Scaleform::GFx::ASStringManager</c>.</summary>
public sealed class GFxASStringManager : CommonLibObject
{
    internal GFxASStringManager(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static GFxASStringManager? FromHandle(nint address) => address == 0 ? null : new GFxASStringManager(address);

    /// <summary><c>Scaleform::GFx::ASStringManager::CreateStringNode(const char *)</c></summary>
    public nint CreateStringNode(nint str) =>
        Bindings.Scaleform.GFxASStringManager.CreateStringNode(Handle, str);
}
