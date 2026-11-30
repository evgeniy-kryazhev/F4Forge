namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::ImageSpaceEffectHDR</c>.</summary>
public sealed class ImageSpaceEffectHDR : CommonLibObject
{
    internal ImageSpaceEffectHDR(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ImageSpaceEffectHDR? FromHandle(nint address) => address == 0 ? null : new ImageSpaceEffectHDR(address);

    /// <summary>Views the same native address as its primary ImageSpaceEffect base subobject.</summary>
    public ImageSpaceEffect AsImageSpaceEffect() => ShareLifetime(new ImageSpaceEffect(Handle));

    /// <summary><c>RE::ImageSpaceEffectHDR::GetUsePipboyScreenMask()</c></summary>
    public static nint GetUsePipboyScreenMask() =>
        Bindings.ImageSpaceEffectHDR.GetUsePipboyScreenMask();

    /// <summary><c>RE::ImageSpaceEffectHDR::Render(RE::BSTriShape*, RE::ImageSpaceEffectParam*)</c></summary>
    public void Render(BSTriShape? geometry, nint param) =>
        Bindings.ImageSpaceEffectHDR.Render(Handle, geometry?.Handle ?? 0, param);

    /// <summary><c>RE::ImageSpaceEffectHDR::Setup(RE::ImageSpaceManager*, RE::ImageSpaceEffectParam*)</c></summary>
    public void Setup(ImageSpaceManager? manager, nint param) =>
        Bindings.ImageSpaceEffectHDR.Setup(Handle, manager?.Handle ?? 0, param);

    /// <summary><c>RE::ImageSpaceEffectHDR::Shutdown()</c></summary>
    public void Shutdown() =>
        Bindings.ImageSpaceEffectHDR.Shutdown(Handle);

    /// <summary><c>RE::ImageSpaceEffectHDR::UpdateParams(RE::ImageSpaceEffectParam*)</c></summary>
    public bool UpdateParams(nint param) =>
        Bindings.ImageSpaceEffectHDR.UpdateParams(Handle, param);
}
