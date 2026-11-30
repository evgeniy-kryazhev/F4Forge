namespace F4Forge.Strings;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSStringPool::Entry</c>.</summary>
public sealed class BSStringPoolEntry : CommonLibObject
{
    internal BSStringPoolEntry(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSStringPoolEntry? FromHandle(nint address) => address == 0 ? null : new BSStringPoolEntry(address);

    /// <summary><c>RE::BSStringPool::Entry::acquire()</c></summary>
    public void Acquire() =>
        Bindings.BSStringPoolEntry.Acquire(Handle);

    /// <summary><c>RE::BSStringPool::Entry::crc() const</c></summary>
    public ushort Crc() =>
        Bindings.BSStringPoolEntry.Crc(Handle);

    /// <summary><c>RE::BSStringPool::Entry::data() const</c></summary>
    public nint Data() =>
        Bindings.BSStringPoolEntry.Data(Handle);

    /// <summary><c>RE::BSStringPool::Entry::leaf() const</c></summary>
    public BSStringPoolEntry? Leaf()
    {
        var result = Bindings.BSStringPoolEntry.Leaf(Handle);
        return ShareLifetime(BSStringPoolEntry.FromHandle(result));
    }

    /// <summary><c>RE::BSStringPool::Entry::length() const</c></summary>
    public uint Length() =>
        Bindings.BSStringPoolEntry.Length(Handle);

    /// <summary><c>RE::BSStringPool::Entry::release(RE::BSStringPool::Entry *&amp;)</c></summary>
    public static void Release(nint entry) =>
        Bindings.BSStringPoolEntry.Release(entry);

    /// <summary><c>RE::BSStringPool::Entry::shallow() const</c></summary>
    public bool Shallow() =>
        Bindings.BSStringPoolEntry.Shallow(Handle);

    /// <summary><c>RE::BSStringPool::Entry::size() const</c></summary>
    public uint Size() =>
        Bindings.BSStringPoolEntry.Size(Handle);

    /// <summary><c>RE::BSStringPool::Entry::u16() const</c></summary>
    public nint U16() =>
        Bindings.BSStringPoolEntry.U16(Handle);

    /// <summary><c>RE::BSStringPool::Entry::u8() const</c></summary>
    public nint U8() =>
        Bindings.BSStringPoolEntry.U8(Handle);

    /// <summary><c>RE::BSStringPool::Entry::wide() const</c></summary>
    public bool Wide() =>
        Bindings.BSStringPoolEntry.Wide(Handle);
}
