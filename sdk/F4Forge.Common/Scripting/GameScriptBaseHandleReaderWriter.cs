namespace F4Forge.Scripting;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Resources;

/// <summary>Typed view of <c>RE::GameScript::BaseHandleReaderWriter</c>.</summary>
public sealed class GameScriptBaseHandleReaderWriter : CommonLibObject
{
    internal GameScriptBaseHandleReaderWriter(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static GameScriptBaseHandleReaderWriter? FromHandle(nint address) => address == 0 ? null : new GameScriptBaseHandleReaderWriter(address);

    /// <summary><c>RE::GameScript::BaseHandleReaderWriter::GetHandleVersion() const</c></summary>
    public ushort GetHandleVersion() =>
        Bindings.GameScriptBaseHandleReaderWriter.GetHandleVersion(Handle);

    /// <summary><c>RE::GameScript::BaseHandleReaderWriter::ReadFormID(const RE::BSStorage&amp;, unsigned int &amp;) const</c></summary>
    public unsafe bool ReadFormID(BSStorage storage, ref uint arg1)
    {
        ArgumentNullException.ThrowIfNull(storage);

        fixed (uint* arg1Pointer = &arg1)
        {
            return Bindings.GameScriptBaseHandleReaderWriter.ReadFormID(Handle, storage.Handle, (nint)arg1Pointer);
        }
    }

    /// <summary><c>RE::GameScript::BaseHandleReaderWriter::ReadHandle(const RE::BSStorage&amp;, unsigned long long &amp;) const</c></summary>
    public unsafe bool ReadHandle(BSStorage storage, ref ulong arg1)
    {
        ArgumentNullException.ThrowIfNull(storage);

        fixed (ulong* arg1Pointer = &arg1)
        {
            return Bindings.GameScriptBaseHandleReaderWriter.ReadHandle(Handle, storage.Handle, (nint)arg1Pointer);
        }
    }

    /// <summary><c>RE::GameScript::BaseHandleReaderWriter::ReadHandleNoRemap(const RE::BSStorage&amp;, unsigned long long &amp;) const</c></summary>
    public unsafe bool ReadHandleNoRemap(BSStorage storage, ref ulong arg1)
    {
        ArgumentNullException.ThrowIfNull(storage);

        fixed (ulong* arg1Pointer = &arg1)
        {
            return Bindings.GameScriptBaseHandleReaderWriter.ReadHandleNoRemap(Handle, storage.Handle, (nint)arg1Pointer);
        }
    }

    /// <summary><c>RE::GameScript::BaseHandleReaderWriter::WriteFormID(RE::BSStorage&amp;, unsigned int) const</c></summary>
    public bool WriteFormID(BSStorage storage, uint arg1)
    {
        ArgumentNullException.ThrowIfNull(storage);

        return Bindings.GameScriptBaseHandleReaderWriter.WriteFormID(Handle, storage.Handle, arg1);
    }

    /// <summary><c>RE::GameScript::BaseHandleReaderWriter::WriteHandle(RE::BSStorage&amp;, unsigned long long) const</c></summary>
    public bool WriteHandle(BSStorage storage, ulong arg1)
    {
        ArgumentNullException.ThrowIfNull(storage);

        return Bindings.GameScriptBaseHandleReaderWriter.WriteHandle(Handle, storage.Handle, arg1);
    }
}
