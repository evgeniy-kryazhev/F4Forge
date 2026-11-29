namespace F4Forge.Audio;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Geometry;
using F4Forge.Rendering;

/// <summary>Typed view of <c>RE::BSSoundHandle</c>.</summary>
public sealed class BSSoundHandle : CommonLibObject
{
    internal BSSoundHandle(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSSoundHandle? FromHandle(nint address) => address == 0 ? null : new BSSoundHandle(address);

    /// <summary><c>RE::BSSoundHandle::ClearFollowedObject()</c></summary>
    public void ClearFollowedObject() =>
        Bindings.BSSoundHandle.ClearFollowedObject(Handle);

    /// <summary><c>RE::BSSoundHandle::FadeInPlay(unsigned short)</c></summary>
    public bool FadeInPlay(ushort milliseconds) =>
        Bindings.BSSoundHandle.FadeInPlay(Handle, milliseconds);

    /// <summary><c>RE::BSSoundHandle::FadeOutAndRelease(unsigned short)</c></summary>
    public bool FadeOutAndRelease(ushort milliseconds) =>
        Bindings.BSSoundHandle.FadeOutAndRelease(Handle, milliseconds);

    /// <summary><c>RE::BSSoundHandle::FadeTo(const unsigned short, const unsigned short)</c></summary>
    public bool FadeTo(ushort targetAttenuation, ushort milliseconds) =>
        Bindings.BSSoundHandle.FadeTo(Handle, targetAttenuation, milliseconds);

    /// <summary><c>RE::BSSoundHandle::GetDuration()</c></summary>
    public ulong GetDuration() =>
        Bindings.BSSoundHandle.GetDuration(Handle);

    /// <summary><c>RE::BSSoundHandle::IsEnvelopeLoop()</c></summary>
    public bool IsEnvelopeLoop() =>
        Bindings.BSSoundHandle.IsEnvelopeLoop(Handle);

    /// <summary><c>RE::BSSoundHandle::IsPaused()</c></summary>
    public bool IsPaused() =>
        Bindings.BSSoundHandle.IsPaused(Handle);

    /// <summary><c>RE::BSSoundHandle::IsPlaying() const</c></summary>
    public bool IsPlaying() =>
        Bindings.BSSoundHandle.IsPlaying(Handle);

    /// <summary><c>RE::BSSoundHandle::IsValid()</c></summary>
    public bool IsValid() =>
        Bindings.BSSoundHandle.IsValid(Handle);

    /// <summary><c>RE::BSSoundHandle::Pause()</c></summary>
    public bool Pause() =>
        Bindings.BSSoundHandle.Pause(Handle);

    /// <summary><c>RE::BSSoundHandle::Play()</c></summary>
    public bool Play() =>
        Bindings.BSSoundHandle.Play(Handle);

    /// <summary><c>RE::BSSoundHandle::PlayAfter(const unsigned long long)</c></summary>
    public bool PlayAfter(ulong delay) =>
        Bindings.BSSoundHandle.PlayAfter(Handle, delay);

    /// <summary><c>RE::BSSoundHandle::SetFrequency(float)</c></summary>
    public bool SetFrequency(float frequency) =>
        Bindings.BSSoundHandle.SetFrequency(Handle, frequency);

    /// <summary><c>RE::BSSoundHandle::SetFrequencyVariance(const unsigned char)</c></summary>
    public bool SetFrequencyVariance(byte variance) =>
        Bindings.BSSoundHandle.SetFrequencyVariance(Handle, variance);

    /// <summary><c>RE::BSSoundHandle::SetObjectToFollow(const RE::NiAVObject*)</c></summary>
    public void SetObjectToFollow(NiAVObject? @object) =>
        Bindings.BSSoundHandle.SetObjectToFollow(Handle, @object?.Handle ?? 0);

    /// <summary><c>RE::BSSoundHandle::SetOutputModel(const RE::BSISoundOutputModel*)</c></summary>
    public bool SetOutputModel(BSISoundOutputModel? outputModel) =>
        Bindings.BSSoundHandle.SetOutputModel(Handle, outputModel?.Handle ?? 0);

    /// <summary><c>RE::BSSoundHandle::SetPosition(const RE::NiPoint3&amp;)</c></summary>
    public bool SetPosition(NiPoint3 position)
    {
        ArgumentNullException.ThrowIfNull(position);

        return Bindings.BSSoundHandle.SetPosition(Handle, position.Handle);
    }

    /// <summary><c>RE::BSSoundHandle::SetStaticAttenuation(const unsigned short)</c></summary>
    public bool SetStaticAttenuation(ushort attenuation) =>
        Bindings.BSSoundHandle.SetStaticAttenuation(Handle, attenuation);

    /// <summary><c>RE::BSSoundHandle::Stop()</c></summary>
    public bool Stop() =>
        Bindings.BSSoundHandle.Stop(Handle);
}
