namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Geometry;

/// <summary>Typed view of <c>RE::BSMultiBoundShape</c>.</summary>
public sealed class BSMultiBoundShape : CommonLibObject
{
    internal BSMultiBoundShape(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSMultiBoundShape? FromHandle(nint address) => address == 0 ? null : new BSMultiBoundShape(address);

    /// <summary>Views the same native address as its primary NiObject base subobject.</summary>
    public NiObject AsNiObject() => ShareLifetime(new NiObject(Handle));

    /// <summary>Views the same native address as its primary NiRefObject base subobject.</summary>
    public NiRefObject AsNiRefObject() => ShareLifetime(new NiRefObject(Handle));

    /// <summary><c>RE::BSMultiBoundShape::CheckBound(const RE::BSMultiBound*)</c></summary>
    public int CheckBoundOverload2645b62b81aeb632(nint targetBound) =>
        Bindings.BSMultiBoundShape.CheckBoundOverload2645b62b81aeb632(Handle, targetBound);

    /// <summary><c>RE::BSMultiBoundShape::CheckBound(const RE::NiBound*)</c></summary>
    public int CheckBoundOverload8648bb0f2841e34f(nint targetBound) =>
        Bindings.BSMultiBoundShape.CheckBoundOverload8648bb0f2841e34f(Handle, targetBound);

    /// <summary><c>RE::BSMultiBoundShape::CompletelyWithinFrustum(const RE::NiFrustumPlanes*)</c></summary>
    public bool CompletelyWithinFrustum(nint planes) =>
        Bindings.BSMultiBoundShape.CompletelyWithinFrustum(Handle, planes);

    /// <summary><c>RE::BSMultiBoundShape::GetNiBound(RE::NiBound*)</c></summary>
    public bool GetNiBound(nint bound) =>
        Bindings.BSMultiBoundShape.GetNiBound(Handle, bound);

    /// <summary><c>RE::BSMultiBoundShape::GetPointWithin(const RE::NiPoint3*)</c></summary>
    public bool GetPointWithin(NiPoint3? point) =>
        Bindings.BSMultiBoundShape.GetPointWithin(Handle, point?.Handle ?? 0);

    /// <summary><c>RE::BSMultiBoundShape::MoveToWorld(const RE::NiTransform*)</c></summary>
    public bool MoveToWorld(NiTransform? world) =>
        Bindings.BSMultiBoundShape.MoveToWorld(Handle, world?.Handle ?? 0);

    /// <summary><c>RE::BSMultiBoundShape::QMultiBoundRadius()</c></summary>
    public float QMultiBoundRadius() =>
        Bindings.BSMultiBoundShape.QMultiBoundRadius(Handle);

    /// <summary><c>RE::BSMultiBoundShape::QType()</c></summary>
    public int QType() =>
        Bindings.BSMultiBoundShape.QType(Handle);

    /// <summary><c>RE::BSMultiBoundShape::SetCenter(const RE::NiPoint3*)</c></summary>
    public bool SetCenter(NiPoint3? center) =>
        Bindings.BSMultiBoundShape.SetCenter(Handle, center?.Handle ?? 0);

    /// <summary><c>RE::BSMultiBoundShape::WithinFrustum(const RE::NiFrustumPlanes*)</c></summary>
    public bool WithinFrustum(nint planes) =>
        Bindings.BSMultiBoundShape.WithinFrustum(Handle, planes);
}
