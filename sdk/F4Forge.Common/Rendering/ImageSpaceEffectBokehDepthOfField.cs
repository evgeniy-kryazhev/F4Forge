namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::ImageSpaceEffectBokehDepthOfField</c>.</summary>
public sealed class ImageSpaceEffectBokehDepthOfField : CommonLibObject
{
    internal ImageSpaceEffectBokehDepthOfField(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ImageSpaceEffectBokehDepthOfField? FromHandle(nint address) => address == 0 ? null : new ImageSpaceEffectBokehDepthOfField(address);

    /// <summary><c>RE::ImageSpaceEffectBokehDepthOfField::IsActive()</c></summary>
    public bool IsActive() =>
        Bindings.ImageSpaceEffectBokehDepthOfField.IsActive(Handle);

    /// <summary><c>RE::ImageSpaceEffectBokehDepthOfField::Render(RE::BSTriShape*, RE::ImageSpaceEffectParam*)</c></summary>
    public void Render(BSTriShape? geometry, nint param) =>
        Bindings.ImageSpaceEffectBokehDepthOfField.Render(Handle, geometry?.Handle ?? 0, param);

    /// <summary><c>RE::ImageSpaceEffectBokehDepthOfField::Setup(RE::ImageSpaceManager*, RE::ImageSpaceEffectParam*)</c></summary>
    public void Setup(ImageSpaceManager? manager, nint param) =>
        Bindings.ImageSpaceEffectBokehDepthOfField.Setup(Handle, manager?.Handle ?? 0, param);
}
