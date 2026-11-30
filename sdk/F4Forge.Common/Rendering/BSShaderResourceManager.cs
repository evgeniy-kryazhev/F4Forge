namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Geometry;

/// <summary>Typed view of <c>RE::BSShaderResourceManager</c>.</summary>
public sealed class BSShaderResourceManager : CommonLibObject
{
    internal BSShaderResourceManager(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSShaderResourceManager? FromHandle(nint address) => address == 0 ? null : new BSShaderResourceManager(address);

    /// <summary><c>RE::BSShaderResourceManager::ApplyMaterials(RE::NiAVObject*)</c></summary>
    public void ApplyMaterials(NiAVObject? root) =>
        Bindings.BSShaderResourceManager.ApplyMaterials(Handle, root?.Handle ?? 0);

    /// <summary><c>RE::BSShaderResourceManager::ConvertBSTriShapeToBSDynamicTriShape(RE::NiNode*, RE::NiDefaultAVObjectPalette*)</c></summary>
    public void ConvertBSTriShapeToBSDynamicTriShape(NiNode? root, nint objectPalette) =>
        Bindings.BSShaderResourceManager.ConvertBSTriShapeToBSDynamicTriShape(Handle, root?.Handle ?? 0, objectPalette);

    /// <summary><c>RE::BSShaderResourceManager::CreateDefaultEffectShaderProperty(bool, bool)</c></summary>
    public NiShadeProperty? CreateDefaultEffectShaderProperty(bool vertexColors, bool skinned)
    {
        var result = Bindings.BSShaderResourceManager.CreateDefaultEffectShaderProperty(Handle, vertexColors, skinned);
        return ShareLifetime(NiShadeProperty.FromHandle(result));
    }

    /// <summary><c>RE::BSShaderResourceManager::CreateDynamicLineShape(RE::NiStream*, unsigned long long, unsigned int, unsigned int)</c></summary>
    public nint CreateDynamicLineShape(NiStream? arg0, ulong arg1, uint arg2, uint arg3) =>
        Bindings.BSShaderResourceManager.CreateDynamicLineShapeOverload514e5628af404bbf(Handle, arg0?.Handle ?? 0, arg1, arg2, arg3);

    /// <summary><c>RE::BSShaderResourceManager::CreateDynamicLineShape(unsigned int, unsigned int, unsigned int, RE::NiPoint3*, RE::NiPoint2*, RE::NiColorA*, unsigned short *)</c></summary>
    public nint CreateDynamicLineShape(
        uint arg0,
        uint arg1,
        uint arg2,
        NiPoint3? arg3,
        NiPoint2? arg4,
        NiColorA? arg5,
        nint arg6) =>
        Bindings.BSShaderResourceManager.CreateDynamicLineShapeOverloadd67968cee9b236b2(
            Handle,
            arg0,
            arg1,
            arg2,
            arg3?.Handle ?? 0,
            arg4?.Handle ?? 0,
            arg5?.Handle ?? 0,
            arg6);

    /// <summary><c>RE::BSShaderResourceManager::CreateDynamicLineShape(unsigned int, unsigned int, unsigned short *, unsigned int, RE::NiPoint3*, RE::NiPoint2*, RE::NiColorA*, RE::NiPoint3*, RE::NiPoint3*, RE::NiPoint3*, RE::NiColorA*, RE::NiColorA*, unsigned char *, RE::NiColorA*, RE::NiColorA*, float *)</c></summary>
    public nint CreateDynamicLineShape(
        uint arg0,
        uint arg1,
        nint arg2,
        uint arg3,
        NiPoint3? arg4,
        NiPoint2? arg5,
        NiColorA? arg6,
        NiPoint3? arg7,
        NiPoint3? arg8,
        NiPoint3? arg9,
        NiColorA? arg10,
        NiColorA? arg11,
        nint arg12,
        NiColorA? arg13,
        NiColorA? arg14,
        nint arg15) =>
        Bindings.BSShaderResourceManager.CreateDynamicLineShapeOverload1732461f2652eee8(
            Handle,
            arg0,
            arg1,
            arg2,
            arg3,
            arg4?.Handle ?? 0,
            arg5?.Handle ?? 0,
            arg6?.Handle ?? 0,
            arg7?.Handle ?? 0,
            arg8?.Handle ?? 0,
            arg9?.Handle ?? 0,
            arg10?.Handle ?? 0,
            arg11?.Handle ?? 0,
            arg12,
            arg13?.Handle ?? 0,
            arg14?.Handle ?? 0,
            arg15);

    /// <summary><c>RE::BSShaderResourceManager::CreateDynamicTriShape(unsigned int, unsigned int, unsigned int, RE::NiPoint3*, RE::NiPoint2*, RE::NiColorA*, unsigned short *)</c></summary>
    public nint CreateDynamicTriShape(
        uint arg0,
        uint arg1,
        uint arg2,
        NiPoint3? arg3,
        NiPoint2? arg4,
        NiColorA? arg5,
        nint arg6) =>
        Bindings.BSShaderResourceManager.CreateDynamicTriShapeOverload28372abf5299ffbb(
            Handle,
            arg0,
            arg1,
            arg2,
            arg3?.Handle ?? 0,
            arg4?.Handle ?? 0,
            arg5?.Handle ?? 0,
            arg6);

    /// <summary><c>RE::BSShaderResourceManager::CreateDynamicTriShape(unsigned int, unsigned int, unsigned short *, unsigned int, RE::NiPoint3*, RE::NiPoint2*, RE::NiColorA*, RE::NiPoint3*, RE::NiPoint3*, RE::NiPoint3*, RE::NiColorA*, RE::NiColorA*, unsigned char *, RE::NiColorA*, RE::NiColorA*, float *)</c></summary>
    public nint CreateDynamicTriShape(
        uint dynamicFlags,
        uint numTriangles,
        nint indices,
        uint numVertices,
        NiPoint3? positions,
        NiPoint2? texCoords0,
        NiColorA? texCoords1,
        NiPoint3? normals,
        NiPoint3? binormals,
        NiPoint3? tangents,
        NiColorA? colors,
        NiColorA? skinBoneWeights,
        nint skinBoneIndices,
        NiColorA? landscapeData1,
        NiColorA? landscapeData2,
        nint eyeData) =>
        Bindings.BSShaderResourceManager.CreateDynamicTriShapeOverload5e6d59671175a993(
            Handle,
            dynamicFlags,
            numTriangles,
            indices,
            numVertices,
            positions?.Handle ?? 0,
            texCoords0?.Handle ?? 0,
            texCoords1?.Handle ?? 0,
            normals?.Handle ?? 0,
            binormals?.Handle ?? 0,
            tangents?.Handle ?? 0,
            colors?.Handle ?? 0,
            skinBoneWeights?.Handle ?? 0,
            skinBoneIndices,
            landscapeData1?.Handle ?? 0,
            landscapeData2?.Handle ?? 0,
            eyeData);

    /// <summary><c>RE::BSShaderResourceManager::CreateLineShape(unsigned int, unsigned short *, unsigned int, RE::NiPoint3*, RE::NiPoint2*, RE::NiColorA*, RE::NiPoint3*, RE::NiPoint3*, RE::NiPoint3*, RE::NiColorA*, RE::NiColorA*, unsigned char *, RE::NiColorA*, RE::NiColorA*, float *)</c></summary>
    public nint CreateLineShape(
        uint numLines,
        nint indices,
        uint numVertices,
        NiPoint3? positions,
        NiPoint2? texCoords0,
        NiColorA? texCoords1,
        NiPoint3? normals,
        NiPoint3? binormals,
        NiPoint3? tangents,
        NiColorA? colors,
        NiColorA? skinBoneWeights,
        nint skinBoneIndices,
        NiColorA? landscapeData1,
        NiColorA? landscapeData2,
        nint eyeData) =>
        Bindings.BSShaderResourceManager.CreateLineShape(
            Handle,
            numLines,
            indices,
            numVertices,
            positions?.Handle ?? 0,
            texCoords0?.Handle ?? 0,
            texCoords1?.Handle ?? 0,
            normals?.Handle ?? 0,
            binormals?.Handle ?? 0,
            tangents?.Handle ?? 0,
            colors?.Handle ?? 0,
            skinBoneWeights?.Handle ?? 0,
            skinBoneIndices,
            landscapeData1?.Handle ?? 0,
            landscapeData2?.Handle ?? 0,
            eyeData);

    /// <summary><c>RE::BSShaderResourceManager::CreateMeshLODTriShape(RE::BSTriShape*, unsigned int *, unsigned int)</c></summary>
    public nint CreateMeshLODTriShape(BSTriShape? arg0, nint arg1, uint arg2) =>
        Bindings.BSShaderResourceManager.CreateMeshLODTriShapeOverload5c2c6b5f7b803996(Handle, arg0?.Handle ?? 0, arg1, arg2);

    /// <summary><c>RE::BSShaderResourceManager::CreateMeshLODTriShape(unsigned int *, unsigned int, unsigned long long, unsigned int, unsigned int, void *)</c></summary>
    public nint CreateMeshLODTriShapeOverload2f0b7d542fccba1(nint arg0, uint arg1, ulong arg2, uint arg3, uint arg4, nint arg5) =>
        Bindings.BSShaderResourceManager.CreateMeshLODTriShapeOverload1ef0f9f0228f6acf(Handle, arg0, arg1, arg2, arg3, arg4, arg5);

    /// <summary><c>RE::BSShaderResourceManager::CreateParticleShape()</c></summary>
    public nint CreateParticleShape() =>
        Bindings.BSShaderResourceManager.CreateParticleShape(Handle);

    /// <summary><c>RE::BSShaderResourceManager::CreateStreamingTexture(RE::NiTexture*, const void *, void *)</c></summary>
    public void CreateStreamingTexture(NiTexture? texture, nint userDataIn, nint userDataOut) =>
        Bindings.BSShaderResourceManager.CreateStreamingTexture(Handle, texture?.Handle ?? 0, userDataIn, userDataOut);

    /// <summary><c>RE::BSShaderResourceManager::CreateStreamingTextureArraySlice(RE::NiTexture*, const void *, void *, unsigned int)</c></summary>
    public bool CreateStreamingTextureArraySlice(NiTexture? texture, nint userDataIn, nint userDataOut, uint slice) =>
        Bindings.BSShaderResourceManager.CreateStreamingTextureArraySlice(Handle, texture?.Handle ?? 0, userDataIn, userDataOut, slice);

    /// <summary><c>RE::BSShaderResourceManager::CreateSubIndexTriShape(unsigned int, unsigned int, unsigned short *, unsigned int, RE::NiPoint3*, RE::NiPoint2*, RE::NiColorA*, RE::NiPoint3*, RE::NiPoint3*, RE::NiPoint3*, RE::NiColorA*, RE::NiColorA*, unsigned char *, RE::NiColorA*, RE::NiColorA*, float *)</c></summary>
    public nint CreateSubIndexTriShape(
        uint numTriangles,
        uint numSegments,
        nint indices,
        uint numVertices,
        NiPoint3? positions,
        NiPoint2? texCoords0,
        NiColorA? texCoords1,
        NiPoint3? normals,
        NiPoint3? binormals,
        NiPoint3? tangents,
        NiColorA? colors,
        NiColorA? skinBoneWeights,
        nint skinBoneIndices,
        NiColorA? landscapeData1,
        NiColorA? landscapeData2,
        nint eyeData) =>
        Bindings.BSShaderResourceManager.CreateSubIndexTriShape(
            Handle,
            numTriangles,
            numSegments,
            indices,
            numVertices,
            positions?.Handle ?? 0,
            texCoords0?.Handle ?? 0,
            texCoords1?.Handle ?? 0,
            normals?.Handle ?? 0,
            binormals?.Handle ?? 0,
            tangents?.Handle ?? 0,
            colors?.Handle ?? 0,
            skinBoneWeights?.Handle ?? 0,
            skinBoneIndices,
            landscapeData1?.Handle ?? 0,
            landscapeData2?.Handle ?? 0,
            eyeData);

    /// <summary><c>RE::BSShaderResourceManager::CreateTangentSpace(unsigned int, unsigned short *, unsigned int, RE::NiPoint3*, RE::NiPoint2*, RE::NiPoint3*, RE::NiPoint3*, RE::NiPoint3*)</c></summary>
    public void CreateTangentSpace(
        uint arg0,
        nint arg1,
        uint arg2,
        NiPoint3? arg3,
        NiPoint2? arg4,
        NiPoint3? arg5,
        NiPoint3? arg6,
        NiPoint3? arg7) =>
        Bindings.BSShaderResourceManager.CreateTangentSpace(
            Handle,
            arg0,
            arg1,
            arg2,
            arg3?.Handle ?? 0,
            arg4?.Handle ?? 0,
            arg5?.Handle ?? 0,
            arg6?.Handle ?? 0,
            arg7?.Handle ?? 0);

    /// <summary><c>RE::BSShaderResourceManager::CreateTriShape(RE::NiStream*, unsigned long long, unsigned int, unsigned int, char **)</c></summary>
    public nint CreateTriShape(NiStream? stream, ulong vertexDesc, uint vertexCount, uint indexCount, nint dynamicData) =>
        Bindings.BSShaderResourceManager.CreateTriShapeOverloadf10c32c707eb8b3d(
            Handle,
            stream?.Handle ?? 0,
            vertexDesc,
            vertexCount,
            indexCount,
            dynamicData);

    /// <summary><c>RE::BSShaderResourceManager::CreateTriShape(unsigned int, unsigned int, RE::NiPoint3*, RE::NiPoint2*, RE::NiColorA*, unsigned short *)</c></summary>
    public BSTriShape? CreateTriShape(
        uint numTriangles,
        uint numVertices,
        NiPoint3? positions,
        NiPoint2? texCoords,
        NiColorA? colors,
        nint indices)
    {
        var result = Bindings.BSShaderResourceManager.CreateTriShapeOverload46ec24a91b918ae2(
            Handle,
            numTriangles,
            numVertices,
            positions?.Handle ?? 0,
            texCoords?.Handle ?? 0,
            colors?.Handle ?? 0,
            indices);
        return ShareLifetime(BSTriShape.FromHandle(result));
    }

    /// <summary><c>RE::BSShaderResourceManager::CreateTriShape(unsigned int, unsigned short *, unsigned int, RE::NiPoint3*, RE::NiPoint2*, RE::NiColorA*, RE::NiPoint3*, RE::NiPoint3*, RE::NiPoint3*, RE::NiColorA*, RE::NiColorA*, unsigned char *, RE::NiColorA*, RE::NiColorA*, float *, bool)</c></summary>
    public BSTriShape? CreateTriShape(
        uint numTriangles,
        nint indices,
        uint numVertices,
        NiPoint3? positions,
        NiPoint2? texCoords0,
        NiColorA? texCoords1,
        NiPoint3? normals,
        NiPoint3? binormals,
        NiPoint3? tangents,
        NiColorA? colors,
        NiColorA? skinBoneWeights,
        nint skinBoneIndices,
        NiColorA? landscapeData1,
        NiColorA? landscapeData2,
        nint eyeData,
        bool generatePositionData)
    {
        var result = Bindings.BSShaderResourceManager.CreateTriShapeOverloadc876470530f5cecc(
            Handle,
            numTriangles,
            indices,
            numVertices,
            positions?.Handle ?? 0,
            texCoords0?.Handle ?? 0,
            texCoords1?.Handle ?? 0,
            normals?.Handle ?? 0,
            binormals?.Handle ?? 0,
            tangents?.Handle ?? 0,
            colors?.Handle ?? 0,
            skinBoneWeights?.Handle ?? 0,
            skinBoneIndices,
            landscapeData1?.Handle ?? 0,
            landscapeData2?.Handle ?? 0,
            eyeData,
            generatePositionData);
        return ShareLifetime(BSTriShape.FromHandle(result));
    }

    /// <summary><c>RE::BSShaderResourceManager::CreateTriShapeRendererData(void *, unsigned long long, unsigned short *, unsigned int)</c></summary>
    public nint CreateTriShapeRendererData(nint vertexBuffer, ulong vertexDesc, nint indices, uint indexCount) =>
        Bindings.BSShaderResourceManager.CreateTriShapeRendererData(Handle, vertexBuffer, vertexDesc, indices, indexCount);

    /// <summary><c>RE::BSShaderResourceManager::CreateVertexBuffer(unsigned int *, void *, unsigned int, unsigned long long)</c></summary>
    public nint CreateVertexBuffer(nint dataSize, nint data, uint stride, ulong arg3) =>
        Bindings.BSShaderResourceManager.CreateVertexBuffer(Handle, dataSize, data, stride, arg3);

    /// <summary><c>RE::BSShaderResourceManager::DecRefDynamicLines(void *)</c></summary>
    public void DecRefDynamicLines(nint rendererData) =>
        Bindings.BSShaderResourceManager.DecRefDynamicLines(Handle, rendererData);

    /// <summary><c>RE::BSShaderResourceManager::DecRefDynamicTriShape(void *)</c></summary>
    public void DecRefDynamicTriShape(nint rendererData) =>
        Bindings.BSShaderResourceManager.DecRefDynamicTriShape(Handle, rendererData);

    /// <summary><c>RE::BSShaderResourceManager::DecRefLines(void *)</c></summary>
    public void DecRefLines(nint rendererData) =>
        Bindings.BSShaderResourceManager.DecRefLines(Handle, rendererData);

    /// <summary><c>RE::BSShaderResourceManager::DecRefParticleShape(void *)</c></summary>
    public void DecRefParticleShape(nint rendererData) =>
        Bindings.BSShaderResourceManager.DecRefParticleShape(Handle, rendererData);

    /// <summary><c>RE::BSShaderResourceManager::DecRefTexture(RE::BSGraphics::Texture *)</c></summary>
    public void DecRefTexture(nint rendererData) =>
        Bindings.BSShaderResourceManager.DecRefTexture(Handle, rendererData);

    /// <summary><c>RE::BSShaderResourceManager::DecRefTriShape(void *)</c></summary>
    public void DecRefTriShape(nint rendererData) =>
        Bindings.BSShaderResourceManager.DecRefTriShape(Handle, rendererData);

    /// <summary><c>RE::BSShaderResourceManager::DecRefVertexBuffer(void *)</c></summary>
    public void DecRefVertexBuffer(nint rendererData) =>
        Bindings.BSShaderResourceManager.DecRefVertexBuffer(Handle, rendererData);

    /// <summary><c>RE::BSShaderResourceManager::FindIntersectionsTriShapeFastPath(const RE::NiPoint3*, const RE::NiPoint3*, RE::NiPick*, RE::BSTriShape*)</c></summary>
    public bool FindIntersectionsTriShapeFastPath(NiPoint3? arg0, NiPoint3? arg1, nint arg2, BSTriShape? arg3) =>
        Bindings.BSShaderResourceManager.FindIntersectionsTriShapeFastPath(
            Handle,
            arg0?.Handle ?? 0,
            arg1?.Handle ?? 0,
            arg2,
            arg3?.Handle ?? 0);

    /// <summary><c>RE::BSShaderResourceManager::FinishStreamingTexture(RE::NiTexture*)</c></summary>
    public void FinishStreamingTexture(NiTexture? texture) =>
        Bindings.BSShaderResourceManager.FinishStreamingTexture(Handle, texture?.Handle ?? 0);

    /// <summary><c>RE::BSShaderResourceManager::FinishStreamingTextureUpgade(RE::NiTexture*)</c></summary>
    public void FinishStreamingTextureUpgade(NiTexture? texture) =>
        Bindings.BSShaderResourceManager.FinishStreamingTextureUpgade(Handle, texture?.Handle ?? 0);

    /// <summary><c>RE::BSShaderResourceManager::GetCameraVectors(RE::NiPoint3*, RE::NiPoint3*, RE::NiPoint3*)</c></summary>
    public void GetCameraVectors(NiPoint3? up, NiPoint3? right, NiPoint3? direction) =>
        Bindings.BSShaderResourceManager.GetCameraVectors(Handle, up?.Handle ?? 0, right?.Handle ?? 0, direction?.Handle ?? 0);

    /// <summary><c>RE::BSShaderResourceManager::GetFadeNodeSettings(RE::FadeNodeSettings*)</c></summary>
    public void GetFadeNodeSettings(nint skinned) =>
        Bindings.BSShaderResourceManager.GetFadeNodeSettings(Handle, skinned);

    /// <summary><c>RE::BSShaderResourceManager::GetShaderFrameCount()</c></summary>
    public float GetShaderFrameCount() =>
        Bindings.BSShaderResourceManager.GetShaderFrameCount(Handle);

    /// <summary><c>RE::BSShaderResourceManager::GetShaderTimerDelta()</c></summary>
    public float GetShaderTimerDelta() =>
        Bindings.BSShaderResourceManager.GetShaderTimerDelta(Handle);

    /// <summary><c>RE::BSShaderResourceManager::GetSingleton()</c></summary>
    public static BSShaderResourceManager? GetSingleton()
    {
        var result = Bindings.BSShaderResourceManager.GetSingleton();
        return BSShaderResourceManager.FromHandle(result);
    }

    /// <summary><c>RE::BSShaderResourceManager::GetTextureFormat(RE::NiTexture*)</c></summary>
    public uint GetTextureFormat(NiTexture? texture) =>
        Bindings.BSShaderResourceManager.GetTextureFormat(Handle, texture?.Handle ?? 0);

    /// <summary><c>RE::BSShaderResourceManager::GetTextureWidthHeight(RE::NiTexture*, unsigned int *, unsigned int *)</c></summary>
    public void GetTextureWidthHeight(NiTexture? texture, nint width, nint height) =>
        Bindings.BSShaderResourceManager.GetTextureWidthHeight(Handle, texture?.Handle ?? 0, width, height);

    /// <summary><c>RE::BSShaderResourceManager::IncRefDynamicLines(void *)</c></summary>
    public void IncRefDynamicLines(nint rendererData) =>
        Bindings.BSShaderResourceManager.IncRefDynamicLines(Handle, rendererData);

    /// <summary><c>RE::BSShaderResourceManager::IncRefDynamicTriShape(void *)</c></summary>
    public void IncRefDynamicTriShape(nint rendererData) =>
        Bindings.BSShaderResourceManager.IncRefDynamicTriShape(Handle, rendererData);

    /// <summary><c>RE::BSShaderResourceManager::IncRefLines(void *)</c></summary>
    public void IncRefLines(nint rendererData) =>
        Bindings.BSShaderResourceManager.IncRefLines(Handle, rendererData);

    /// <summary><c>RE::BSShaderResourceManager::IncRefParticleShape(void *)</c></summary>
    public void IncRefParticleShape(nint rendererData) =>
        Bindings.BSShaderResourceManager.IncRefParticleShape(Handle, rendererData);

    /// <summary><c>RE::BSShaderResourceManager::IncRefTexture(RE::BSGraphics::Texture *)</c></summary>
    public void IncRefTexture(nint rendererData) =>
        Bindings.BSShaderResourceManager.IncRefTexture(Handle, rendererData);

    /// <summary><c>RE::BSShaderResourceManager::IncRefTriShape(void *)</c></summary>
    public void IncRefTriShape(nint rendererData) =>
        Bindings.BSShaderResourceManager.IncRefTriShape(Handle, rendererData);

    /// <summary><c>RE::BSShaderResourceManager::LoadTexture(RE::NiTexture*)</c></summary>
    public void LoadTexture(NiTexture? apTexture) =>
        Bindings.BSShaderResourceManager.LoadTexture(Handle, apTexture?.Handle ?? 0);

    /// <summary><c>RE::BSShaderResourceManager::LoadUpgradeTextureData(RE::NiTexture*)</c></summary>
    public void LoadUpgradeTextureData(NiTexture? texture) =>
        Bindings.BSShaderResourceManager.LoadUpgradeTextureData(Handle, texture?.Handle ?? 0);

    /// <summary><c>RE::BSShaderResourceManager::ReadStreamingTextureData(RE::NiTexture*, void *)</c></summary>
    public bool ReadStreamingTextureData(NiTexture? texture, nint userDataIn) =>
        Bindings.BSShaderResourceManager.ReadStreamingTextureData(Handle, texture?.Handle ?? 0, userDataIn);

    /// <summary><c>RE::BSShaderResourceManager::ReadStreamingTextureDataToArraySlice(RE::NiTexture*, void *, unsigned int)</c></summary>
    public bool ReadStreamingTextureDataToArraySlice(NiTexture? texture, nint userDataIn, uint slice) =>
        Bindings.BSShaderResourceManager.ReadStreamingTextureDataToArraySlice(Handle, texture?.Handle ?? 0, userDataIn, slice);

    /// <summary><c>RE::BSShaderResourceManager::SetTriShapeStreamDynamicFlags(unsigned int)</c></summary>
    public void SetTriShapeStreamDynamicFlags(uint arg0) =>
        Bindings.BSShaderResourceManager.SetTriShapeStreamDynamicFlags(Handle, arg0);

    /// <summary><c>RE::BSShaderResourceManager::UpdateIndexBufferForInstancing(RE::BSMultiStreamInstanceTriShape*, unsigned int)</c></summary>
    public uint UpdateIndexBufferForInstancing(nint arg0, uint arg1) =>
        Bindings.BSShaderResourceManager.UpdateIndexBufferForInstancing(Handle, arg0, arg1);

    /// <summary><c>RE::BSShaderResourceManager::UpdateStreamingTextureToDesiredMipLevel(RE::NiTexture*, unsigned int *, void *, void *)</c></summary>
    public bool UpdateStreamingTextureToDesiredMipLevel(NiTexture? texture, nint arg1, nint arg2, nint arg3) =>
        Bindings.BSShaderResourceManager.UpdateStreamingTextureToDesiredMipLevel(Handle, texture?.Handle ?? 0, arg1, arg2, arg3);

    /// <summary><c>RE::BSShaderResourceManager::UpdateTextureToDesiredMipLevel(RE::NiTexture*, unsigned int *)</c></summary>
    public bool UpdateTextureToDesiredMipLevel(NiTexture? texture, nint arg1) =>
        Bindings.BSShaderResourceManager.UpdateTextureToDesiredMipLevel(Handle, texture?.Handle ?? 0, arg1);
}
