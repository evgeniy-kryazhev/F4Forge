namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::hkSeekableStreamReader</c>.</summary>
public sealed class HkSeekableStreamReader : CommonLibObject
{
    internal HkSeekableStreamReader(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static HkSeekableStreamReader? FromHandle(nint address) => address == 0 ? null : new HkSeekableStreamReader(address);

    /// <summary><c>RE::hkSeekableStreamReader::Seek(int, RE::hkSeekableStreamReader::SeekWhence)</c></summary>
    public OwnedValue<HkResult> Seek(int numBytes, int whence)
    {
        var result = Bindings.HkSeekableStreamReader.Seek(Handle, numBytes, whence);
        return OwnedValue<HkResult>.Create(result, static address => new HkResult(address));
    }

    /// <summary><c>RE::hkSeekableStreamReader::Tell()</c></summary>
    public int Tell() =>
        Bindings.HkSeekableStreamReader.Tell(Handle);
}
