namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::ImageSpaceEffectRadialBlur</c>.</summary>
public sealed class ImageSpaceEffectRadialBlur : CommonLibObject
{
    internal ImageSpaceEffectRadialBlur(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ImageSpaceEffectRadialBlur? FromHandle(nint address) => address == 0 ? null : new ImageSpaceEffectRadialBlur(address);

    /// <summary>Views the same native address as its primary ImageSpaceEffect base subobject.</summary>
    public ImageSpaceEffect AsImageSpaceEffect() => ShareLifetime(new ImageSpaceEffect(Handle));

    /// <summary><c>RE::ImageSpaceEffectRadialBlur::GetDisable()</c></summary>
    public static nint GetDisable() =>
        Bindings.ImageSpaceEffectRadialBlur.GetDisable();

    /// <summary><c>RE::ImageSpaceEffectRadialBlur::IsActive()</c></summary>
    public bool IsActive() =>
        Bindings.ImageSpaceEffectRadialBlur.IsActive(Handle);

    /// <summary><c>RE::ImageSpaceEffectRadialBlur::Setup(RE::ImageSpaceManager*, RE::ImageSpaceEffectParam*)</c></summary>
    public void Setup(ImageSpaceManager? manager, nint param) =>
        Bindings.ImageSpaceEffectRadialBlur.Setup(Handle, manager?.Handle ?? 0, param);

    /// <summary><c>RE::ImageSpaceEffectRadialBlur::UpdateParams(RE::ImageSpaceEffectParam*)</c></summary>
    public bool UpdateParams(nint param) =>
        Bindings.ImageSpaceEffectRadialBlur.UpdateParams(Handle, param);
}
