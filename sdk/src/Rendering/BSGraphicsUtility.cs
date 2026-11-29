namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.Geometry;

/// <summary>Operations on <c>RE::BSGraphics::Utility</c>.</summary>
public static class BSGraphicsUtility
{
    /// <summary><c>RE::BSGraphics::Utility::ConvertHALFToNiPoint3Stream(const unsigned short *, RE::NiPoint3*, unsigned int, unsigned int)</c></summary>
    public static void ConvertHALFToNiPoint3Stream(nint src, NiPoint3? dst, uint count, uint stride) =>
        Bindings.BSGraphicsUtility.ConvertHALFToNiPoint3Stream(src, dst?.Handle ?? 0, count, stride);

    /// <summary><c>RE::BSGraphics::Utility::ConvertNiPoint3ToHALFStream(const RE::NiPoint3*, unsigned short *, unsigned int)</c></summary>
    public static void ConvertNiPoint3ToHALFStream(NiPoint3? src, nint dst, uint count) =>
        Bindings.BSGraphicsUtility.ConvertNiPoint3ToHALFStream(src?.Handle ?? 0, dst, count);

    /// <summary><c>RE::BSGraphics::Utility::PackVertexData(unsigned int, RE::NiPoint3*, RE::NiPoint2*, RE::NiColorA*, RE::NiPoint3*, RE::NiPoint3*, RE::NiPoint3*, RE::NiColorA*, RE::NiColorA*, unsigned char *, RE::NiColorA*, RE::NiColorA*, float *, void *, unsigned int *, unsigned short *, unsigned int, unsigned short *, unsigned int)</c></summary>
    public static ulong PackVertexData(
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
        nint buffer,
        nint bufferSize,
        nint vertexMap,
        uint dynamicFlags,
        nint tangentXBuffer,
        uint tangentXBufferStride) =>
        Bindings.BSGraphicsUtility.PackVertexData(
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
            buffer,
            bufferSize,
            vertexMap,
            dynamicFlags,
            tangentXBuffer,
            tangentXBufferStride);

    /// <summary><c>RE::BSGraphics::Utility::UnpackVertexData(const unsigned char *, const unsigned short, const unsigned long long, RE::NiPoint3*, RE::NiPoint2*, RE::NiPoint2*, RE::NiPoint3*, RE::NiPoint3*, RE::NiPoint3*, RE::NiColorA*, RE::NiColorA*, unsigned char *, unsigned char *, unsigned char *, unsigned char *)</c></summary>
    public static void UnpackVertexData(
        nint vertices,
        ushort index,
        ulong vertexDesc,
        NiPoint3? position,
        NiPoint2? texCoord0,
        NiPoint2? texCoord1,
        NiPoint3? normal,
        NiPoint3? binormal,
        NiPoint3? tangent,
        NiColorA? color,
        NiColorA? skinBoneWeights,
        nint boneIndex0,
        nint boneIndex1,
        nint boneIndex2,
        nint boneIndex3) =>
        Bindings.BSGraphicsUtility.UnpackVertexData(
            vertices,
            index,
            vertexDesc,
            position?.Handle ?? 0,
            texCoord0?.Handle ?? 0,
            texCoord1?.Handle ?? 0,
            normal?.Handle ?? 0,
            binormal?.Handle ?? 0,
            tangent?.Handle ?? 0,
            color?.Handle ?? 0,
            skinBoneWeights?.Handle ?? 0,
            boneIndex0,
            boneIndex1,
            boneIndex2,
            boneIndex3);
}
