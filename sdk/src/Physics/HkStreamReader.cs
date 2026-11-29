namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::hkStreamReader</c>.</summary>
public sealed class HkStreamReader : CommonLibObject
{
    internal HkStreamReader(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static HkStreamReader? FromHandle(nint address) => address == 0 ? null : new HkStreamReader(address);

    /// <summary><c>RE::hkStreamReader::IsOk()</c></summary>
    public OwnedValue<HkBool> IsOk()
    {
        var result = Bindings.HkStreamReader.IsOk(Handle);
        return OwnedValue<HkBool>.Create(result, static address => new HkBool(address));
    }

    /// <summary><c>RE::hkStreamReader::IsSeekTellSupported()</c></summary>
    public HkSeekableStreamReader? IsSeekTellSupported()
    {
        var result = Bindings.HkStreamReader.IsSeekTellSupported(Handle);
        return ShareLifetime(HkSeekableStreamReader.FromHandle(result));
    }

    /// <summary><c>RE::hkStreamReader::Peek(void *, int)</c></summary>
    public int Peek(nint buffer, int numBytes) =>
        Bindings.HkStreamReader.Peek(Handle, buffer, numBytes);

    /// <summary><c>RE::hkStreamReader::Read(void *, int)</c></summary>
    public int Read(nint buffer, int numBytes) =>
        Bindings.HkStreamReader.Read(Handle, buffer, numBytes);

    /// <summary><c>RE::hkStreamReader::Skip(int)</c></summary>
    public int Skip(int numBytes) =>
        Bindings.HkStreamReader.Skip(Handle, numBytes);
}
