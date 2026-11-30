namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::ImageSpaceEffectGetHit</c>.</summary>
public sealed class ImageSpaceEffectGetHit : CommonLibObject
{
    internal ImageSpaceEffectGetHit(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ImageSpaceEffectGetHit? FromHandle(nint address) => address == 0 ? null : new ImageSpaceEffectGetHit(address);

    /// <summary>Views the same native address as its primary ImageSpaceEffect base subobject.</summary>
    public ImageSpaceEffect AsImageSpaceEffect() => ShareLifetime(new ImageSpaceEffect(Handle));

    /// <summary><c>RE::ImageSpaceEffectGetHit::BorrowTextures(RE::ImageSpaceEffectParam*)</c></summary>
    public void BorrowTextures(nint param) =>
        Bindings.ImageSpaceEffectGetHit.BorrowTextures(Handle, param);

    /// <summary><c>RE::ImageSpaceEffectGetHit::GetDisable()</c></summary>
    public static nint GetDisable() =>
        Bindings.ImageSpaceEffectGetHit.GetDisable();

    /// <summary><c>RE::ImageSpaceEffectGetHit::IsActive()</c></summary>
    public bool IsActive() =>
        Bindings.ImageSpaceEffectGetHit.IsActive(Handle);

    /// <summary><c>RE::ImageSpaceEffectGetHit::Render(RE::BSTriShape*, RE::ImageSpaceEffectParam*)</c></summary>
    public void Render(BSTriShape? geometry, nint param) =>
        Bindings.ImageSpaceEffectGetHit.Render(Handle, geometry?.Handle ?? 0, param);

    /// <summary><c>RE::ImageSpaceEffectGetHit::ReturnTextures()</c></summary>
    public void ReturnTextures() =>
        Bindings.ImageSpaceEffectGetHit.ReturnTextures(Handle);

    /// <summary><c>RE::ImageSpaceEffectGetHit::Setup(RE::ImageSpaceManager*, RE::ImageSpaceEffectParam*)</c></summary>
    public void Setup(ImageSpaceManager? manager, nint param) =>
        Bindings.ImageSpaceEffectGetHit.Setup(Handle, manager?.Handle ?? 0, param);

    /// <summary><c>RE::ImageSpaceEffectGetHit::UpdateParams(RE::ImageSpaceEffectParam*)</c></summary>
    public bool UpdateParams(nint param) =>
        Bindings.ImageSpaceEffectGetHit.UpdateParams(Handle, param);
}
