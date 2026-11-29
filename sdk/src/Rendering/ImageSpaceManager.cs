namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::ImageSpaceManager</c>.</summary>
public sealed class ImageSpaceManager : CommonLibObject
{
    internal ImageSpaceManager(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ImageSpaceManager? FromHandle(nint address) => address == 0 ? null : new ImageSpaceManager(address);

    /// <summary><c>RE::ImageSpaceManager::GetSingleton()</c></summary>
    public static ImageSpaceManager? GetSingleton()
    {
        var result = Bindings.ImageSpaceManager.GetSingleton();
        return ImageSpaceManager.FromHandle(result);
    }
}
