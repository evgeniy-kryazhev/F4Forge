namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::ImageSpaceEffectFullScreenBlur</c>.</summary>
public sealed class ImageSpaceEffectFullScreenBlur : CommonLibObject
{
    internal ImageSpaceEffectFullScreenBlur(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ImageSpaceEffectFullScreenBlur? FromHandle(nint address) => address == 0 ? null : new ImageSpaceEffectFullScreenBlur(address);

    /// <summary>Views the same native address as its primary ImageSpaceEffect base subobject.</summary>
    public ImageSpaceEffect AsImageSpaceEffect() => ShareLifetime(new ImageSpaceEffect(Handle));

    /// <summary><c>RE::ImageSpaceEffectFullScreenBlur::BorrowTextures(RE::ImageSpaceEffectParam*)</c></summary>
    public void BorrowTextures(nint param) =>
        Bindings.ImageSpaceEffectFullScreenBlur.BorrowTextures(Handle, param);

    /// <summary><c>RE::ImageSpaceEffectFullScreenBlur::GetDisable()</c></summary>
    public static nint GetDisable() =>
        Bindings.ImageSpaceEffectFullScreenBlur.GetDisable();

    /// <summary><c>RE::ImageSpaceEffectFullScreenBlur::IsActive()</c></summary>
    public bool IsActive() =>
        Bindings.ImageSpaceEffectFullScreenBlur.IsActive(Handle);

    /// <summary><c>RE::ImageSpaceEffectFullScreenBlur::Render(RE::BSTriShape*, RE::ImageSpaceEffectParam*)</c></summary>
    public void Render(BSTriShape? geometry, nint param) =>
        Bindings.ImageSpaceEffectFullScreenBlur.Render(Handle, geometry?.Handle ?? 0, param);

    /// <summary><c>RE::ImageSpaceEffectFullScreenBlur::ReturnTextures()</c></summary>
    public void ReturnTextures() =>
        Bindings.ImageSpaceEffectFullScreenBlur.ReturnTextures(Handle);

    /// <summary><c>RE::ImageSpaceEffectFullScreenBlur::Setup(RE::ImageSpaceManager*, RE::ImageSpaceEffectParam*)</c></summary>
    public void Setup(ImageSpaceManager? manager, nint param) =>
        Bindings.ImageSpaceEffectFullScreenBlur.Setup(Handle, manager?.Handle ?? 0, param);

    /// <summary><c>RE::ImageSpaceEffectFullScreenBlur::UpdateParams(RE::ImageSpaceEffectParam*)</c></summary>
    public bool UpdateParams(nint param) =>
        Bindings.ImageSpaceEffectFullScreenBlur.UpdateParams(Handle, param);
}
