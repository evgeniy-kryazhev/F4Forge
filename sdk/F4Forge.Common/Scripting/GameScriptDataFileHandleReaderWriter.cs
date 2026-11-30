namespace F4Forge.Scripting;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Resources;

/// <summary>Typed view of <c>RE::GameScript::DataFileHandleReaderWriter</c>.</summary>
public sealed class GameScriptDataFileHandleReaderWriter : CommonLibObject
{
    internal GameScriptDataFileHandleReaderWriter(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static GameScriptDataFileHandleReaderWriter? FromHandle(nint address) => address == 0 ? null : new GameScriptDataFileHandleReaderWriter(address);

    /// <summary><c>RE::GameScript::DataFileHandleReaderWriter::ReadFormID(const RE::BSStorage&amp;, unsigned int &amp;) const</c></summary>
    public unsafe bool ReadFormID(BSStorage storage, ref uint arg1)
    {
        ArgumentNullException.ThrowIfNull(storage);

        fixed (uint* arg1Pointer = &arg1)
        {
            return Bindings.GameScriptDataFileHandleReaderWriter.ReadFormID(Handle, storage.Handle, (nint)arg1Pointer);
        }
    }

    /// <summary><c>RE::GameScript::DataFileHandleReaderWriter::WriteFormID(RE::BSStorage&amp;, unsigned int) const</c></summary>
    public bool WriteFormID(BSStorage storage, uint arg1)
    {
        ArgumentNullException.ThrowIfNull(storage);

        return Bindings.GameScriptDataFileHandleReaderWriter.WriteFormID(Handle, storage.Handle, arg1);
    }
}
