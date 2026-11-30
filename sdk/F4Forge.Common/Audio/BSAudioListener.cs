namespace F4Forge.Audio;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Geometry;

/// <summary>Typed view of <c>RE::BSAudioListener</c>.</summary>
public sealed class BSAudioListener : CommonLibObject
{
    internal BSAudioListener(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSAudioListener? FromHandle(nint address) => address == 0 ? null : new BSAudioListener(address);

    /// <summary><c>RE::BSAudioListener::Reset(float)</c></summary>
    public void Reset(float @value) =>
        Bindings.BSAudioListener.Reset(Handle, @value);

    /// <summary><c>RE::BSAudioListener::SetPosition(const RE::NiPoint3&amp;)</c></summary>
    public void SetPosition(NiPoint3 pos)
    {
        ArgumentNullException.ThrowIfNull(pos);

        Bindings.BSAudioListener.SetPosition(Handle, pos.Handle);
    }
}
