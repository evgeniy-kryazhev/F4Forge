namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Geometry;
using F4Forge.Rendering;

/// <summary>Typed view of <c>RE::BSGFxShaderFXTarget</c>.</summary>
public sealed class BSGFxShaderFXTarget : CommonLibObject
{
    internal BSGFxShaderFXTarget(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSGFxShaderFXTarget? FromHandle(nint address) => address == 0 ? null : new BSGFxShaderFXTarget(address);

    /// <summary>Views the same native address as its primary BSGFxDisplayObject base subobject.</summary>
    public BSGFxDisplayObject AsBSGFxDisplayObject() => ShareLifetime(new BSGFxDisplayObject(Handle));

    /// <summary>Views the same native address as its primary BSGFxObject base subobject.</summary>
    public BSGFxObject AsBSGFxObject() => ShareLifetime(new BSGFxObject(Handle));

    /// <summary><c>RE::BSGFxShaderFXTarget::AppendShaderFXInfos(RE::BSTArray&lt;RE::UIShaderFXInfo, RE::BSTArrayHeapAllocator&gt; &amp;, RE::BSTArray&lt;RE::UIShaderFXInfo, RE::BSTArrayHeapAllocator&gt; &amp;)</c></summary>
    public void AppendShaderFXInfos(nint colorFXInfo, nint backgroundFXInfo) =>
        Bindings.BSGFxShaderFXTarget.AppendShaderFXInfos(Handle, colorFXInfo, backgroundFXInfo);

    /// <summary><c>RE::BSGFxShaderFXTarget::BSGFxShaderFXTarget(const Scaleform::GFx::Movie &amp;, const char *)</c></summary>
    public static OwnedValue<BSGFxShaderFXTarget> CreateOverload7adb24f46d5f7c1a(nint parentMovie, nint pathToObject)
    {
        var result = Bindings.BSGFxShaderFXTarget.CreateOverloadc87b616a30bc1aa0(parentMovie, pathToObject);
        return OwnedValue<BSGFxShaderFXTarget>.Create(result, static address => new BSGFxShaderFXTarget(address));
    }

    /// <summary><c>RE::BSGFxShaderFXTarget::BSGFxShaderFXTarget(const Scaleform::GFx::Value &amp;)</c></summary>
    public static OwnedValue<BSGFxShaderFXTarget> Create(nint flashObject)
    {
        var result = Bindings.BSGFxShaderFXTarget.CreateOverloade92f3bb714fa828a(flashObject);
        return OwnedValue<BSGFxShaderFXTarget>.Create(result, static address => new BSGFxShaderFXTarget(address));
    }

    /// <summary><c>RE::BSGFxShaderFXTarget::BSGFxShaderFXTarget(const Scaleform::GFx::Value &amp;, const char *)</c></summary>
    public static OwnedValue<BSGFxShaderFXTarget> CreateOverload94a23a48b6d906c9(nint flashObject, nint relativePathToMember)
    {
        var result = Bindings.BSGFxShaderFXTarget.CreateOverloadf18ab0fa31b99ddf(flashObject, relativePathToMember);
        return OwnedValue<BSGFxShaderFXTarget>.Create(result, static address => new BSGFxShaderFXTarget(address));
    }

    /// <summary><c>RE::BSGFxShaderFXTarget::CreateAndSetFiltersToColor(const RE::NiColor&amp;, float)</c></summary>
    public void CreateAndSetFiltersToColor(NiColor color, float brightness)
    {
        ArgumentNullException.ThrowIfNull(color);

        Bindings.BSGFxShaderFXTarget.CreateAndSetFiltersToColorOverloadd12acb853bc3c9dd(Handle, color.Handle, brightness);
    }

    /// <summary><c>RE::BSGFxShaderFXTarget::CreateAndSetFiltersToColor(unsigned char, unsigned char, unsigned char, float)</c></summary>
    public void CreateAndSetFiltersToColor(byte r, byte g, byte b, float brightness) =>
        Bindings.BSGFxShaderFXTarget.CreateAndSetFiltersToColorOverload81f2f45d28587794(Handle, r, g, b, brightness);

    /// <summary><c>RE::BSGFxShaderFXTarget::CreateAndSetFiltersToHUD(RE::HUDColorTypes, float)</c></summary>
    public void CreateAndSetFiltersToHUD(int colorType, float scale) =>
        Bindings.BSGFxShaderFXTarget.CreateAndSetFiltersToHUD(Handle, colorType, scale);

    /// <summary><c>RE::BSGFxShaderFXTarget::EnableShadedBackground(RE::HUDColorTypes, float)</c></summary>
    public void EnableShadedBackground(int colorType, float scale) =>
        Bindings.BSGFxShaderFXTarget.EnableShadedBackground(Handle, colorType, scale);

    /// <summary><c>RE::BSGFxShaderFXTarget::ProcessEvent(const RE::ApplyColorUpdateEvent&amp;, RE::BSTEventSource&lt;RE::ApplyColorUpdateEvent&gt; *)</c></summary>
    public int ProcessEvent(ApplyColorUpdateEvent @event, nint source)
    {
        ArgumentNullException.ThrowIfNull(@event);

        return Bindings.BSGFxShaderFXTarget.ProcessEvent(Handle, @event.Handle, source);
    }

    /// <summary><c>RE::BSGFxShaderFXTarget::SetToHUDColor(bool)</c></summary>
    public void SetToHUDColor(bool useWarningColor) =>
        Bindings.BSGFxShaderFXTarget.SetToHUDColor(Handle, useWarningColor);
}
