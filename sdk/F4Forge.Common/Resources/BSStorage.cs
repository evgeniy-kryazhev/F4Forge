namespace F4Forge.Resources;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSStorage</c>.</summary>
public sealed class BSStorage : CommonLibObject
{
    internal BSStorage(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSStorage? FromHandle(nint address) => address == 0 ? null : new BSStorage(address);

    /// <summary><c>RE::BSStorage::GetPosition() const</c></summary>
    public ulong GetPosition() =>
        Bindings.BSStorage.GetPosition(Handle);

    /// <summary><c>RE::BSStorage::GetSize() const</c></summary>
    public ulong GetSize() =>
        Bindings.BSStorage.GetSize(Handle);

    /// <summary><c>RE::BSStorage::Read(unsigned long long, std::byte *) const</c></summary>
    public int Read(ulong numBytes, nint bytes) =>
        Bindings.BSStorage.Read(Handle, numBytes, bytes);

    /// <summary><c>RE::BSStorage::Seek(unsigned long long, RE::BSStorageDefs::SeekMode) const</c></summary>
    public int Seek(ulong offset, int seekMode) =>
        Bindings.BSStorage.Seek(Handle, offset, seekMode);

    /// <summary><c>RE::BSStorage::Write(unsigned long long, const std::byte *)</c></summary>
    public int Write(ulong numBytes, nint bytes) =>
        Bindings.BSStorage.Write(Handle, numBytes, bytes);
}
