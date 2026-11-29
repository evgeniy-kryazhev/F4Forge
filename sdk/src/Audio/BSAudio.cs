namespace F4Forge.Audio;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Resources;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::BSAudio</c>.</summary>
public sealed class BSAudio : CommonLibObject
{
    internal BSAudio(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSAudio? FromHandle(nint address) => address == 0 ? null : new BSAudio(address);

    /// <summary><c>RE::BSAudio::ApplyReverbType(const unsigned char, const RE::BSIReverbType*, unsigned int)</c></summary>
    public void ApplyReverbType(byte unk, BSIReverbType? reverbType, uint tickLength) =>
        Bindings.BSAudio.ApplyReverbType(Handle, unk, reverbType?.Handle ?? 0, tickLength);

    /// <summary><c>RE::BSAudio::CreateMonitor(float)</c></summary>
    public uint CreateMonitor(float amplitude) =>
        Bindings.BSAudio.CreateMonitor(Handle, amplitude);

    /// <summary><c>RE::BSAudio::GetDeviceInfo()</c></summary>
    public void GetDeviceInfo() =>
        Bindings.BSAudio.GetDeviceInfo(Handle);

    /// <summary><c>RE::BSAudio::GetGameSound(const RE::BSResource::ID &amp;)</c></summary>
    public nint GetGameSound(BSResourceID resourceID)
    {
        ArgumentNullException.ThrowIfNull(resourceID);

        return Bindings.BSAudio.GetGameSound(Handle, resourceID.Handle);
    }

    /// <summary><c>RE::BSAudio::GetReceiver(unsigned int)</c></summary>
    public BSAudioMonitorReceiver? GetReceiver(uint monitor)
    {
        var result = Bindings.BSAudio.GetReceiver(Handle, monitor);
        return ShareLifetime(BSAudioMonitorReceiver.FromHandle(result));
    }

    /// <summary><c>RE::BSAudio::GetSystemName()</c></summary>
    public DetailBSFixedStringOfCharAndFalse GetSystemName()
    {
        var result = Bindings.BSAudio.GetSystemName(Handle);
        return ShareLifetime(new DetailBSFixedStringOfCharAndFalse(result));
    }

    /// <summary><c>RE::BSAudio::Init()</c></summary>
    public bool Init() =>
        Bindings.BSAudio.Init(Handle);

    /// <summary><c>RE::BSAudio::Initialize3D()</c></summary>
    public void Initialize3D() =>
        Bindings.BSAudio.Initialize3D(Handle);

    /// <summary><c>RE::BSAudio::ReleaseGameSound(RE::BSGameSound*)</c></summary>
    public void ReleaseGameSound(nint gameSound) =>
        Bindings.BSAudio.ReleaseGameSound(Handle, gameSound);

    /// <summary><c>RE::BSAudio::ReleaseMonitor(unsigned int)</c></summary>
    public void ReleaseMonitor(uint monitor) =>
        Bindings.BSAudio.ReleaseMonitor(Handle, monitor);

    /// <summary><c>RE::BSAudio::Shutdown()</c></summary>
    public void Shutdown() =>
        Bindings.BSAudio.Shutdown(Handle);

    /// <summary><c>RE::BSAudio::nullfunc_40()</c></summary>
    public void Nullfunc40() =>
        Bindings.BSAudio.Nullfunc40(Handle);
}
