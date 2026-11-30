namespace F4Forge.Forms;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::TESFile</c>.</summary>
public sealed class TESFile : CommonLibObject
{
    internal TESFile(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TESFile? FromHandle(nint address) => address == 0 ? null : new TESFile(address);

    /// <summary><c>RE::TESFile::CloseTES(bool)</c></summary>
    public bool CloseTES(bool forceClose) =>
        Bindings.TESFile.CloseTES(Handle, forceClose);

    /// <summary><c>RE::TESFile::GetChunkData(char *)</c></summary>
    public bool GetChunkData(nint data) =>
        Bindings.TESFile.GetChunkDataOverloadf85f3543a813a93c(Handle, data);

    /// <summary><c>RE::TESFile::GetChunkData(void *, unsigned int)</c></summary>
    public bool GetChunkData(nint data, uint maxSize) =>
        Bindings.TESFile.GetChunkDataOverload35e1848eb19a5c5c(Handle, data, maxSize);

    /// <summary><c>RE::TESFile::GetCompileIndex() const</c></summary>
    public byte GetCompileIndex() =>
        Bindings.TESFile.GetCompileIndex(Handle);

    /// <summary><c>RE::TESFile::GetFilename() const</c></summary>
    public NativeValue GetFilename() =>
        Bindings.TESFile.GetFilename(Handle);

    /// <summary><c>RE::TESFile::GetSmallFileCompileIndex() const</c></summary>
    public ushort GetSmallFileCompileIndex() =>
        Bindings.TESFile.GetSmallFileCompileIndex(Handle);

    /// <summary><c>RE::TESFile::GetTESChunk()</c></summary>
    public uint GetTESChunk() =>
        Bindings.TESFile.GetTESChunk(Handle);

    /// <summary><c>RE::TESFile::IsActive() const</c></summary>
    public bool IsActive() =>
        Bindings.TESFile.IsActive(Handle);

    /// <summary><c>RE::TESFile::IsFormInMod(unsigned int) const</c></summary>
    public bool IsFormInMod(uint formID) =>
        Bindings.TESFile.IsFormInMod(Handle, formID);

    /// <summary><c>RE::TESFile::IsLight() const</c></summary>
    public bool IsLight() =>
        Bindings.TESFile.IsLight(Handle);

    /// <summary><c>RE::TESFile::NextChunk()</c></summary>
    public bool NextChunk() =>
        Bindings.TESFile.NextChunk(Handle);

    /// <summary><c>RE::TESFile::NextForm(bool)</c></summary>
    public bool NextForm(bool skipIgnored) =>
        Bindings.TESFile.NextForm(Handle, skipIgnored);

    /// <summary><c>RE::TESFile::NextGroup()</c></summary>
    public bool NextGroup() =>
        Bindings.TESFile.NextGroup(Handle);

    /// <summary><c>RE::TESFile::OpenTES(RE::NiFile::OpenMode, bool)</c></summary>
    public bool OpenTES(int accessMode, bool @lock) =>
        Bindings.TESFile.OpenTESOverload39b99f7897da70a2(Handle, accessMode, @lock);

    /// <summary><c>RE::TESFile::OpenTES(char *, const char *, RE::NiFile::OpenMode, bool)</c></summary>
    public bool OpenTES(nint path, nint filename, int accessMode, bool @lock) =>
        Bindings.TESFile.OpenTESOverload2127a6aa406aaf87(Handle, path, filename, accessMode, @lock);
}
