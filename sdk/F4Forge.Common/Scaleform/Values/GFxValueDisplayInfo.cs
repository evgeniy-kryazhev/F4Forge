namespace F4Forge.Scaleform.Values;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>Scaleform::GFx::Value::DisplayInfo</c>.</summary>
public sealed class GFxValueDisplayInfo : CommonLibObject
{
    internal GFxValueDisplayInfo(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static GFxValueDisplayInfo? FromHandle(nint address) => address == 0 ? null : new GFxValueDisplayInfo(address);

    /// <summary><c>Scaleform::GFx::Value::DisplayInfo::DisplayInfo()</c></summary>
    public static OwnedValue<GFxValueDisplayInfo> Create() =>
        OwnedValue<GFxValueDisplayInfo>.Create(Bindings.Scaleform.GFxValueDisplayInfo.CreateOverload33a6313174c76e3c(), static address => new GFxValueDisplayInfo(address));

    /// <summary><c>Scaleform::GFx::Value::DisplayInfo::GetAlpha() const</c></summary>
    public double GetAlpha() =>
        Bindings.Scaleform.GFxValueDisplayInfo.GetAlpha(Handle);

    /// <summary><c>Scaleform::GFx::Value::DisplayInfo::GetEdgeAAMode() const</c></summary>
    public NativeEnums.Scaleform__Render__EdgeAAMode GetEdgeAAMode() =>
        (NativeEnums.Scaleform__Render__EdgeAAMode)Bindings.Scaleform.GFxValueDisplayInfo.GetEdgeAAMode(Handle);

    /// <summary><c>Scaleform::GFx::Value::DisplayInfo::GetFOV() const</c></summary>
    public double GetFOV() =>
        Bindings.Scaleform.GFxValueDisplayInfo.GetFOV(Handle);

    /// <summary><c>Scaleform::GFx::Value::DisplayInfo::GetProjectionMatrix3D() const</c></summary>
    public nint GetProjectionMatrix3D() =>
        Bindings.Scaleform.GFxValueDisplayInfo.GetProjectionMatrix3D(Handle);

    /// <summary><c>Scaleform::GFx::Value::DisplayInfo::GetRotation() const</c></summary>
    public double GetRotation() =>
        Bindings.Scaleform.GFxValueDisplayInfo.GetRotation(Handle);

    /// <summary><c>Scaleform::GFx::Value::DisplayInfo::GetViewMatrix3D() const</c></summary>
    public nint GetViewMatrix3D() =>
        Bindings.Scaleform.GFxValueDisplayInfo.GetViewMatrix3D(Handle);

    /// <summary><c>Scaleform::GFx::Value::DisplayInfo::GetVisible() const</c></summary>
    public bool GetVisible() =>
        Bindings.Scaleform.GFxValueDisplayInfo.GetVisible(Handle);

    /// <summary><c>Scaleform::GFx::Value::DisplayInfo::GetX() const</c></summary>
    public double GetX() =>
        Bindings.Scaleform.GFxValueDisplayInfo.GetX(Handle);

    /// <summary><c>Scaleform::GFx::Value::DisplayInfo::GetXRotation() const</c></summary>
    public double GetXRotation() =>
        Bindings.Scaleform.GFxValueDisplayInfo.GetXRotation(Handle);

    /// <summary><c>Scaleform::GFx::Value::DisplayInfo::GetXScale() const</c></summary>
    public double GetXScale() =>
        Bindings.Scaleform.GFxValueDisplayInfo.GetXScale(Handle);

    /// <summary><c>Scaleform::GFx::Value::DisplayInfo::GetY() const</c></summary>
    public double GetY() =>
        Bindings.Scaleform.GFxValueDisplayInfo.GetY(Handle);

    /// <summary><c>Scaleform::GFx::Value::DisplayInfo::GetYRotation() const</c></summary>
    public double GetYRotation() =>
        Bindings.Scaleform.GFxValueDisplayInfo.GetYRotation(Handle);

    /// <summary><c>Scaleform::GFx::Value::DisplayInfo::GetYScale() const</c></summary>
    public double GetYScale() =>
        Bindings.Scaleform.GFxValueDisplayInfo.GetYScale(Handle);

    /// <summary><c>Scaleform::GFx::Value::DisplayInfo::GetZ() const</c></summary>
    public double GetZ() =>
        Bindings.Scaleform.GFxValueDisplayInfo.GetZ(Handle);

    /// <summary><c>Scaleform::GFx::Value::DisplayInfo::GetZScale() const</c></summary>
    public double GetZScale() =>
        Bindings.Scaleform.GFxValueDisplayInfo.GetZScale(Handle);

    /// <summary><c>Scaleform::GFx::Value::DisplayInfo::SetAlpha(double)</c></summary>
    public void SetAlpha(double alpha) =>
        Bindings.Scaleform.GFxValueDisplayInfo.SetAlpha(Handle, alpha);

    /// <summary><c>Scaleform::GFx::Value::DisplayInfo::SetEdgeAAMode(Scaleform::Render::EdgeAAMode)</c></summary>
    public void SetEdgeAAMode(NativeEnums.Scaleform__Render__EdgeAAMode mode) =>
        Bindings.Scaleform.GFxValueDisplayInfo.SetEdgeAAMode(Handle, (int)mode);

    /// <summary><c>Scaleform::GFx::Value::DisplayInfo::SetFOV(double)</c></summary>
    public void SetFOV(double fov) =>
        Bindings.Scaleform.GFxValueDisplayInfo.SetFOV(Handle, fov);

    /// <summary><c>Scaleform::GFx::Value::DisplayInfo::SetProjectionMatrix3D(const Scaleform::Render::Matrix4x4&lt;float&gt; *)</c></summary>
    public void SetProjectionMatrix3D(nint matrix) =>
        Bindings.Scaleform.GFxValueDisplayInfo.SetProjectionMatrix3D(Handle, matrix);

    /// <summary><c>Scaleform::GFx::Value::DisplayInfo::SetRotation(double)</c></summary>
    public void SetRotation(double rotation) =>
        Bindings.Scaleform.GFxValueDisplayInfo.SetRotation(Handle, rotation);

    /// <summary><c>Scaleform::GFx::Value::DisplayInfo::SetViewMatrix3D(const Scaleform::Render::Matrix3x4&lt;float&gt; *)</c></summary>
    public void SetViewMatrix3D(nint matrix) =>
        Bindings.Scaleform.GFxValueDisplayInfo.SetViewMatrix3D(Handle, matrix);

    /// <summary><c>Scaleform::GFx::Value::DisplayInfo::SetVisible(bool)</c></summary>
    public void SetVisible(bool visible) =>
        Bindings.Scaleform.GFxValueDisplayInfo.SetVisible(Handle, visible);

    /// <summary><c>Scaleform::GFx::Value::DisplayInfo::SetX(double)</c></summary>
    public void SetX(double x) =>
        Bindings.Scaleform.GFxValueDisplayInfo.SetX(Handle, x);

    /// <summary><c>Scaleform::GFx::Value::DisplayInfo::SetXRotation(double)</c></summary>
    public void SetXRotation(double xRotation) =>
        Bindings.Scaleform.GFxValueDisplayInfo.SetXRotation(Handle, xRotation);

    /// <summary><c>Scaleform::GFx::Value::DisplayInfo::SetXScale(double)</c></summary>
    public void SetXScale(double xScale) =>
        Bindings.Scaleform.GFxValueDisplayInfo.SetXScale(Handle, xScale);

    /// <summary><c>Scaleform::GFx::Value::DisplayInfo::SetY(double)</c></summary>
    public void SetY(double y) =>
        Bindings.Scaleform.GFxValueDisplayInfo.SetY(Handle, y);

    /// <summary><c>Scaleform::GFx::Value::DisplayInfo::SetYRotation(double)</c></summary>
    public void SetYRotation(double yRotation) =>
        Bindings.Scaleform.GFxValueDisplayInfo.SetYRotation(Handle, yRotation);

    /// <summary><c>Scaleform::GFx::Value::DisplayInfo::SetYScale(double)</c></summary>
    public void SetYScale(double yScale) =>
        Bindings.Scaleform.GFxValueDisplayInfo.SetYScale(Handle, yScale);

    /// <summary><c>Scaleform::GFx::Value::DisplayInfo::SetZ(double)</c></summary>
    public void SetZ(double z) =>
        Bindings.Scaleform.GFxValueDisplayInfo.SetZ(Handle, z);

    /// <summary><c>Scaleform::GFx::Value::DisplayInfo::SetZScale(double)</c></summary>
    public void SetZScale(double zScale) =>
        Bindings.Scaleform.GFxValueDisplayInfo.SetZScale(Handle, zScale);
}
