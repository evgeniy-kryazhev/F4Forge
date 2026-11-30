namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::hkStreamWriter</c>.</summary>
public sealed class HkStreamWriter : CommonLibObject
{
    internal HkStreamWriter(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static HkStreamWriter? FromHandle(nint address) => address == 0 ? null : new HkStreamWriter(address);

    /// <summary><c>RE::hkStreamWriter::Flush()</c></summary>
    public void Flush() =>
        Bindings.HkStreamWriter.Flush(Handle);

    /// <summary><c>RE::hkStreamWriter::IsBuffered()</c></summary>
    public OwnedValue<HkBool> IsBuffered()
    {
        var result = Bindings.HkStreamWriter.IsBuffered(Handle);
        return OwnedValue<HkBool>.Create(result, static address => new HkBool(address));
    }

    /// <summary><c>RE::hkStreamWriter::IsOk()</c></summary>
    public OwnedValue<HkBool> IsOk()
    {
        var result = Bindings.HkStreamWriter.IsOk(Handle);
        return OwnedValue<HkBool>.Create(result, static address => new HkBool(address));
    }

    /// <summary><c>RE::hkStreamWriter::Seek(int, RE::hkSeekableStreamReader::SeekWhence)</c></summary>
    public OwnedValue<HkResult> Seek(int offset, int whence)
    {
        var result = Bindings.HkStreamWriter.Seek(Handle, offset, whence);
        return OwnedValue<HkResult>.Create(result, static address => new HkResult(address));
    }

    /// <summary><c>RE::hkStreamWriter::SeekTellSupported()</c></summary>
    public OwnedValue<HkBool> SeekTellSupported()
    {
        var result = Bindings.HkStreamWriter.SeekTellSupported(Handle);
        return OwnedValue<HkBool>.Create(result, static address => new HkBool(address));
    }

    /// <summary><c>RE::hkStreamWriter::Tell()</c></summary>
    public int Tell() =>
        Bindings.HkStreamWriter.Tell(Handle);

    /// <summary><c>RE::hkStreamWriter::Write(const void *, int)</c></summary>
    public int Write(nint buffer, int numBytes) =>
        Bindings.HkStreamWriter.Write(Handle, buffer, numBytes);
}
