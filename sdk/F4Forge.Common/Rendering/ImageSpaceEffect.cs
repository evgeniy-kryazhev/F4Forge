namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::ImageSpaceEffect</c>.</summary>
public sealed class ImageSpaceEffect : CommonLibObject
{
    internal ImageSpaceEffect(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ImageSpaceEffect? FromHandle(nint address) => address == 0 ? null : new ImageSpaceEffect(address);

    /// <summary><c>RE::ImageSpaceEffect::BorrowTextures(RE::ImageSpaceEffectParam*)</c></summary>
    public void BorrowTextures(nint param) =>
        Bindings.ImageSpaceEffect.BorrowTextures(Handle, param);

    /// <summary><c>RE::ImageSpaceEffect::Dispatch(RE::ImageSpaceEffectParam*, bool, unsigned int, RE::ImageSpaceEffect::EffectDesc *)</c></summary>
    public void Dispatch(nint param, bool useAsyncPipe, uint effect, nint effectDesc) =>
        Bindings.ImageSpaceEffect.Dispatch(Handle, param, useAsyncPipe, effect, effectDesc);

    /// <summary><c>RE::ImageSpaceEffect::IsActive()</c></summary>
    public bool IsActive() =>
        Bindings.ImageSpaceEffect.IsActive(Handle);

    /// <summary><c>RE::ImageSpaceEffect::Render(RE::BSTriShape*, RE::ImageSpaceEffectParam*)</c></summary>
    public void Render(BSTriShape? geometry, nint param) =>
        Bindings.ImageSpaceEffect.Render(Handle, geometry?.Handle ?? 0, param);

    /// <summary><c>RE::ImageSpaceEffect::RestoreRenderStates(RE::ImageSpaceEffectParam*)</c></summary>
    public bool RestoreRenderStates(nint param) =>
        Bindings.ImageSpaceEffect.RestoreRenderStates(Handle, param);

    /// <summary><c>RE::ImageSpaceEffect::ReturnTextures()</c></summary>
    public void ReturnTextures() =>
        Bindings.ImageSpaceEffect.ReturnTextures(Handle);

    /// <summary><c>RE::ImageSpaceEffect::SetRenderStates(RE::ImageSpaceEffectParam*)</c></summary>
    public bool SetRenderStates(nint param) =>
        Bindings.ImageSpaceEffect.SetRenderStates(Handle, param);

    /// <summary><c>RE::ImageSpaceEffect::Setup(RE::ImageSpaceManager*, RE::ImageSpaceEffectParam*)</c></summary>
    public void Setup(ImageSpaceManager? manager, nint param) =>
        Bindings.ImageSpaceEffect.Setup(Handle, manager?.Handle ?? 0, param);

    /// <summary><c>RE::ImageSpaceEffect::Shutdown()</c></summary>
    public void Shutdown() =>
        Bindings.ImageSpaceEffect.Shutdown(Handle);

    /// <summary><c>RE::ImageSpaceEffect::UpdateComputeShaderParam(unsigned int)</c></summary>
    public void UpdateComputeShaderParam(uint effect) =>
        Bindings.ImageSpaceEffect.UpdateComputeShaderParam(Handle, effect);

    /// <summary><c>RE::ImageSpaceEffect::UpdateParams(RE::ImageSpaceEffectParam*)</c></summary>
    public bool UpdateParams(nint param) =>
        Bindings.ImageSpaceEffect.UpdateParams(Handle, param);
}
