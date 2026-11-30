namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::ImageSpaceEffectPipboyScreen</c>.</summary>
public sealed class ImageSpaceEffectPipboyScreen : CommonLibObject
{
    internal ImageSpaceEffectPipboyScreen(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ImageSpaceEffectPipboyScreen? FromHandle(nint address) => address == 0 ? null : new ImageSpaceEffectPipboyScreen(address);

    /// <summary>Views the same native address as its primary ImageSpaceEffect base subobject.</summary>
    public ImageSpaceEffect AsImageSpaceEffect() => ShareLifetime(new ImageSpaceEffect(Handle));

    /// <summary><c>RE::ImageSpaceEffectPipboyScreen::GetPowerArmorPipboy()</c></summary>
    public static nint GetPowerArmorPipboy() =>
        Bindings.ImageSpaceEffectPipboyScreen.GetPowerArmorPipboy();

    /// <summary><c>RE::ImageSpaceEffectPipboyScreen::ReturnTextures()</c></summary>
    public void ReturnTextures() =>
        Bindings.ImageSpaceEffectPipboyScreen.ReturnTextures(Handle);

    /// <summary><c>RE::ImageSpaceEffectPipboyScreen::Setup(RE::ImageSpaceManager*, RE::ImageSpaceEffectParam*)</c></summary>
    public void Setup(ImageSpaceManager? manager, nint param) =>
        Bindings.ImageSpaceEffectPipboyScreen.Setup(Handle, manager?.Handle ?? 0, param);

    /// <summary><c>RE::ImageSpaceEffectPipboyScreen::UpdateParams(RE::ImageSpaceEffectParam*)</c></summary>
    public bool UpdateParams(nint param) =>
        Bindings.ImageSpaceEffectPipboyScreen.UpdateParams(Handle, param);
}
