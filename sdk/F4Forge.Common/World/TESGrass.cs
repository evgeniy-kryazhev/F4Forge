namespace F4Forge.World;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::TESGrass</c>.</summary>
public sealed class TESGrass : CommonLibObject, IGameForm<TESGrass>
{
    internal TESGrass(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TESGrass? FromHandle(nint address) => address == 0 ? null : new TESGrass(address);

    /// <summary>Views the same native address as its primary TESBoundObject base subobject.</summary>
    public TESBoundObject AsTESBoundObject() => ShareLifetime(new TESBoundObject(Handle));

    /// <summary>Views the same native address as its primary TESObject base subobject.</summary>
    public TESObject AsTESObject() => ShareLifetime(new TESObject(Handle));

    /// <summary>Views the same native address as its primary TESForm base subobject.</summary>
    public TESForm AsTESForm() => ShareLifetime(new TESForm(Handle));

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary>The native form record type used for typed game and mod lookup.</summary>
    public static int FormTypeId => 0x27;

    /// <summary><c>RE::TESGrass::GetColorRange() const</c></summary>
    public float GetColorRange() =>
        Bindings.TESGrass.GetColorRange(Handle);

    /// <summary><c>RE::TESGrass::GetDensity() const</c></summary>
    public sbyte GetDensity() =>
        Bindings.TESGrass.GetDensity(Handle);

    /// <summary><c>RE::TESGrass::GetDistanceFromWaterLevel() const</c></summary>
    public ushort GetDistanceFromWaterLevel() =>
        Bindings.TESGrass.GetDistanceFromWaterLevel(Handle);

    /// <summary><c>RE::TESGrass::GetFitToSlope() const</c></summary>
    public bool GetFitToSlope() =>
        Bindings.TESGrass.GetFitToSlope(Handle);

    /// <summary><c>RE::TESGrass::GetHeightRange() const</c></summary>
    public float GetHeightRange() =>
        Bindings.TESGrass.GetHeightRange(Handle);

    /// <summary><c>RE::TESGrass::GetMaxSlope() const</c></summary>
    public float GetMaxSlope() =>
        Bindings.TESGrass.GetMaxSlope(Handle);

    /// <summary><c>RE::TESGrass::GetMaxSlopeDegrees() const</c></summary>
    public sbyte GetMaxSlopeDegrees() =>
        Bindings.TESGrass.GetMaxSlopeDegrees(Handle);

    /// <summary><c>RE::TESGrass::GetMinSlope() const</c></summary>
    public float GetMinSlope() =>
        Bindings.TESGrass.GetMinSlope(Handle);

    /// <summary><c>RE::TESGrass::GetMinSlopeDegrees() const</c></summary>
    public sbyte GetMinSlopeDegrees() =>
        Bindings.TESGrass.GetMinSlopeDegrees(Handle);

    /// <summary><c>RE::TESGrass::GetPositionRange() const</c></summary>
    public float GetPositionRange() =>
        Bindings.TESGrass.GetPositionRange(Handle);

    /// <summary><c>RE::TESGrass::GetUnderwaterState() const</c></summary>
    public int GetUnderwaterState() =>
        Bindings.TESGrass.GetUnderwaterState(Handle);

    /// <summary><c>RE::TESGrass::GetUniformScaling() const</c></summary>
    public bool GetUniformScaling() =>
        Bindings.TESGrass.GetUniformScaling(Handle);

    /// <summary><c>RE::TESGrass::GetVertexLighting() const</c></summary>
    public bool GetVertexLighting() =>
        Bindings.TESGrass.GetVertexLighting(Handle);

    /// <summary><c>RE::TESGrass::GetWavePeriod() const</c></summary>
    public float GetWavePeriod() =>
        Bindings.TESGrass.GetWavePeriod(Handle);

    /// <summary><c>RE::TESGrass::SetColorRange(float)</c></summary>
    public bool SetColorRange(float range) =>
        Bindings.TESGrass.SetColorRange(Handle, range);

    /// <summary><c>RE::TESGrass::SetDensity(signed char)</c></summary>
    public bool SetDensity(sbyte density) =>
        Bindings.TESGrass.SetDensity(Handle, density);

    /// <summary><c>RE::TESGrass::SetDistanceFromWaterLevel(const unsigned short)</c></summary>
    public void SetDistanceFromWaterLevel(ushort distanceFromWaterLevel) =>
        Bindings.TESGrass.SetDistanceFromWaterLevel(Handle, distanceFromWaterLevel);

    /// <summary><c>RE::TESGrass::SetFitToSlope(bool) const</c></summary>
    public void SetFitToSlope(bool flag) =>
        Bindings.TESGrass.SetFitToSlope(Handle, flag);

    /// <summary><c>RE::TESGrass::SetHeightRange(float)</c></summary>
    public bool SetHeightRange(float range) =>
        Bindings.TESGrass.SetHeightRange(Handle, range);

    /// <summary><c>RE::TESGrass::SetMaxSlopeDegrees(signed char)</c></summary>
    public bool SetMaxSlopeDegrees(sbyte maxSlopeDegrees) =>
        Bindings.TESGrass.SetMaxSlopeDegrees(Handle, maxSlopeDegrees);

    /// <summary><c>RE::TESGrass::SetMinSlopeDegrees(signed char)</c></summary>
    public bool SetMinSlopeDegrees(sbyte minSlopeDegrees) =>
        Bindings.TESGrass.SetMinSlopeDegrees(Handle, minSlopeDegrees);

    /// <summary><c>RE::TESGrass::SetPositionRange(float)</c></summary>
    public bool SetPositionRange(float range) =>
        Bindings.TESGrass.SetPositionRange(Handle, range);

    /// <summary><c>RE::TESGrass::SetUnderwaterState(RE::TESGrass::GRASS_WATER_STATE)</c></summary>
    public void SetUnderwaterState(int underwater) =>
        Bindings.TESGrass.SetUnderwaterState(Handle, underwater);

    /// <summary><c>RE::TESGrass::SetUniformScaling(bool)</c></summary>
    public void SetUniformScaling(bool flag) =>
        Bindings.TESGrass.SetUniformScaling(Handle, flag);

    /// <summary><c>RE::TESGrass::SetVertexLighting(bool)</c></summary>
    public void SetVertexLighting(bool flag) =>
        Bindings.TESGrass.SetVertexLighting(Handle, flag);

    /// <summary><c>RE::TESGrass::SetWavePeriod(float)</c></summary>
    public bool SetWavePeriod(float period) =>
        Bindings.TESGrass.SetWavePeriod(Handle, period);
}
