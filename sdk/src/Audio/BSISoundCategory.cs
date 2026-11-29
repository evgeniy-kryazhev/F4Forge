namespace F4Forge.Audio;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSISoundCategory</c>.</summary>
public sealed class BSISoundCategory : CommonLibObject
{
    internal BSISoundCategory(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSISoundCategory? FromHandle(nint address) => address == 0 ? null : new BSISoundCategory(address);

    /// <summary><c>RE::BSISoundCategory::CategoryMute() const</c></summary>
    public bool CategoryMute() =>
        Bindings.BSISoundCategory.CategoryMute(Handle);

    /// <summary><c>RE::BSISoundCategory::CategoryPaused() const</c></summary>
    public bool CategoryPaused() =>
        Bindings.BSISoundCategory.CategoryPaused(Handle);

    /// <summary><c>RE::BSISoundCategory::GetBlockSpeedChange() const</c></summary>
    public bool GetBlockSpeedChange() =>
        Bindings.BSISoundCategory.GetBlockSpeedChange(Handle);

    /// <summary><c>RE::BSISoundCategory::GetCategoryAttenuation(RE::BSISoundCategoryUtils::FadeType) const</c></summary>
    public ushort GetCategoryAttenuation(int type) =>
        Bindings.BSISoundCategory.GetCategoryAttenuation(Handle, type);

    /// <summary><c>RE::BSISoundCategory::GetCategoryFrequency() const</c></summary>
    public float GetCategoryFrequency() =>
        Bindings.BSISoundCategory.GetCategoryFrequency(Handle);

    /// <summary><c>RE::BSISoundCategory::GetCategoryVolume() const</c></summary>
    public float GetCategoryVolume() =>
        Bindings.BSISoundCategory.GetCategoryVolume(Handle);

    /// <summary><c>RE::BSISoundCategory::GetDebugID() const</c></summary>
    public nint GetDebugID() =>
        Bindings.BSISoundCategory.GetDebugID(Handle);

    /// <summary><c>RE::BSISoundCategory::GetMinFrequencyMult() const</c></summary>
    public float GetMinFrequencyMult() =>
        Bindings.BSISoundCategory.GetMinFrequencyMult(Handle);

    /// <summary><c>RE::BSISoundCategory::GetSkipOPMOverrides() const</c></summary>
    public bool GetSkipOPMOverrides() =>
        Bindings.BSISoundCategory.GetSkipOPMOverrides(Handle);

    /// <summary><c>RE::BSISoundCategory::Matches(RE::BSISoundCategory*, bool) const</c></summary>
    public bool Matches(BSISoundCategory? toCheck, bool exclusive) =>
        Bindings.BSISoundCategory.Matches(Handle, toCheck?.Handle ?? 0, exclusive);

    /// <summary><c>RE::BSISoundCategory::SetCategoryAttenuation(RE::BSISoundCategoryUtils::FadeType, unsigned short)</c></summary>
    public void SetCategoryAttenuation(int type, ushort attenuation) =>
        Bindings.BSISoundCategory.SetCategoryAttenuation(Handle, type, attenuation);

    /// <summary><c>RE::BSISoundCategory::SetCategoryFrequency(float)</c></summary>
    public void SetCategoryFrequency(float newFreq) =>
        Bindings.BSISoundCategory.SetCategoryFrequency(Handle, newFreq);

    /// <summary><c>RE::BSISoundCategory::SetCategoryMute(bool, bool)</c></summary>
    public void SetCategoryMute(bool mute, bool exclusive) =>
        Bindings.BSISoundCategory.SetCategoryMute(Handle, mute, exclusive);

    /// <summary><c>RE::BSISoundCategory::SetCategoryPaused(bool, bool)</c></summary>
    public void SetCategoryPaused(bool paused, bool exclusive) =>
        Bindings.BSISoundCategory.SetCategoryPaused(Handle, paused, exclusive);

    /// <summary><c>RE::BSISoundCategory::SetCategoryVolume(float)</c></summary>
    public void SetCategoryVolume(float newVolume) =>
        Bindings.BSISoundCategory.SetCategoryVolume(Handle, newVolume);
}
