namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::ImageSpaceEffectMotionBlur</c>.</summary>
public sealed class ImageSpaceEffectMotionBlur : CommonLibObject
{
    internal ImageSpaceEffectMotionBlur(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ImageSpaceEffectMotionBlur? FromHandle(nint address) => address == 0 ? null : new ImageSpaceEffectMotionBlur(address);

    /// <summary>Views the same native address as its primary ImageSpaceEffect base subobject.</summary>
    public ImageSpaceEffect AsImageSpaceEffect() => ShareLifetime(new ImageSpaceEffect(Handle));

    /// <summary><c>RE::ImageSpaceEffectMotionBlur::IsActive()</c></summary>
    public bool IsActive() =>
        Bindings.ImageSpaceEffectMotionBlur.IsActive(Handle);

    /// <summary><c>RE::ImageSpaceEffectMotionBlur::Setup(RE::ImageSpaceManager*, RE::ImageSpaceEffectParam*)</c></summary>
    public void Setup(ImageSpaceManager? manager, nint param) =>
        Bindings.ImageSpaceEffectMotionBlur.Setup(Handle, manager?.Handle ?? 0, param);

    /// <summary><c>RE::ImageSpaceEffectMotionBlur::UpdateParams(RE::ImageSpaceEffectParam*)</c></summary>
    public bool UpdateParams(nint param) =>
        Bindings.ImageSpaceEffectMotionBlur.UpdateParams(Handle, param);
}
