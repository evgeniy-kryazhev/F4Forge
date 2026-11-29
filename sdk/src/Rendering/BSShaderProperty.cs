namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::BSShaderProperty</c>.</summary>
public sealed class BSShaderProperty : CommonLibObject
{
    internal BSShaderProperty(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSShaderProperty? FromHandle(nint address) => address == 0 ? null : new BSShaderProperty(address);

    /// <summary>Views the same native address as its primary NiShadeProperty base subobject.</summary>
    public NiShadeProperty AsNiShadeProperty() => ShareLifetime(new NiShadeProperty(Handle));

    /// <summary>Views the same native address as its primary NiProperty base subobject.</summary>
    public NiProperty AsNiProperty() => ShareLifetime(new NiProperty(Handle));

    /// <summary>Views the same native address as its primary NiObjectNET base subobject.</summary>
    public NiObjectNET AsNiObjectNET() => ShareLifetime(new NiObjectNET(Handle));

    /// <summary>Views the same native address as its primary NiObject base subobject.</summary>
    public NiObject AsNiObject() => ShareLifetime(new NiObject(Handle));

    /// <summary>Views the same native address as its primary NiRefObject base subobject.</summary>
    public NiRefObject AsNiRefObject() => ShareLifetime(new NiRefObject(Handle));

    /// <summary><c>RE::BSShaderProperty::AcceptsEffectData() const</c></summary>
    public bool AcceptsEffectData() =>
        Bindings.BSShaderProperty.AcceptsEffectData(Handle);

    /// <summary><c>RE::BSShaderProperty::CanMerge(const RE::BSShaderProperty*)</c></summary>
    public bool CanMerge(BSShaderProperty? prop) =>
        Bindings.BSShaderProperty.CanMerge(Handle, prop?.Handle ?? 0);

    /// <summary><c>RE::BSShaderProperty::ClarifyShader(RE::BSGeometry*, bool, bool)</c></summary>
    public BSShaderProperty? ClarifyShader(BSGeometry? arg0, bool arg1, bool arg2)
    {
        var result = Bindings.BSShaderProperty.ClarifyShader(Handle, arg0?.Handle ?? 0, arg1, arg2);
        return ShareLifetime(BSShaderProperty.FromHandle(result));
    }

    /// <summary><c>RE::BSShaderProperty::ClearUnusedMaterialValues()</c></summary>
    public void ClearUnusedMaterialValues() =>
        Bindings.BSShaderProperty.ClearUnusedMaterialValues(Handle);

    /// <summary><c>RE::BSShaderProperty::CreateVatsMaskRenderPass(RE::BSGeometry*)</c></summary>
    public nint CreateVatsMaskRenderPass(BSGeometry? arg0) =>
        Bindings.BSShaderProperty.CreateVatsMaskRenderPass(Handle, arg0?.Handle ?? 0);

    /// <summary><c>RE::BSShaderProperty::DetermineUtilityShaderDecl() const</c></summary>
    public uint DetermineUtilityShaderDecl() =>
        Bindings.BSShaderProperty.DetermineUtilityShaderDecl(Handle);

    /// <summary><c>RE::BSShaderProperty::DoClearRenderPasses()</c></summary>
    public void DoClearRenderPasses() =>
        Bindings.BSShaderProperty.DoClearRenderPasses(Handle);

    /// <summary><c>RE::BSShaderProperty::ForEachTexture(RE::BSShaderProperty::ForEachVisitor &amp;)</c></summary>
    public int ForEachTexture(nint arg0) =>
        Bindings.BSShaderProperty.ForEachTexture(Handle, arg0);

    /// <summary><c>RE::BSShaderProperty::GetBaseTexture() const</c></summary>
    public NiTexture? GetBaseTexture()
    {
        var result = Bindings.BSShaderProperty.GetBaseTexture(Handle);
        return ShareLifetime(NiTexture.FromHandle(result));
    }

    /// <summary><c>RE::BSShaderProperty::GetMaterialType() const</c></summary>
    public uint GetMaterialType() =>
        Bindings.BSShaderProperty.GetMaterialType(Handle);

    /// <summary><c>RE::BSShaderProperty::GetNumberofPasses(RE::BSGeometry*)</c></summary>
    public ushort GetNumberofPasses(BSGeometry? geom) =>
        Bindings.BSShaderProperty.GetNumberofPasses(Handle, geom?.Handle ?? 0);

    /// <summary><c>RE::BSShaderProperty::GetRenderDepthPass(RE::BSGeometry*)</c></summary>
    public nint GetRenderDepthPass(BSGeometry? arg0) =>
        Bindings.BSShaderProperty.GetRenderDepthPass(Handle, arg0?.Handle ?? 0);

    /// <summary><c>RE::BSShaderProperty::GetRenderPasses(RE::BSGeometry*, unsigned int, RE::BSShaderAccumulator*)</c></summary>
    public BSShaderPropertyRenderPassArray? GetRenderPasses(BSGeometry? geom, uint renderMode, BSShaderAccumulator? accumulator)
    {
        var result = Bindings.BSShaderProperty.GetRenderPasses(Handle, geom?.Handle ?? 0, renderMode, accumulator?.Handle ?? 0);
        return ShareLifetime(BSShaderPropertyRenderPassArray.FromHandle(result));
    }

    /// <summary><c>RE::BSShaderProperty::GetRenderPasses_LocalMap(RE::BSGeometry*, unsigned int, RE::BSShaderAccumulator*)</c></summary>
    public BSShaderPropertyRenderPassArray? GetRenderPassesLocalMap(BSGeometry? arg0, uint arg1, BSShaderAccumulator? arg2)
    {
        var result = Bindings.BSShaderProperty.GetRenderPassesLocalMap(Handle, arg0?.Handle ?? 0, arg1, arg2?.Handle ?? 0);
        return ShareLifetime(BSShaderPropertyRenderPassArray.FromHandle(result));
    }

    /// <summary><c>RE::BSShaderProperty::GetRenderPasses_ShadowMapOrMask(RE::BSGeometry*, unsigned int, RE::BSShaderAccumulator*)</c></summary>
    public BSShaderPropertyRenderPassArray? GetRenderPassesShadowMapOrMask(
        BSGeometry? arg0,
        uint arg1,
        BSShaderAccumulator? arg2)
    {
        var result = Bindings.BSShaderProperty.GetRenderPassesShadowMapOrMask(Handle, arg0?.Handle ?? 0, arg1, arg2?.Handle ?? 0);
        return ShareLifetime(BSShaderPropertyRenderPassArray.FromHandle(result));
    }

    /// <summary><c>RE::BSShaderProperty::GetRootName() const</c></summary>
    public DetailBSFixedStringOfCharAndFalse GetRootName()
    {
        var result = Bindings.BSShaderProperty.GetRootName(Handle);
        return ShareLifetime(new DetailBSFixedStringOfCharAndFalse(result));
    }

    /// <summary><c>RE::BSShaderProperty::GetWaterFogPassList(RE::BSGeometry*)</c></summary>
    public BSShaderPropertyRenderPassArray? GetWaterFogPassList(BSGeometry? arg0)
    {
        var result = Bindings.BSShaderProperty.GetWaterFogPassList(Handle, arg0?.Handle ?? 0);
        return ShareLifetime(BSShaderPropertyRenderPassArray.FromHandle(result));
    }

    /// <summary><c>RE::BSShaderProperty::PrecacheTextures()</c></summary>
    public void PrecacheTextures() =>
        Bindings.BSShaderProperty.PrecacheTextures(Handle);

    /// <summary><c>RE::BSShaderProperty::QMaterialAlpha() const</c></summary>
    public float QMaterialAlpha() =>
        Bindings.BSShaderProperty.QMaterialAlpha(Handle);

    /// <summary><c>RE::BSShaderProperty::QShader() const</c></summary>
    public int QShader() =>
        Bindings.BSShaderProperty.QShader(Handle);

    /// <summary><c>RE::BSShaderProperty::SetMaterial(RE::BSShaderMaterial*, bool)</c></summary>
    public void SetMaterial(BSShaderMaterial? material, bool unique) =>
        Bindings.BSShaderProperty.SetMaterial(Handle, material?.Handle ?? 0, unique);

    /// <summary><c>RE::BSShaderProperty::SetMaterialAlpha(float)</c></summary>
    public void SetMaterialAlpha(float arg0) =>
        Bindings.BSShaderProperty.SetMaterialAlpha(Handle, arg0);
}
