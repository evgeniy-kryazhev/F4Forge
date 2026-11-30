namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::hknpShape</c>.</summary>
public sealed class HknpShape : CommonLibObject
{
    internal HknpShape(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static HknpShape? FromHandle(nint address) => address == 0 ? null : new HknpShape(address);

    /// <summary><c>RE::hknpShape::BuildMassProperties(const RE::hknpShape::MassConfig &amp;, RE::hkDiagonalizedMassProperties&amp;) const</c></summary>
    public void BuildMassProperties(nint massConfig, nint massPropertiesOut) =>
        Bindings.HknpShape.BuildMassProperties(Handle, massConfig, massPropertiesOut);

    /// <summary><c>RE::hknpShape::BuildSurfaceGeometry(const RE::hknpShape::BuildSurfaceGeometryConfig &amp;, RE::hkGeometry*) const</c></summary>
    public OwnedValue<HkResult> BuildSurfaceGeometry(nint config, nint geometryOut)
    {
        var result = Bindings.HknpShape.BuildSurfaceGeometry(Handle, config, geometryOut);
        return OwnedValue<HkResult>.Create(result, static address => new HkResult(address));
    }

    /// <summary><c>RE::hknpShape::CalcAabb(const RE::hkTransformf&amp;, RE::hkAabb&amp;) const</c></summary>
    public void CalcAabb(HkTransformf transform, nint aabbOut)
    {
        ArgumentNullException.ThrowIfNull(transform);

        Bindings.HknpShape.CalcAabb(Handle, transform.Handle, aabbOut);
    }

    /// <summary><c>RE::hknpShape::CalcMinAngleBetweenFaces() const</c></summary>
    public float CalcMinAngleBetweenFaces() =>
        Bindings.HknpShape.CalcMinAngleBetweenFaces(Handle);

    /// <summary><c>RE::hknpShape::CalcSize() const</c></summary>
    public int CalcSize() =>
        Bindings.HknpShape.CalcSize(Handle);

    /// <summary><c>RE::hknpShape::CastRayImpl(RE::hknpCollisionQueryContext*, const RE::hknpRayCastQuery&amp;, const RE::hknpQueryFilterData&amp;, const RE::hknpShapeQueryInfo&amp;, RE::hknpCollisionQueryCollector*) const</c></summary>
    public void CastRayImpl(
        nint queryContext,
        nint query,
        nint targetShapeFilterData,
        nint targetShapeInfo,
        HknpCollisionQueryCollector? collector) =>
        Bindings.HknpShape.CastRayImpl(Handle, queryContext, query, targetShapeFilterData, targetShapeInfo, collector?.Handle ?? 0);

    /// <summary><c>RE::hknpShape::CheckConsistency() const</c></summary>
    public void CheckConsistency() =>
        Bindings.HknpShape.CheckConsistency(Handle);

    /// <summary><c>RE::hknpShape::ConvertVertexIdsToVertices(const unsigned char *, int, RE::hkcdVertex*) const</c></summary>
    public void ConvertVertexIdsToVertices(nint ids, int numIDs, nint verticesOut) =>
        Bindings.HknpShape.ConvertVertexIdsToVertices(Handle, ids, numIDs, verticesOut);

    /// <summary><c>RE::hknpShape::CreateShapeKeyMask() const</c></summary>
    public nint CreateShapeKeyMask() =>
        Bindings.HknpShape.CreateShapeKeyMask(Handle);

    /// <summary><c>RE::hknpShape::GetFaceInfo(int, RE::hkVector4f&amp;, int &amp;) const</c></summary>
    public unsafe void GetFaceInfo(int faceID, HkVector4f planeOut, ref int minAngleOut)
    {
        ArgumentNullException.ThrowIfNull(planeOut);

        fixed (int* minAngleOutPointer = &minAngleOut)
        {
            Bindings.HknpShape.GetFaceInfo(Handle, faceID, planeOut.Handle, (nint)minAngleOutPointer);
        }
    }

    /// <summary><c>RE::hknpShape::GetFaceVertices(int, RE::hkVector4f&amp;, RE::hkcdVertex*) const</c></summary>
    public int GetFaceVertices(int faceID, HkVector4f planeOut, nint vertexBufferOut)
    {
        ArgumentNullException.ThrowIfNull(planeOut);

        return Bindings.HknpShape.GetFaceVertices(Handle, faceID, planeOut.Handle, vertexBufferOut);
    }

    /// <summary><c>RE::hknpShape::GetLeafShapes(const unsigned int *, int, RE::hknpShapeCollector*) const</c></summary>
    public int GetLeafShapes(nint keys, int numKeys, nint collector) =>
        Bindings.HknpShape.GetLeafShapes(Handle, keys, numKeys, collector);

    /// <summary><c>RE::hknpShape::GetMutationSignals()</c></summary>
    public nint GetMutationSignals() =>
        Bindings.HknpShape.GetMutationSignals(Handle);

    /// <summary><c>RE::hknpShape::GetNumberOfFaces() const</c></summary>
    public int GetNumberOfFaces() =>
        Bindings.HknpShape.GetNumberOfFaces(Handle);

    /// <summary><c>RE::hknpShape::GetNumberOfSupportVertices() const</c></summary>
    public int GetNumberOfSupportVertices() =>
        Bindings.HknpShape.GetNumberOfSupportVertices(Handle);

    /// <summary><c>RE::hknpShape::GetShapeKeys(unsigned int *, int, unsigned int, const RE::hknpShape::GetShapeKeysConfig &amp;) const</c></summary>
    public int GetShapeKeys(nint shapeKeysOut, int capacity, uint previousKey, nint config) =>
        Bindings.HknpShape.GetShapeKeys(Handle, shapeKeysOut, capacity, previousKey, config);

    /// <summary><c>RE::hknpShape::GetSignedDistanceContacts(const RE::hknpCdBody&amp;, float, int, RE::hkBlockStream&lt;RE::hknpShape::SdfContactPoint&gt;::Writer &amp;) const</c></summary>
    public int GetSignedDistanceContacts(nint queryBody, float maxDistance, int vertexIdOffset, nint contactPointsOut) =>
        Bindings.HknpShape.GetSignedDistanceContacts(Handle, queryBody, maxDistance, vertexIdOffset, contactPointsOut);

    /// <summary><c>RE::hknpShape::GetSignedDistances(const RE::hknpShape::SdfQuery &amp;, RE::hknpShape::SdfContactPoint *) const</c></summary>
    public void GetSignedDistances(nint query, nint contactsOut) =>
        Bindings.HknpShape.GetSignedDistances(Handle, query, contactsOut);

    /// <summary><c>RE::hknpShape::GetSupportVertices(RE::hkcdVertex*, int) const</c></summary>
    public nint GetSupportVertices(nint vertexBuffer, int bufferSize) =>
        Bindings.HknpShape.GetSupportVertices(Handle, vertexBuffer, bufferSize);

    /// <summary><c>RE::hknpShape::GetSupportingFace(RE::hkVector4f&amp;, RE::hkVector4f&amp;, const RE::hkcdGsk::Cache *, bool, unsigned int, RE::hkVector4f&amp;, int &amp;) const</c></summary>
    public unsafe int GetSupportingFace(
        HkVector4f direction,
        HkVector4f surfacePoint,
        nint gskCache,
        bool useB,
        uint prevFaceID,
        HkVector4f planeOut,
        ref int minAngleOut)
    {
        ArgumentNullException.ThrowIfNull(direction);
        ArgumentNullException.ThrowIfNull(surfacePoint);
        ArgumentNullException.ThrowIfNull(planeOut);

        fixed (int* minAngleOutPointer = &minAngleOut)
        {
            return Bindings.HknpShape.GetSupportingFace(
                Handle,
                direction.Handle,
                surfacePoint.Handle,
                gskCache,
                useB,
                prevFaceID,
                planeOut.Handle,
                (nint)minAngleOutPointer);
        }
    }

    /// <summary><c>RE::hknpShape::GetSupportingVertex(const RE::hkVector4f&amp;, RE::hkcdVertex*) const</c></summary>
    public void GetSupportingVertex(HkVector4f direction, nint vertexBufferOut)
    {
        ArgumentNullException.ThrowIfNull(direction);

        Bindings.HknpShape.GetSupportingVertex(Handle, direction.Handle, vertexBufferOut);
    }

    /// <summary><c>RE::hknpShape::GetType() const</c></summary>
    public int GetNativeType() =>
        Bindings.HknpShape.GetType(Handle);

    /// <summary><c>RE::hknpShape::QueryAabbImpl(RE::hknpCollisionQueryContext*, const RE::hknpAabbQuery&amp;, const RE::hknpShapeQueryInfo&amp;, const RE::hknpQueryFilterData&amp;, const RE::hknpShapeQueryInfo&amp;, RE::hkArray&lt;unsigned int, RE::hkContainerHeapAllocator&gt; *, RE::hkAabb*) const</c></summary>
    public void QueryAabbImpl(
        nint queryContext,
        nint query,
        nint queryShapeInfo,
        nint targetShapeFilterData,
        nint targetShapeInfo,
        nint hits,
        nint nmpInOut) =>
        Bindings.HknpShape.QueryAabbImplOverloadcdf1772f450828ec(
            Handle,
            queryContext,
            query,
            queryShapeInfo,
            targetShapeFilterData,
            targetShapeInfo,
            hits,
            nmpInOut);

    /// <summary><c>RE::hknpShape::QueryAabbImpl(RE::hknpCollisionQueryContext*, const RE::hknpAabbQuery&amp;, const RE::hknpShapeQueryInfo&amp;, const RE::hknpQueryFilterData&amp;, const RE::hknpShapeQueryInfo&amp;, RE::hknpCollisionQueryCollector*, RE::hkAabb*) const</c></summary>
    public void QueryAabbImpl(
        nint queryContext,
        nint query,
        nint queryShapeInfo,
        nint targetShapeFilterData,
        nint targetShapeInfo,
        HknpCollisionQueryCollector? collector,
        nint nmpInOut) =>
        Bindings.HknpShape.QueryAabbImplOverload97d151a27f17e2ce(
            Handle,
            queryContext,
            query,
            queryShapeInfo,
            targetShapeFilterData,
            targetShapeInfo,
            collector?.Handle ?? 0,
            nmpInOut);

    /// <summary><c>RE::hknpShape::QueryPointImpl(RE::hknpCollisionQueryContext*, const RE::hknpPointQuery&amp;, const RE::hknpQueryFilterData&amp;, const RE::hknpShapeQueryInfo&amp;, RE::hknpCollisionQueryCollector*) const</c></summary>
    public void QueryPointImpl(
        nint queryContext,
        nint query,
        nint targetShapeFilterData,
        nint targetShapeInfo,
        HknpCollisionQueryCollector? collector) =>
        Bindings.HknpShape.QueryPointImpl(Handle, queryContext, query, targetShapeFilterData, targetShapeInfo, collector?.Handle ?? 0);

    /// <summary><c>RE::hknpShape::SelectLevelOfDetail(const RE::hknpSolverInfo&amp;, const RE::hknpCdBody&amp;, int) const</c></summary>
    public int SelectLevelOfDetail(nint si, nint partner, int previousLevelOfDetail) =>
        Bindings.HknpShape.SelectLevelOfDetail(Handle, si, partner, previousLevelOfDetail);
}
