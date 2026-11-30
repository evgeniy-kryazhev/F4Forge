namespace F4Forge.Resources;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSResource::Archive2::Index::EntryHeader</c>.</summary>
public sealed class BSResourceArchive2IndexEntryHeader : CommonLibObject
{
    internal BSResourceArchive2IndexEntryHeader(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSResourceArchive2IndexEntryHeader? FromHandle(nint address) => address == 0 ? null : new BSResourceArchive2IndexEntryHeader(address);

    /// <summary><c>RE::BSResource::Archive2::Index::EntryHeader::IsChunk() const</c></summary>
    public bool IsChunk() =>
        Bindings.BSResourceArchive2IndexEntryHeader.IsChunk(Handle);

    /// <summary><c>RE::BSResource::Archive2::Index::EntryHeader::IsLoose() const</c></summary>
    public bool IsLoose() =>
        Bindings.BSResourceArchive2IndexEntryHeader.IsLoose(Handle);
}
