namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::NiStream</c>.</summary>
public sealed class NiStream : CommonLibObject
{
    internal NiStream(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static NiStream? FromHandle(nint address) => address == 0 ? null : new NiStream(address);

    /// <summary><c>RE::NiStream::GetFileName() const</c></summary>
    public NativeValue GetFileName() =>
        Bindings.NiStream.GetFileName(Handle);
}
