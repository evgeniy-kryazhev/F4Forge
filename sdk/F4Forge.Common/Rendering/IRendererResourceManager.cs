namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Geometry;

/// <summary>Typed view of <c>RE::IRendererResourceManager</c>.</summary>
public sealed class IRendererResourceManager : CommonLibObject
{
    internal IRendererResourceManager(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static IRendererResourceManager? FromHandle(nint address) => address == 0 ? null : new IRendererResourceManager(address);

    /// <summary><c>RE::IRendererResourceManager::ApplyMaterials(RE::NiAVObject*)</c></summary>
    public void ApplyMaterials(NiAVObject? root) =>
        Bindings.IRendererResourceManager.ApplyMaterials(Handle, root?.Handle ?? 0);

    /// <summary><c>RE::IRendererResourceManager::ConvertBSTriShapeToBSDynamicTriShape(RE::NiNode*, RE::NiDefaultAVObjectPalette*)</c></summary>
    public void ConvertBSTriShapeToBSDynamicTriShape(NiNode? root, nint objectPalette) =>
        Bindings.IRendererResourceManager.ConvertBSTriShapeToBSDynamicTriShape(Handle, root?.Handle ?? 0, objectPalette);

    /// <summary><c>RE::IRendererResourceManager::CreateDefaultEffectShaderProperty(bool, bool)</c></summary>
    public NiShadeProperty? CreateDefaultEffectShaderProperty(bool vertexColors, bool skinned)
    {
        var result = Bindings.IRendererResourceManager.CreateDefaultEffectShaderProperty(Handle, vertexColors, skinned);
        return ShareLifetime(NiShadeProperty.FromHandle(result));
    }

    /// <summary><c>RE::IRendererResourceManager::CreateDynamicLineShape(RE::NiStream*, unsigned long long, unsigned int, unsigned int)</c></summary>
    public nint CreateDynamicLineShape(NiStream? arg0, ulong arg1, uint arg2, uint arg3) =>
        Bindings.IRendererResourceManager.CreateDynamicLineShapeOverload6c871ca9d40ef1d5(Handle, arg0?.Handle ?? 0, arg1, arg2, arg3);

    /// <summary><c>RE::IRendererResourceManager::CreateDynamicLineShape(unsigned int, unsigned int, unsigned int, RE::NiPoint3*, RE::NiPoint2*, RE::NiColorA*, unsigned short *)</c></summary>
    public nint CreateDynamicLineShape(
        uint arg0,
        uint arg1,
        uint arg2,
        NiPoint3? arg3,
        NiPoint2? arg4,
        NiColorA? arg5,
        nint arg6) =>
        Bindings.IRendererResourceManager.CreateDynamicLineShapeOverload63211bf68b5b6b78(
            Handle,
            arg0,
            arg1,
            arg2,
            arg3?.Handle ?? 0,
            arg4?.Handle ?? 0,
            arg5?.Handle ?? 0,
            arg6);

    /// <summary><c>RE::IRendererResourceManager::CreateDynamicLineShape(unsigned int, unsigned int, unsigned short *, unsigned int, RE::NiPoint3*, RE::NiPoint2*, RE::NiColorA*, RE::NiPoint3*, RE::NiPoint3*, RE::NiPoint3*, RE::NiColorA*, RE::NiColorA*, unsigned char *, RE::NiColorA*, RE::NiColorA*, float *)</c></summary>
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
        Bindings.IRendererResourceManager.CreateDynamicLineShapeOverload986d28e9d0d6796a(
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

    /// <summary><c>RE::IRendererResourceManager::CreateDynamicTriShape(unsigned int, unsigned int, unsigned int, RE::NiPoint3*, RE::NiPoint2*, RE::NiColorA*, unsigned short *)</c></summary>
    public nint CreateDynamicTriShape(
        uint arg0,
        uint arg1,
        uint arg2,
        NiPoint3? arg3,
        NiPoint2? arg4,
        NiColorA? arg5,
        nint arg6) =>
        Bindings.IRendererResourceManager.CreateDynamicTriShapeOverload1a0d550f83081a6d(
            Handle,
            arg0,
            arg1,
            arg2,
            arg3?.Handle ?? 0,
            arg4?.Handle ?? 0,
            arg5?.Handle ?? 0,
            arg6);

    /// <summary><c>RE::IRendererResourceManager::CreateDynamicTriShape(unsigned int, unsigned int, unsigned short *, unsigned int, RE::NiPoint3*, RE::NiPoint2*, RE::NiColorA*, RE::NiPoint3*, RE::NiPoint3*, RE::NiPoint3*, RE::NiColorA*, RE::NiColorA*, unsigned char *, RE::NiColorA*, RE::NiColorA*, float *)</c></summary>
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
        Bindings.IRendererResourceManager.CreateDynamicTriShapeOverload943ab199a7a5d8b9(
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

    /// <summary><c>RE::IRendererResourceManager::CreateLineShape(unsigned int, unsigned short *, unsigned int, RE::NiPoint3*, RE::NiPoint2*, RE::NiColorA*, RE::NiPoint3*, RE::NiPoint3*, RE::NiPoint3*, RE::NiColorA*, RE::NiColorA*, unsigned char *, RE::NiColorA*, RE::NiColorA*, float *)</c></summary>
    public nint CreateLineShape(
        uint arg0,
        nint arg1,
        uint arg2,
        NiPoint3? arg3,
        NiPoint2? arg4,
        NiColorA? arg5,
        NiPoint3? arg6,
        NiPoint3? arg7,
        NiPoint3? arg8,
        NiColorA? arg9,
        NiColorA? arg10,
        nint arg11,
        NiColorA? arg12,
        NiColorA? arg13,
        nint arg14) =>
        Bindings.IRendererResourceManager.CreateLineShape(
            Handle,
            arg0,
            arg1,
            arg2,
            arg3?.Handle ?? 0,
            arg4?.Handle ?? 0,
            arg5?.Handle ?? 0,
            arg6?.Handle ?? 0,
            arg7?.Handle ?? 0,
            arg8?.Handle ?? 0,
            arg9?.Handle ?? 0,
            arg10?.Handle ?? 0,
            arg11,
            arg12?.Handle ?? 0,
            arg13?.Handle ?? 0,
            arg14);

    /// <summary><c>RE::IRendererResourceManager::CreateMeshLODTriShape(RE::BSTriShape*, unsigned int *, unsigned int)</c></summary>
    public nint CreateMeshLODTriShape(BSTriShape? arg0, nint arg1, uint arg2) =>
        Bindings.IRendererResourceManager.CreateMeshLODTriShapeOverloaddd2b70f779ffdb94(Handle, arg0?.Handle ?? 0, arg1, arg2);

    /// <summary><c>RE::IRendererResourceManager::CreateMeshLODTriShape(unsigned int *, unsigned int, unsigned long long, unsigned int, unsigned int, void *)</c></summary>
    public nint CreateMeshLODTriShape(nint arg0, uint arg1, ulong arg2, uint arg3, uint arg4, nint arg5) =>
        Bindings.IRendererResourceManager.CreateMeshLODTriShapeOverload1a3ca5aa0f7b3051(Handle, arg0, arg1, arg2, arg3, arg4, arg5);

    /// <summary><c>RE::IRendererResourceManager::CreateParticleShape()</c></summary>
    public nint CreateParticleShape() =>
        Bindings.IRendererResourceManager.CreateParticleShape(Handle);

    /// <summary><c>RE::IRendererResourceManager::CreateStreamingTexture(RE::NiTexture*, const void *, void *)</c></summary>
    public void CreateStreamingTexture(NiTexture? texture, nint userDataIn, nint userDataOut) =>
        Bindings.IRendererResourceManager.CreateStreamingTexture(Handle, texture?.Handle ?? 0, userDataIn, userDataOut);

    /// <summary><c>RE::IRendererResourceManager::CreateStreamingTextureArraySlice(RE::NiTexture*, const void *, void *, unsigned int)</c></summary>
    public bool CreateStreamingTextureArraySlice(NiTexture? texture, nint userDataIn, nint userDataOut, uint slice) =>
        Bindings.IRendererResourceManager.CreateStreamingTextureArraySlice(
            Handle,
            texture?.Handle ?? 0,
            userDataIn,
            userDataOut,
            slice);

    /// <summary><c>RE::IRendererResourceManager::CreateSubIndexTriShape(unsigned int, unsigned int, unsigned short *, unsigned int, RE::NiPoint3*, RE::NiPoint2*, RE::NiColorA*, RE::NiPoint3*, RE::NiPoint3*, RE::NiPoint3*, RE::NiColorA*, RE::NiColorA*, unsigned char *, RE::NiColorA*, RE::NiColorA*, float *)</c></summary>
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
        Bindings.IRendererResourceManager.CreateSubIndexTriShape(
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

    /// <summary><c>RE::IRendererResourceManager::CreateTangentSpace(unsigned int, unsigned short *, unsigned int, RE::NiPoint3*, RE::NiPoint2*, RE::NiPoint3*, RE::NiPoint3*, RE::NiPoint3*)</c></summary>
    public void CreateTangentSpace(
        uint arg0,
        nint arg1,
        uint arg2,
        NiPoint3? arg3,
        NiPoint2? arg4,
        NiPoint3? arg5,
        NiPoint3? arg6,
        NiPoint3? arg7) =>
        Bindings.IRendererResourceManager.CreateTangentSpace(
            Handle,
            arg0,
            arg1,
            arg2,
            arg3?.Handle ?? 0,
            arg4?.Handle ?? 0,
            arg5?.Handle ?? 0,
            arg6?.Handle ?? 0,
            arg7?.Handle ?? 0);

    /// <summary><c>RE::IRendererResourceManager::CreateTriShape(RE::NiStream*, unsigned long long, unsigned int, unsigned int, char **)</c></summary>
    public nint CreateTriShapeOverload49429d5159cd2f3(
        NiStream? stream,
        ulong vertexDesc,
        uint vertexCount,
        uint indexCount,
        nint dynamicData) =>
        Bindings.IRendererResourceManager.CreateTriShapeOverload213cb171aca6c84b(
            Handle,
            stream?.Handle ?? 0,
            vertexDesc,
            vertexCount,
            indexCount,
            dynamicData);

    /// <summary><c>RE::IRendererResourceManager::CreateTriShape(unsigned int, unsigned int, RE::NiPoint3*, RE::NiPoint2*, RE::NiColorA*, unsigned short *)</c></summary>
    public BSTriShape? CreateTriShape(
        uint numTriangles,
        uint numVertices,
        NiPoint3? positions,
        NiPoint2? texCoords,
        NiColorA? colors,
        nint indices)
    {
        var result = Bindings.IRendererResourceManager.CreateTriShapeOverload3f74000bf4ea99f4(
            Handle,
            numTriangles,
            numVertices,
            positions?.Handle ?? 0,
            texCoords?.Handle ?? 0,
            colors?.Handle ?? 0,
            indices);
        return ShareLifetime(BSTriShape.FromHandle(result));
    }

    /// <summary><c>RE::IRendererResourceManager::CreateTriShape(unsigned int, unsigned short *, unsigned int, RE::NiPoint3*, RE::NiPoint2*, RE::NiColorA*, RE::NiPoint3*, RE::NiPoint3*, RE::NiPoint3*, RE::NiColorA*, RE::NiColorA*, unsigned char *, RE::NiColorA*, RE::NiColorA*, float *, bool)</c></summary>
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
        var result = Bindings.IRendererResourceManager.CreateTriShapeOverload288c1a0666b991ee(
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

    /// <summary><c>RE::IRendererResourceManager::CreateTriShapeRendererData(void *, unsigned long long, unsigned short *, unsigned int)</c></summary>
    public nint CreateTriShapeRendererData(nint vertexBuffer, ulong vertexDesc, nint indices, uint indexCount) =>
        Bindings.IRendererResourceManager.CreateTriShapeRendererData(Handle, vertexBuffer, vertexDesc, indices, indexCount);

    /// <summary><c>RE::IRendererResourceManager::CreateVertexBuffer(unsigned int *, void *, unsigned int, unsigned long long)</c></summary>
    public nint CreateVertexBuffer(nint dataSize, nint data, uint stride, ulong arg3) =>
        Bindings.IRendererResourceManager.CreateVertexBuffer(Handle, dataSize, data, stride, arg3);

    /// <summary><c>RE::IRendererResourceManager::DecRefDynamicLines(void *)</c></summary>
    public void DecRefDynamicLines(nint rendererData) =>
        Bindings.IRendererResourceManager.DecRefDynamicLines(Handle, rendererData);

    /// <summary><c>RE::IRendererResourceManager::DecRefDynamicTriShape(void *)</c></summary>
    public void DecRefDynamicTriShape(nint rendererData) =>
        Bindings.IRendererResourceManager.DecRefDynamicTriShape(Handle, rendererData);

    /// <summary><c>RE::IRendererResourceManager::DecRefLines(void *)</c></summary>
    public void DecRefLines(nint rendererData) =>
        Bindings.IRendererResourceManager.DecRefLines(Handle, rendererData);

    /// <summary><c>RE::IRendererResourceManager::DecRefParticleShape(void *)</c></summary>
    public void DecRefParticleShape(nint rendererData) =>
        Bindings.IRendererResourceManager.DecRefParticleShape(Handle, rendererData);

    /// <summary><c>RE::IRendererResourceManager::DecRefTexture(RE::BSGraphics::Texture *)</c></summary>
    public void DecRefTexture(nint rendererData) =>
        Bindings.IRendererResourceManager.DecRefTexture(Handle, rendererData);

    /// <summary><c>RE::IRendererResourceManager::DecRefTriShape(void *)</c></summary>
    public void DecRefTriShape(nint rendererData) =>
        Bindings.IRendererResourceManager.DecRefTriShape(Handle, rendererData);

    /// <summary><c>RE::IRendererResourceManager::DecRefVertexBuffer(void *)</c></summary>
    public void DecRefVertexBuffer(nint rendererData) =>
        Bindings.IRendererResourceManager.DecRefVertexBuffer(Handle, rendererData);

    /// <summary><c>RE::IRendererResourceManager::FindIntersectionsTriShapeFastPath(const RE::NiPoint3*, const RE::NiPoint3*, RE::NiPick*, RE::BSTriShape*)</c></summary>
    public bool FindIntersectionsTriShapeFastPath(NiPoint3? arg0, NiPoint3? arg1, nint arg2, BSTriShape? arg3) =>
        Bindings.IRendererResourceManager.FindIntersectionsTriShapeFastPath(
            Handle,
            arg0?.Handle ?? 0,
            arg1?.Handle ?? 0,
            arg2,
            arg3?.Handle ?? 0);

    /// <summary><c>RE::IRendererResourceManager::FinishStreamingTexture(RE::NiTexture*)</c></summary>
    public void FinishStreamingTexture(NiTexture? texture) =>
        Bindings.IRendererResourceManager.FinishStreamingTexture(Handle, texture?.Handle ?? 0);

    /// <summary><c>RE::IRendererResourceManager::FinishStreamingTextureUpgade(RE::NiTexture*)</c></summary>
    public void FinishStreamingTextureUpgade(NiTexture? texture) =>
        Bindings.IRendererResourceManager.FinishStreamingTextureUpgade(Handle, texture?.Handle ?? 0);

    /// <summary><c>RE::IRendererResourceManager::GetCameraVectors(RE::NiPoint3*, RE::NiPoint3*, RE::NiPoint3*)</c></summary>
    public void GetCameraVectors(NiPoint3? up, NiPoint3? right, NiPoint3? direction) =>
        Bindings.IRendererResourceManager.GetCameraVectors(Handle, up?.Handle ?? 0, right?.Handle ?? 0, direction?.Handle ?? 0);

    /// <summary><c>RE::IRendererResourceManager::GetFadeNodeSettings(RE::FadeNodeSettings*)</c></summary>
    public void GetFadeNodeSettings(nint skinned) =>
        Bindings.IRendererResourceManager.GetFadeNodeSettings(Handle, skinned);

    /// <summary><c>RE::IRendererResourceManager::GetShaderFrameCount()</c></summary>
    public float GetShaderFrameCount() =>
        Bindings.IRendererResourceManager.GetShaderFrameCount(Handle);

    /// <summary><c>RE::IRendererResourceManager::GetShaderTimerDelta()</c></summary>
    public float GetShaderTimerDelta() =>
        Bindings.IRendererResourceManager.GetShaderTimerDelta(Handle);

    /// <summary><c>RE::IRendererResourceManager::GetTextureFormat(RE::NiTexture*)</c></summary>
    public uint GetTextureFormat(NiTexture? texture) =>
        Bindings.IRendererResourceManager.GetTextureFormat(Handle, texture?.Handle ?? 0);

    /// <summary><c>RE::IRendererResourceManager::GetTextureWidthHeight(RE::NiTexture*, unsigned int *, unsigned int *)</c></summary>
    public void GetTextureWidthHeight(NiTexture? texture, nint width, nint height) =>
        Bindings.IRendererResourceManager.GetTextureWidthHeight(Handle, texture?.Handle ?? 0, width, height);

    /// <summary><c>RE::IRendererResourceManager::IncRefDynamicLines(void *)</c></summary>
    public void IncRefDynamicLines(nint rendererData) =>
        Bindings.IRendererResourceManager.IncRefDynamicLines(Handle, rendererData);

    /// <summary><c>RE::IRendererResourceManager::IncRefDynamicTriShape(void *)</c></summary>
    public void IncRefDynamicTriShape(nint rendererData) =>
        Bindings.IRendererResourceManager.IncRefDynamicTriShape(Handle, rendererData);

    /// <summary><c>RE::IRendererResourceManager::IncRefLines(void *)</c></summary>
    public void IncRefLines(nint rendererData) =>
        Bindings.IRendererResourceManager.IncRefLines(Handle, rendererData);

    /// <summary><c>RE::IRendererResourceManager::IncRefParticleShape(void *)</c></summary>
    public void IncRefParticleShape(nint rendererData) =>
        Bindings.IRendererResourceManager.IncRefParticleShape(Handle, rendererData);

    /// <summary><c>RE::IRendererResourceManager::IncRefTexture(RE::BSGraphics::Texture *)</c></summary>
    public void IncRefTexture(nint rendererData) =>
        Bindings.IRendererResourceManager.IncRefTexture(Handle, rendererData);

    /// <summary><c>RE::IRendererResourceManager::IncRefTriShape(void *)</c></summary>
    public void IncRefTriShape(nint rendererData) =>
        Bindings.IRendererResourceManager.IncRefTriShape(Handle, rendererData);

    /// <summary><c>RE::IRendererResourceManager::LoadTexture(RE::NiTexture*)</c></summary>
    public void LoadTexture(NiTexture? apTexture) =>
        Bindings.IRendererResourceManager.LoadTexture(Handle, apTexture?.Handle ?? 0);

    /// <summary><c>RE::IRendererResourceManager::LoadUpgradeTextureData(RE::NiTexture*)</c></summary>
    public void LoadUpgradeTextureData(NiTexture? texture) =>
        Bindings.IRendererResourceManager.LoadUpgradeTextureData(Handle, texture?.Handle ?? 0);

    /// <summary><c>RE::IRendererResourceManager::ReadStreamingTextureData(RE::NiTexture*, void *)</c></summary>
    public bool ReadStreamingTextureData(NiTexture? texture, nint userDataIn) =>
        Bindings.IRendererResourceManager.ReadStreamingTextureData(Handle, texture?.Handle ?? 0, userDataIn);

    /// <summary><c>RE::IRendererResourceManager::ReadStreamingTextureDataToArraySlice(RE::NiTexture*, void *, unsigned int)</c></summary>
    public bool ReadStreamingTextureDataToArraySlice(NiTexture? texture, nint userDataIn, uint slice) =>
        Bindings.IRendererResourceManager.ReadStreamingTextureDataToArraySlice(Handle, texture?.Handle ?? 0, userDataIn, slice);

    /// <summary><c>RE::IRendererResourceManager::SetTriShapeStreamDynamicFlags(unsigned int)</c></summary>
    public void SetTriShapeStreamDynamicFlags(uint arg0) =>
        Bindings.IRendererResourceManager.SetTriShapeStreamDynamicFlags(Handle, arg0);

    /// <summary><c>RE::IRendererResourceManager::UpdateIndexBufferForInstancing(RE::BSMultiStreamInstanceTriShape*, unsigned int)</c></summary>
    public uint UpdateIndexBufferForInstancing(nint arg0, uint arg1) =>
        Bindings.IRendererResourceManager.UpdateIndexBufferForInstancing(Handle, arg0, arg1);

    /// <summary><c>RE::IRendererResourceManager::UpdateStreamingTextureToDesiredMipLevel(RE::NiTexture*, unsigned int *, void *, void *)</c></summary>
    public bool UpdateStreamingTextureToDesiredMipLevel(NiTexture? texture, nint arg1, nint arg2, nint arg3) =>
        Bindings.IRendererResourceManager.UpdateStreamingTextureToDesiredMipLevel(Handle, texture?.Handle ?? 0, arg1, arg2, arg3);

    /// <summary><c>RE::IRendererResourceManager::UpdateTextureToDesiredMipLevel(RE::NiTexture*, unsigned int *)</c></summary>
    public bool UpdateTextureToDesiredMipLevel(NiTexture? texture, nint arg1) =>
        Bindings.IRendererResourceManager.UpdateTextureToDesiredMipLevel(Handle, texture?.Handle ?? 0, arg1);
}
