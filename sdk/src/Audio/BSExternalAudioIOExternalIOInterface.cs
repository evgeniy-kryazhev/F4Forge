namespace F4Forge.Audio;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Resources;

/// <summary>Typed view of <c>RE::BSExternalAudioIO::ExternalIOInterface</c>.</summary>
public sealed class BSExternalAudioIOExternalIOInterface : CommonLibObject
{
    internal BSExternalAudioIOExternalIOInterface(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSExternalAudioIOExternalIOInterface? FromHandle(nint address) => address == 0 ? null : new BSExternalAudioIOExternalIOInterface(address);

    /// <summary><c>RE::BSExternalAudioIO::ExternalIOInterface::Request(const RE::BSResource::ID *, RE::BSExternalAudioIO::ExternalLoad **)</c></summary>
    public uint Request(BSResourceID? arg0, nint arg1) =>
        Bindings.BSExternalAudioIOExternalIOInterface.Request(Handle, arg0?.Handle ?? 0, arg1);
}
