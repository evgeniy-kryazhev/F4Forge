namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::ImageSpaceEffectDepthOfField</c>.</summary>
public sealed class ImageSpaceEffectDepthOfField : CommonLibObject
{
    internal ImageSpaceEffectDepthOfField(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ImageSpaceEffectDepthOfField? FromHandle(nint address) => address == 0 ? null : new ImageSpaceEffectDepthOfField(address);

    /// <summary><c>RE::ImageSpaceEffectDepthOfField::BorrowTextures(RE::ImageSpaceEffectParam*)</c></summary>
    public void BorrowTextures(nint param) =>
        Bindings.ImageSpaceEffectDepthOfField.BorrowTextures(Handle, param);

    /// <summary><c>RE::ImageSpaceEffectDepthOfField::IsActive()</c></summary>
    public bool IsActive() =>
        Bindings.ImageSpaceEffectDepthOfField.IsActive(Handle);

    /// <summary><c>RE::ImageSpaceEffectDepthOfField::ReturnTextures()</c></summary>
    public void ReturnTextures() =>
        Bindings.ImageSpaceEffectDepthOfField.ReturnTextures(Handle);

    /// <summary><c>RE::ImageSpaceEffectDepthOfField::Setup(RE::ImageSpaceManager*, RE::ImageSpaceEffectParam*)</c></summary>
    public void Setup(ImageSpaceManager? manager, nint param) =>
        Bindings.ImageSpaceEffectDepthOfField.Setup(Handle, manager?.Handle ?? 0, param);

    /// <summary><c>RE::ImageSpaceEffectDepthOfField::UpdateParams(RE::ImageSpaceEffectParam*)</c></summary>
    public bool UpdateParams(nint param) =>
        Bindings.ImageSpaceEffectDepthOfField.UpdateParams(Handle, param);
}
