namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::NiExtraDataContainer</c>.</summary>
public sealed class NiExtraDataContainer : CommonLibObject
{
    internal NiExtraDataContainer(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static NiExtraDataContainer? FromHandle(nint address) => address == 0 ? null : new NiExtraDataContainer(address);

    /// <summary><c>RE::NiExtraDataContainer::Add(RE::NiExtraData*)</c></summary>
    public void Add(NiExtraData? extra) =>
        Bindings.NiExtraDataContainer.Add(Handle, extra?.Handle ?? 0);

    /// <summary><c>RE::NiExtraDataContainer::FindExtra(const RE::detail::BSFixedString&lt;char, false&gt; &amp;) const</c></summary>
    public NiExtraData? FindExtra(DetailBSFixedStringOfCharAndFalse key)
    {
        ArgumentNullException.ThrowIfNull(key);

        var result = Bindings.NiExtraDataContainer.FindExtra(Handle, key.Handle);
        return ShareLifetime(NiExtraData.FromHandle(result));
    }

    /// <summary><c>RE::NiExtraDataContainer::FindIndex(const RE::detail::BSFixedString&lt;char, false&gt; &amp;) const</c></summary>
    public int FindIndex(DetailBSFixedStringOfCharAndFalse key)
    {
        ArgumentNullException.ThrowIfNull(key);

        return Bindings.NiExtraDataContainer.FindIndex(Handle, key.Handle);
    }

    /// <summary><c>RE::NiExtraDataContainer::GetSize() const</c></summary>
    public uint GetSize() =>
        Bindings.NiExtraDataContainer.GetSize(Handle);

    /// <summary><c>RE::NiExtraDataContainer::NiExtraDataContainer(unsigned int)</c></summary>
    public static OwnedValue<NiExtraDataContainer> Create(uint count)
    {
        var result = Bindings.NiExtraDataContainer.Create(count);
        return OwnedValue<NiExtraDataContainer>.Create(result, static address => new NiExtraDataContainer(address));
    }

    /// <summary><c>RE::NiExtraDataContainer::RemoveExtra(const RE::detail::BSFixedString&lt;char, false&gt; &amp;)</c></summary>
    public bool RemoveExtra(DetailBSFixedStringOfCharAndFalse key)
    {
        ArgumentNullException.ThrowIfNull(key);

        return Bindings.NiExtraDataContainer.RemoveExtra(Handle, key.Handle);
    }
}
