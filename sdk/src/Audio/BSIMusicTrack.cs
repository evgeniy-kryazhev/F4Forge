namespace F4Forge.Audio;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSIMusicTrack</c>.</summary>
public sealed class BSIMusicTrack : CommonLibObject
{
    internal BSIMusicTrack(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSIMusicTrack? FromHandle(nint address) => address == 0 ? null : new BSIMusicTrack(address);

    /// <summary><c>RE::BSIMusicTrack::DoClearDucking()</c></summary>
    public void DoClearDucking() =>
        Bindings.BSIMusicTrack.DoClearDucking(Handle);

    /// <summary><c>RE::BSIMusicTrack::DoFinish(bool, float)</c></summary>
    public void DoFinish(bool immediate, float fadeTime) =>
        Bindings.BSIMusicTrack.DoFinish(Handle, immediate, fadeTime);

    /// <summary><c>RE::BSIMusicTrack::DoPause()</c></summary>
    public void DoPause() =>
        Bindings.BSIMusicTrack.DoPause(Handle);

    /// <summary><c>RE::BSIMusicTrack::DoPlay()</c></summary>
    public void DoPlay() =>
        Bindings.BSIMusicTrack.DoPlay(Handle);

    /// <summary><c>RE::BSIMusicTrack::DoSetDuckingAttenuation(unsigned short)</c></summary>
    public void DoSetDuckingAttenuation(ushort ducking) =>
        Bindings.BSIMusicTrack.DoSetDuckingAttenuation(Handle, ducking);

    /// <summary><c>RE::BSIMusicTrack::DoUpdate()</c></summary>
    public void DoUpdate() =>
        Bindings.BSIMusicTrack.DoUpdate(Handle);

    /// <summary><c>RE::BSIMusicTrack::GetDurationImpl() const</c></summary>
    public float GetDurationImpl() =>
        Bindings.BSIMusicTrack.GetDurationImpl(Handle);

    /// <summary><c>RE::BSIMusicTrack::GetMusicStatus() const</c></summary>
    public int GetMusicStatus() =>
        Bindings.BSIMusicTrack.GetMusicStatus(Handle);

    /// <summary><c>RE::BSIMusicTrack::GetType() const</c></summary>
    public uint GetNativeType() =>
        Bindings.BSIMusicTrack.GetType(Handle);

    /// <summary><c>RE::BSIMusicTrack::TestCanPlay() const</c></summary>
    public bool TestCanPlay() =>
        Bindings.BSIMusicTrack.TestCanPlay(Handle);
}
