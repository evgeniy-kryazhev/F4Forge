namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Geometry;
using F4Forge.Rendering;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::Interface3D::Renderer</c>.</summary>
public sealed class Interface3DRenderer : CommonLibObject
{
    internal Interface3DRenderer(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static Interface3DRenderer? FromHandle(nint address) => address == 0 ? null : new Interface3DRenderer(address);

    /// <summary><c>RE::Interface3D::Renderer::Create(const RE::detail::BSFixedString&lt;char, false&gt; &amp;, RE::UI_DEPTH_PRIORITY, float, bool)</c></summary>
    public static Interface3DRenderer? Create(
        DetailBSFixedStringOfCharAndFalse name,
        int depth,
        float fov,
        bool alwaysRenderWhenEnabled)
    {
        ArgumentNullException.ThrowIfNull(name);

        var result = Bindings.Interface3DRenderer.Create(name.Handle, depth, fov, alwaysRenderWhenEnabled);
        return Interface3DRenderer.FromHandle(result);
    }

    /// <summary><c>RE::Interface3D::Renderer::Disable()</c></summary>
    public void Disable() =>
        Bindings.Interface3DRenderer.Disable(Handle);

    /// <summary><c>RE::Interface3D::Renderer::DisableAll(bool)</c></summary>
    public static void DisableAll(bool disableAll) =>
        Bindings.Interface3DRenderer.DisableAll(disableAll);

    /// <summary><c>RE::Interface3D::Renderer::Enable(bool)</c></summary>
    public void Enable(bool unhideGeometries) =>
        Bindings.Interface3DRenderer.Enable(Handle, unhideGeometries);

    /// <summary><c>RE::Interface3D::Renderer::GetByName(const RE::detail::BSFixedString&lt;char, false&gt; &amp;)</c></summary>
    public static Interface3DRenderer? GetByName(DetailBSFixedStringOfCharAndFalse name)
    {
        ArgumentNullException.ThrowIfNull(name);

        var result = Bindings.Interface3DRenderer.GetByName(name.Handle);
        return Interface3DRenderer.FromHandle(result);
    }

    /// <summary><c>RE::Interface3D::Renderer::MainScreen_AddPointLight(RE::NiPoint3, RE::NiColor, float, float)</c></summary>
    public void MainScreenAddPointLight(NiPoint3 translation, NiColor diffuse, float radius, float dimmerVal)
    {
        ArgumentNullException.ThrowIfNull(translation);
        ArgumentNullException.ThrowIfNull(diffuse);

        Bindings.Interface3DRenderer.MainScreenAddPointLight(Handle, translation.Handle, diffuse.Handle, radius, dimmerVal);
    }

    /// <summary><c>RE::Interface3D::Renderer::MainScreen_AddSpotLight(RE::NiPoint3, RE::NiPoint3, RE::NiAVObject*, float, RE::NiColor, float, float, bool)</c></summary>
    public void MainScreenAddSpotLight(
        NiPoint3 translation,
        NiPoint3 lookAtPosition,
        NiAVObject? lookAtObject,
        float fov,
        NiColor diffuse,
        float radius,
        float dimmerVal,
        bool castShadows)
    {
        ArgumentNullException.ThrowIfNull(translation);
        ArgumentNullException.ThrowIfNull(lookAtPosition);
        ArgumentNullException.ThrowIfNull(diffuse);

        Bindings.Interface3DRenderer.MainScreenAddSpotLight(
            Handle,
            translation.Handle,
            lookAtPosition.Handle,
            lookAtObject?.Handle ?? 0,
            fov,
            diffuse.Handle,
            radius,
            dimmerVal,
            castShadows);
    }

    /// <summary><c>RE::Interface3D::Renderer::MainScreen_ClearLights()</c></summary>
    public void MainScreenClearLights() =>
        Bindings.Interface3DRenderer.MainScreenClearLights(Handle);

    /// <summary><c>RE::Interface3D::Renderer::MainScreen_EnableAO(bool)</c></summary>
    public void MainScreenEnableAO(bool @value) =>
        Bindings.Interface3DRenderer.MainScreenEnableAO(Handle, @value);

    /// <summary><c>RE::Interface3D::Renderer::MainScreen_EnableScreenAttached3DMasking(const char *, const char *)</c></summary>
    public void MainScreenEnableScreenAttached3DMasking(nint maskedGeomName, nint maskedMaterialName) =>
        Bindings.Interface3DRenderer.MainScreenEnableScreenAttached3DMasking(Handle, maskedGeomName, maskedMaterialName);

    /// <summary><c>RE::Interface3D::Renderer::MainScreen_RegisterGeometryRequiringFullViewport(RE::NiAVObject*)</c></summary>
    public void MainScreenRegisterGeometryRequiringFullViewport(NiAVObject? geometry) =>
        Bindings.Interface3DRenderer.MainScreenRegisterGeometryRequiringFullViewport(Handle, geometry?.Handle ?? 0);

    /// <summary><c>RE::Interface3D::Renderer::MainScreen_SetBackgroundMode(RE::Interface3D::BackgroundMode)</c></summary>
    public void MainScreenSetBackgroundMode(int mode) =>
        Bindings.Interface3DRenderer.MainScreenSetBackgroundMode(Handle, mode);

    /// <summary><c>RE::Interface3D::Renderer::MainScreen_SetClearDepthStencil(bool)</c></summary>
    public void MainScreenSetClearDepthStencil(bool clear) =>
        Bindings.Interface3DRenderer.MainScreenSetClearDepthStencil(Handle, clear);

    /// <summary><c>RE::Interface3D::Renderer::MainScreen_SetHideScreenWhenDisabled(bool)</c></summary>
    public void MainScreenSetHideScreenWhenDisabled(bool @value) =>
        Bindings.Interface3DRenderer.MainScreenSetHideScreenWhenDisabled(Handle, @value);

    /// <summary><c>RE::Interface3D::Renderer::MainScreen_SetMenuBlendMode(RE::Interface3D::OffscreenMenuBlendMode)</c></summary>
    public void MainScreenSetMenuBlendMode(int mode) =>
        Bindings.Interface3DRenderer.MainScreenSetMenuBlendMode(Handle, mode);

    /// <summary><c>RE::Interface3D::Renderer::MainScreen_SetMenuIntensity(float, float)</c></summary>
    public void MainScreenSetMenuIntensity(float diffuse, float emit) =>
        Bindings.Interface3DRenderer.MainScreenSetMenuIntensity(Handle, diffuse, emit);

    /// <summary><c>RE::Interface3D::Renderer::MainScreen_SetOpacityAlpha(float)</c></summary>
    public void MainScreenSetOpacityAlpha(float opacityAlpha) =>
        Bindings.Interface3DRenderer.MainScreenSetOpacityAlpha(Handle, opacityAlpha);

    /// <summary><c>RE::Interface3D::Renderer::MainScreen_SetPostAA(bool)</c></summary>
    public void MainScreenSetPostAA(bool @value) =>
        Bindings.Interface3DRenderer.MainScreenSetPostAA(Handle, @value);

    /// <summary><c>RE::Interface3D::Renderer::MainScreen_SetScreenAttached3D(RE::NiAVObject*)</c></summary>
    public void MainScreenSetScreenAttached3D(NiAVObject? root3D) =>
        Bindings.Interface3DRenderer.MainScreenSetScreenAttached3D(Handle, root3D?.Handle ?? 0);

    /// <summary><c>RE::Interface3D::Renderer::MainScreen_SetUseDeferredRenderer(bool)</c></summary>
    public void MainScreenSetUseDeferredRenderer(bool @value) =>
        Bindings.Interface3DRenderer.MainScreenSetUseDeferredRenderer(Handle, @value);

    /// <summary><c>RE::Interface3D::Renderer::MainScreen_SetWorldAttached3D(RE::NiAVObject*)</c></summary>
    public void MainScreenSetWorldAttached3D(NiAVObject? root3D) =>
        Bindings.Interface3DRenderer.MainScreenSetWorldAttached3D(Handle, root3D?.Handle ?? 0);

    /// <summary><c>RE::Interface3D::Renderer::MainScreen_SetWorldAttachedMenuIntensity(float, float)</c></summary>
    public void MainScreenSetWorldAttachedMenuIntensity(float diffuse, float emit) =>
        Bindings.Interface3DRenderer.MainScreenSetWorldAttachedMenuIntensity(Handle, diffuse, emit);

    /// <summary><c>RE::Interface3D::Renderer::Offscreen_AddLight(RE::NiPoint3, RE::NiColor, RE::NiColor, float)</c></summary>
    public void OffscreenAddLight(NiPoint3 translation, NiColor diffuse, NiColor specular, float dimmerVal)
    {
        ArgumentNullException.ThrowIfNull(translation);
        ArgumentNullException.ThrowIfNull(diffuse);
        ArgumentNullException.ThrowIfNull(specular);

        Bindings.Interface3DRenderer.OffscreenAddLight(Handle, translation.Handle, diffuse.Handle, specular.Handle, dimmerVal);
    }

    /// <summary><c>RE::Interface3D::Renderer::Offscreen_Clear3D()</c></summary>
    public void OffscreenClear3D() =>
        Bindings.Interface3DRenderer.OffscreenClear3D(Handle);

    /// <summary><c>RE::Interface3D::Renderer::Offscreen_ClearLights()</c></summary>
    public void OffscreenClearLights() =>
        Bindings.Interface3DRenderer.OffscreenClearLights(Handle);

    /// <summary><c>RE::Interface3D::Renderer::Offscreen_Enable3D(bool)</c></summary>
    public void OffscreenEnable3D(bool @value) =>
        Bindings.Interface3DRenderer.OffscreenEnable3D(Handle, @value);

    /// <summary><c>RE::Interface3D::Renderer::Offscreen_GetRenderTargetHeight()</c></summary>
    public uint OffscreenGetRenderTargetHeight() =>
        Bindings.Interface3DRenderer.OffscreenGetRenderTargetHeight(Handle);

    /// <summary><c>RE::Interface3D::Renderer::Offscreen_GetRenderTargetWidth()</c></summary>
    public uint OffscreenGetRenderTargetWidth() =>
        Bindings.Interface3DRenderer.OffscreenGetRenderTargetWidth(Handle);

    /// <summary><c>RE::Interface3D::Renderer::Offscreen_Set3D(RE::NiAVObject*)</c></summary>
    public void OffscreenSet3D(NiAVObject? a3D) =>
        Bindings.Interface3DRenderer.OffscreenSet3D(Handle, a3D?.Handle ?? 0);

    /// <summary><c>RE::Interface3D::Renderer::Offscreen_SetBackgroundColor(const RE::NiColorA&amp;)</c></summary>
    public void OffscreenSetBackgroundColor(NiColorA color)
    {
        ArgumentNullException.ThrowIfNull(color);

        Bindings.Interface3DRenderer.OffscreenSetBackgroundColor(Handle, color.Handle);
    }

    /// <summary><c>RE::Interface3D::Renderer::Offscreen_SetClearDepthStencil(bool)</c></summary>
    public void OffscreenSetClearDepthStencil(bool clear) =>
        Bindings.Interface3DRenderer.OffscreenSetClearDepthStencil(Handle, clear);

    /// <summary><c>RE::Interface3D::Renderer::Offscreen_SetClearRenderTarget(bool)</c></summary>
    public void OffscreenSetClearRenderTarget(bool clear) =>
        Bindings.Interface3DRenderer.OffscreenSetClearRenderTarget(Handle, clear);

    /// <summary><c>RE::Interface3D::Renderer::Offscreen_SetDebugMode(bool, bool, unsigned int)</c></summary>
    public void OffscreenSetDebugMode(bool on, bool small, uint target) =>
        Bindings.Interface3DRenderer.OffscreenSetDebugMode(Handle, on, small, target);

    /// <summary><c>RE::Interface3D::Renderer::Offscreen_SetDirectionalLight(float, float, RE::NiColor, float)</c></summary>
    public void OffscreenSetDirectionalLight(float xyPlaneAngle, float zAngle, NiColor diffuse, float dimmerVal)
    {
        ArgumentNullException.ThrowIfNull(diffuse);

        Bindings.Interface3DRenderer.OffscreenSetDirectionalLight(Handle, xyPlaneAngle, zAngle, diffuse.Handle, dimmerVal);
    }

    /// <summary><c>RE::Interface3D::Renderer::Offscreen_SetDisplayMode(RE::Interface3D::ScreenMode, const char *, const char *)</c></summary>
    public void OffscreenSetDisplayMode(int mode, nint screenGeomName, nint screenMaterialName) =>
        Bindings.Interface3DRenderer.OffscreenSetDisplayMode(Handle, mode, screenGeomName, screenMaterialName);

    /// <summary><c>RE::Interface3D::Renderer::Offscreen_SetPostEffect(RE::Interface3D::PostEffect)</c></summary>
    public void OffscreenSetPostEffect(int effect) =>
        Bindings.Interface3DRenderer.OffscreenSetPostEffect(Handle, effect);

    /// <summary><c>RE::Interface3D::Renderer::Offscreen_SetRenderTargetSize(RE::Interface3D::OffscreenMenuSize)</c></summary>
    public void OffscreenSetRenderTargetSize(int size) =>
        Bindings.Interface3DRenderer.OffscreenSetRenderTargetSize(Handle, size);

    /// <summary><c>RE::Interface3D::Renderer::Offscreen_SetUseLongRangeCamera(bool)</c></summary>
    public void OffscreenSetUseLongRangeCamera(bool use) =>
        Bindings.Interface3DRenderer.OffscreenSetUseLongRangeCamera(Handle, use);

    /// <summary><c>RE::Interface3D::Renderer::Release()</c></summary>
    public void Release() =>
        Bindings.Interface3DRenderer.Release(Handle);

    /// <summary><c>RE::Interface3D::Renderer::SetViewport(Scaleform::GFx::Movie &amp;, const RE::NiRect&lt;float&gt; &amp;)</c></summary>
    public void SetViewport(nint ui, NiRectOfFloat renderArea)
    {
        ArgumentNullException.ThrowIfNull(renderArea);

        Bindings.Interface3DRenderer.SetViewport(Handle, ui, renderArea.Handle);
    }
}
