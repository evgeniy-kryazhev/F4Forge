namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::ImageSpaceEffectTemporalAA</c>.</summary>
public sealed class ImageSpaceEffectTemporalAA : CommonLibObject
{
    internal ImageSpaceEffectTemporalAA(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ImageSpaceEffectTemporalAA? FromHandle(nint address) => address == 0 ? null : new ImageSpaceEffectTemporalAA(address);

    /// <summary>Views the same native address as its primary ImageSpaceEffect base subobject.</summary>
    public ImageSpaceEffect AsImageSpaceEffect() => ShareLifetime(new ImageSpaceEffect(Handle));

    /// <summary><c>RE::ImageSpaceEffectTemporalAA::GetMaskS()</c></summary>
    public static nint GetMaskS() =>
        Bindings.ImageSpaceEffectTemporalAA.GetMaskS();

    /// <summary><c>RE::ImageSpaceEffectTemporalAA::IsActive()</c></summary>
    public bool IsActive() =>
        Bindings.ImageSpaceEffectTemporalAA.IsActive(Handle);

    /// <summary><c>RE::ImageSpaceEffectTemporalAA::Render(RE::BSTriShape*, RE::ImageSpaceEffectParam*)</c></summary>
    public void Render(BSTriShape? geometry, nint param) =>
        Bindings.ImageSpaceEffectTemporalAA.Render(Handle, geometry?.Handle ?? 0, param);

    /// <summary><c>RE::ImageSpaceEffectTemporalAA::Setup(RE::ImageSpaceManager*, RE::ImageSpaceEffectParam*)</c></summary>
    public void Setup(ImageSpaceManager? manager, nint param) =>
        Bindings.ImageSpaceEffectTemporalAA.Setup(Handle, manager?.Handle ?? 0, param);

    /// <summary><c>RE::ImageSpaceEffectTemporalAA::UpdateParams(RE::ImageSpaceEffectParam*)</c></summary>
    public bool UpdateParams(nint param) =>
        Bindings.ImageSpaceEffectTemporalAA.UpdateParams(Handle, param);
}
