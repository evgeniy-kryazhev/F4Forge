namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSGeometry</c>.</summary>
public sealed class BSGeometry : CommonLibObject
{
    internal BSGeometry(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSGeometry? FromHandle(nint address) => address == 0 ? null : new BSGeometry(address);

    /// <summary>Views the same native address as its primary NiAVObject base subobject.</summary>
    public NiAVObject AsNiAVObject() => ShareLifetime(new NiAVObject(Handle));

    /// <summary>Views the same native address as its primary NiObjectNET base subobject.</summary>
    public NiObjectNET AsNiObjectNET() => ShareLifetime(new NiObjectNET(Handle));

    /// <summary>Views the same native address as its primary NiObject base subobject.</summary>
    public NiObject AsNiObject() => ShareLifetime(new NiObject(Handle));

    /// <summary>Views the same native address as its primary NiRefObject base subobject.</summary>
    public NiRefObject AsNiRefObject() => ShareLifetime(new NiRefObject(Handle));

    /// <summary><c>RE::BSGeometry::GetCustomIndexBuffer()</c></summary>
    public nint GetCustomIndexBuffer() =>
        Bindings.BSGeometry.GetCustomIndexBuffer(Handle);

    /// <summary><c>RE::BSGeometry::GetRenderableTris(unsigned int)</c></summary>
    public uint GetRenderableTris(uint LODMode) =>
        Bindings.BSGeometry.GetRenderableTris(Handle, LODMode);

    /// <summary><c>RE::BSGeometry::GetSegmentData()</c></summary>
    public nint GetSegmentData() =>
        Bindings.BSGeometry.GetSegmentData(Handle);

    /// <summary><c>RE::BSGeometry::IsBSCombinedTriShape()</c></summary>
    public nint IsBSCombinedTriShape() =>
        Bindings.BSGeometry.IsBSCombinedTriShape(Handle);

    /// <summary><c>RE::BSGeometry::IsBSMergeInstancedTriShape()</c></summary>
    public nint IsBSMergeInstancedTriShape() =>
        Bindings.BSGeometry.IsBSMergeInstancedTriShape(Handle);

    /// <summary><c>RE::BSGeometry::IsMultiIndexTriShape()</c></summary>
    public nint IsMultiIndexTriShape() =>
        Bindings.BSGeometry.IsMultiIndexTriShape(Handle);

    /// <summary><c>RE::BSGeometry::SetSegmentData(RE::BSGeometrySegmentData*)</c></summary>
    public void SetSegmentData(nint data) =>
        Bindings.BSGeometry.SetSegmentData(Handle, data);

    /// <summary><c>RE::BSGeometry::UpdatePropertyControllers(RE::NiUpdateData&amp;)</c></summary>
    public void UpdatePropertyControllers(nint data) =>
        Bindings.BSGeometry.UpdatePropertyControllers(Handle, data);
}
