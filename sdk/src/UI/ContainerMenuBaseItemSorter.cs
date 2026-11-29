namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::ContainerMenuBase::ItemSorter</c>.</summary>
public sealed class ContainerMenuBaseItemSorter : CommonLibObject
{
    internal ContainerMenuBaseItemSorter(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ContainerMenuBaseItemSorter? FromHandle(nint address) => address == 0 ? null : new ContainerMenuBaseItemSorter(address);

    /// <summary><c>RE::ContainerMenuBase::ItemSorter::IncrementSort()</c></summary>
    public void IncrementSort() =>
        Bindings.ContainerMenuBaseItemSorter.IncrementSort(Handle);

    /// <summary><c>RE::ContainerMenuBase::ItemSorter::SetTab(unsigned int)</c></summary>
    public void SetTab(uint tab) =>
        Bindings.ContainerMenuBaseItemSorter.SetTab(Handle, tab);
}
