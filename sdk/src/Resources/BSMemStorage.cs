namespace F4Forge.Resources;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSMemStorage</c>.</summary>
public sealed class BSMemStorage : CommonLibObject
{
    internal BSMemStorage(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSMemStorage? FromHandle(nint address) => address == 0 ? null : new BSMemStorage(address);

    /// <summary><c>RE::BSMemStorage::GetPosition() const</c></summary>
    public ulong GetPosition() =>
        Bindings.BSMemStorage.GetPosition(Handle);

    /// <summary><c>RE::BSMemStorage::GetSize() const</c></summary>
    public ulong GetSize() =>
        Bindings.BSMemStorage.GetSize(Handle);

    /// <summary><c>RE::BSMemStorage::Read(unsigned long long, std::byte *) const</c></summary>
    public int Read(ulong numBytes, nint bytes) =>
        Bindings.BSMemStorage.Read(Handle, numBytes, bytes);

    /// <summary><c>RE::BSMemStorage::Seek(unsigned long long, RE::BSStorageDefs::SeekMode) const</c></summary>
    public int Seek(ulong offset, int seekMode) =>
        Bindings.BSMemStorage.Seek(Handle, offset, seekMode);

    /// <summary><c>RE::BSMemStorage::Write(unsigned long long, const std::byte *)</c></summary>
    public int Write(ulong numBytes, nint bytes) =>
        Bindings.BSMemStorage.Write(Handle, numBytes, bytes);
}
