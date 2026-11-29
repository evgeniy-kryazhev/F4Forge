namespace F4Forge.Scripting;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Resources;

/// <summary>Typed view of <c>RE::BSScript::IHandleReaderWriter</c>.</summary>
public sealed class BSScriptIHandleReaderWriter : CommonLibObject
{
    internal BSScriptIHandleReaderWriter(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSScriptIHandleReaderWriter? FromHandle(nint address) => address == 0 ? null : new BSScriptIHandleReaderWriter(address);

    /// <summary><c>RE::BSScript::IHandleReaderWriter::GetHandleVersion() const</c></summary>
    public ushort GetHandleVersion() =>
        Bindings.BSScriptIHandleReaderWriter.GetHandleVersion(Handle);

    /// <summary><c>RE::BSScript::IHandleReaderWriter::ReadHandle(const RE::BSStorage&amp;, unsigned long long &amp;) const</c></summary>
    public unsafe bool ReadHandle(BSStorage storage, ref ulong arg1)
    {
        ArgumentNullException.ThrowIfNull(storage);

        fixed (ulong* arg1Pointer = &arg1)
        {
            return Bindings.BSScriptIHandleReaderWriter.ReadHandle(Handle, storage.Handle, (nint)arg1Pointer);
        }
    }

    /// <summary><c>RE::BSScript::IHandleReaderWriter::ReadHandleNoRemap(const RE::BSStorage&amp;, unsigned long long &amp;) const</c></summary>
    public unsafe bool ReadHandleNoRemap(BSStorage storage, ref ulong arg1)
    {
        ArgumentNullException.ThrowIfNull(storage);

        fixed (ulong* arg1Pointer = &arg1)
        {
            return Bindings.BSScriptIHandleReaderWriter.ReadHandleNoRemap(Handle, storage.Handle, (nint)arg1Pointer);
        }
    }

    /// <summary><c>RE::BSScript::IHandleReaderWriter::WriteHandle(RE::BSStorage&amp;, unsigned long long) const</c></summary>
    public bool WriteHandle(BSStorage storage, ulong arg1)
    {
        ArgumentNullException.ThrowIfNull(storage);

        return Bindings.BSScriptIHandleReaderWriter.WriteHandle(Handle, storage.Handle, arg1);
    }
}
