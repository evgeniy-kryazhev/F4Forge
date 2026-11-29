namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Geometry;

/// <summary>Typed view of <c>RE::NiCamera</c>.</summary>
public sealed class NiCamera : CommonLibObject
{
    internal NiCamera(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static NiCamera? FromHandle(nint address) => address == 0 ? null : new NiCamera(address);

    /// <summary>Views the same native address as its primary NiAVObject base subobject.</summary>
    public NiAVObject AsNiAVObject() => ShareLifetime(new NiAVObject(Handle));

    /// <summary>Views the same native address as its primary NiObjectNET base subobject.</summary>
    public NiObjectNET AsNiObjectNET() => ShareLifetime(new NiObjectNET(Handle));

    /// <summary>Views the same native address as its primary NiObject base subobject.</summary>
    public NiObject AsNiObject() => ShareLifetime(new NiObject(Handle));

    /// <summary>Views the same native address as its primary NiRefObject base subobject.</summary>
    public NiRefObject AsNiRefObject() => ShareLifetime(new NiRefObject(Handle));

    /// <summary><c>RE::NiCamera::BoundInFrustum(const RE::NiBound&amp;, RE::NiCamera*)</c></summary>
    public static bool BoundInFrustum(nint bound, NiCamera? camera) =>
        Bindings.NiCamera.BoundInFrustum(bound, camera?.Handle ?? 0);

    /// <summary><c>RE::NiCamera::CreateClone(RE::NiCloningProcess&amp;)</c></summary>
    public NiObject? CreateClone(nint cloneData)
    {
        var result = Bindings.NiCamera.CreateClone(Handle, cloneData);
        return ShareLifetime(NiObject.FromHandle(result));
    }

    /// <summary><c>RE::NiCamera::GetRTTI() const</c></summary>
    public NiRTTI? GetRTTI()
    {
        var result = Bindings.NiCamera.GetRTTI(Handle);
        return ShareLifetime(NiRTTI.FromHandle(result));
    }

    /// <summary><c>RE::NiCamera::IsEqual(RE::NiObject*)</c></summary>
    public bool IsEqual(NiObject? @object) =>
        Bindings.NiCamera.IsEqual(Handle, @object?.Handle ?? 0);

    /// <summary><c>RE::NiCamera::LinkObject(RE::NiStream&amp;)</c></summary>
    public void LinkObject(NiStream stream)
    {
        ArgumentNullException.ThrowIfNull(stream);

        Bindings.NiCamera.LinkObject(Handle, stream.Handle);
    }

    /// <summary><c>RE::NiCamera::LoadBinary(RE::NiStream&amp;)</c></summary>
    public void LoadBinary(NiStream stream)
    {
        ArgumentNullException.ThrowIfNull(stream);

        Bindings.NiCamera.LoadBinary(Handle, stream.Handle);
    }

    /// <summary><c>RE::NiCamera::NodeInFrustum(RE::NiAVObject*)</c></summary>
    public bool NodeInFrustum(NiAVObject? node) =>
        Bindings.NiCamera.NodeInFrustum(Handle, node?.Handle ?? 0);

    /// <summary><c>RE::NiCamera::PointInFrustum(const RE::NiPoint3&amp;, float)</c></summary>
    public bool PointInFrustum(NiPoint3 point, float radius)
    {
        ArgumentNullException.ThrowIfNull(point);

        return Bindings.NiCamera.PointInFrustum(Handle, point.Handle, radius);
    }

    /// <summary><c>RE::NiCamera::RegisterStreamables(RE::NiStream&amp;)</c></summary>
    public bool RegisterStreamables(NiStream stream)
    {
        ArgumentNullException.ThrowIfNull(stream);

        return Bindings.NiCamera.RegisterStreamables(Handle, stream.Handle);
    }

    /// <summary><c>RE::NiCamera::SaveBinary(RE::NiStream&amp;)</c></summary>
    public void SaveBinary(NiStream stream)
    {
        ArgumentNullException.ThrowIfNull(stream);

        Bindings.NiCamera.SaveBinary(Handle, stream.Handle);
    }

    /// <summary><c>RE::NiCamera::UpdateWorldBound()</c></summary>
    public void UpdateWorldBound() =>
        Bindings.NiCamera.UpdateWorldBound(Handle);

    /// <summary><c>RE::NiCamera::UpdateWorldData(RE::NiUpdateData*)</c></summary>
    public void UpdateWorldData(nint data) =>
        Bindings.NiCamera.UpdateWorldData(Handle, data);

    /// <summary><c>RE::NiCamera::ViewPointToRay(float, float, RE::NiPoint3*, RE::NiPoint3*)</c></summary>
    public void ViewPointToRay(float vx, float vy, NiPoint3? origin, NiPoint3? dir) =>
        Bindings.NiCamera.ViewPointToRay(Handle, vx, vy, origin?.Handle ?? 0, dir?.Handle ?? 0);

    /// <summary><c>RE::NiCamera::WorldPtToScreenPt3(const RE::NiPoint3&amp;, float &amp;, float &amp;, float &amp;, float) const</c></summary>
    public unsafe bool WorldPtToScreenPt3(NiPoint3 point, ref float x, ref float y, ref float z, float zeroTolerance)
    {
        ArgumentNullException.ThrowIfNull(point);

        fixed (float* xPointer = &x)
        fixed (float* yPointer = &y)
        fixed (float* zPointer = &z)
        {
            return Bindings.NiCamera.WorldPtToScreenPt3Overload9919c1070206d756(
                Handle,
                point.Handle,
                (nint)xPointer,
                (nint)yPointer,
                (nint)zPointer,
                zeroTolerance);
        }
    }

    /// <summary><c>RE::NiCamera::WorldPtToScreenPt3(std::decay_t&lt;const float[4][4]&gt;, const RE::NiRect&lt;float&gt; &amp;, const RE::NiPoint3&amp;, float &amp;, float &amp;, float &amp;, float)</c></summary>
    public unsafe static bool WorldPtToScreenPt3(
        nint matrix,
        NiRectOfFloat port,
        NiPoint3 point,
        ref float x,
        ref float y,
        ref float z,
        float zeroTolerance)
    {
        ArgumentNullException.ThrowIfNull(port);
        ArgumentNullException.ThrowIfNull(point);

        fixed (float* xPointer = &x)
        fixed (float* yPointer = &y)
        fixed (float* zPointer = &z)
        {
            return Bindings.NiCamera.WorldPtToScreenPt3Overload52f38798c92a3213(
                matrix,
                port.Handle,
                point.Handle,
                (nint)xPointer,
                (nint)yPointer,
                (nint)zPointer,
                zeroTolerance);
        }
    }
}
