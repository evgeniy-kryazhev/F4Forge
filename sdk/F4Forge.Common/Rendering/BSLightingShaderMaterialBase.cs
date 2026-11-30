namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Memory;

/// <summary>Typed view of <c>RE::BSLightingShaderMaterialBase</c>.</summary>
public sealed class BSLightingShaderMaterialBase : CommonLibObject
{
    internal BSLightingShaderMaterialBase(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSLightingShaderMaterialBase? FromHandle(nint address) => address == 0 ? null : new BSLightingShaderMaterialBase(address);

    /// <summary>Views the same native address as its primary BSShaderMaterial base subobject.</summary>
    public BSShaderMaterial AsBSShaderMaterial() => ShareLifetime(new BSShaderMaterial(Handle));

    /// <summary>Views the same native address as its primary BSIntrusiveRefCounted base subobject.</summary>
    public BSIntrusiveRefCounted AsBSIntrusiveRefCounted() => ShareLifetime(new BSIntrusiveRefCounted(Handle));

    /// <summary><c>RE::BSLightingShaderMaterialBase::ClearTextures()</c></summary>
    public void ClearTextures() =>
        Bindings.BSLightingShaderMaterialBase.ClearTextures(Handle);

    /// <summary><c>RE::BSLightingShaderMaterialBase::DoReceiveValuesFromRootMaterial(const RE::BSShaderData&amp;)</c></summary>
    public void DoReceiveValuesFromRootMaterial(nint rootData) =>
        Bindings.BSLightingShaderMaterialBase.DoReceiveValuesFromRootMaterial(Handle, rootData);

    /// <summary><c>RE::BSLightingShaderMaterialBase::GetTextures(RE::NiTexture **, unsigned int)</c></summary>
    public uint GetTextures(nint textures, uint arraySize) =>
        Bindings.BSLightingShaderMaterialBase.GetTextures(Handle, textures, arraySize);

    /// <summary><c>RE::BSLightingShaderMaterialBase::IsLightingShaderMaterialEnvmap()</c></summary>
    public nint IsLightingShaderMaterialEnvmap() =>
        Bindings.BSLightingShaderMaterialBase.IsLightingShaderMaterialEnvmap(Handle);

    /// <summary><c>RE::BSLightingShaderMaterialBase::LoadBinary(RE::NiStream*)</c></summary>
    public void LoadBinary(NiStream? stream) =>
        Bindings.BSLightingShaderMaterialBase.LoadBinary(Handle, stream?.Handle ?? 0);

    /// <summary><c>RE::BSLightingShaderMaterialBase::OnLoadTextureSet(const RE::BSTextureSet*)</c></summary>
    public void OnLoadTextureSet(BSTextureSet? textureSet) =>
        Bindings.BSLightingShaderMaterialBase.OnLoadTextureSetOverloade6d94faa5a9958f5(Handle, textureSet?.Handle ?? 0);

    /// <summary><c>RE::BSLightingShaderMaterialBase::OnLoadTextureSet(const RE::BSTextureSet*, void *)</c></summary>
    public void OnLoadTextureSet(BSTextureSet? textureSet, nint inHandles) =>
        Bindings.BSLightingShaderMaterialBase.OnLoadTextureSetOverload6574afcb6a79c8c1(Handle, textureSet?.Handle ?? 0, inHandles);

    /// <summary><c>RE::BSLightingShaderMaterialBase::OnLoadTextureSet1(const RE::BSTextureSet*, void *)</c></summary>
    public void OnLoadTextureSet1(BSTextureSet? textureSet, nint inHandles) =>
        Bindings.BSLightingShaderMaterialBase.OnLoadTextureSet1(Handle, textureSet?.Handle ?? 0, inHandles);

    /// <summary><c>RE::BSLightingShaderMaterialBase::OnLoadTextureSet2(const RE::BSTextureSet*)</c></summary>
    public void OnLoadTextureSet2(BSTextureSet? textureSet) =>
        Bindings.BSLightingShaderMaterialBase.OnLoadTextureSet2(Handle, textureSet?.Handle ?? 0);

    /// <summary><c>RE::BSLightingShaderMaterialBase::OnPrefetchTextures(void *, const RE::BSTextureSet*)</c></summary>
    public void OnPrefetchTextures(nint outHandles, BSTextureSet? textureSet) =>
        Bindings.BSLightingShaderMaterialBase.OnPrefetchTextures(Handle, outHandles, textureSet?.Handle ?? 0);

    /// <summary><c>RE::BSLightingShaderMaterialBase::SaveBinary(RE::NiStream*)</c></summary>
    public void SaveBinary(NiStream? stream) =>
        Bindings.BSLightingShaderMaterialBase.SaveBinary(Handle, stream?.Handle ?? 0);
}
