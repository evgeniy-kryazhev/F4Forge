namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Handles;

/// <summary>Typed view of <c>RE::ContainerMenu</c>.</summary>
public sealed class ContainerMenu : CommonLibObject
{
    internal ContainerMenu(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ContainerMenu? FromHandle(nint address) => address == 0 ? null : new ContainerMenu(address);

    /// <summary>Views the same native address as its primary ContainerMenuBase base subobject.</summary>
    public ContainerMenuBase AsContainerMenuBase() => ShareLifetime(new ContainerMenuBase(Handle));

    /// <summary>Views the same native address as its primary GameMenuBase base subobject.</summary>
    public GameMenuBase AsGameMenuBase() => ShareLifetime(new GameMenuBase(Handle));

    /// <summary>Views the same native address as its primary IMenu base subobject.</summary>
    public IMenu AsIMenu() => ShareLifetime(new IMenu(Handle));

    /// <summary>Views the same native address as its primary SWFToCodeFunctionHandler base subobject.</summary>
    public SWFToCodeFunctionHandler AsSWFToCodeFunctionHandler() => ShareLifetime(new SWFToCodeFunctionHandler(Handle));

    /// <summary><c>RE::ContainerMenu::DoItemTransfer(unsigned int, unsigned int, bool)</c></summary>
    public void DoItemTransfer(uint itemIndex, uint count, bool fromContainer) =>
        Bindings.ContainerMenu.DoItemTransfer(Handle, itemIndex, count, fromContainer);

    /// <summary><c>RE::ContainerMenu::GetCanEquipItem(unsigned int, bool)</c></summary>
    public bool GetCanEquipItem(uint itemIndex, bool inContainer) =>
        Bindings.ContainerMenu.GetCanEquipItem(Handle, itemIndex, inContainer);

    /// <summary><c>RE::ContainerMenu::GetIsItemEquipped(unsigned int, bool)</c></summary>
    public bool GetIsItemEquipped(uint itemIndex, bool inContainer) =>
        Bindings.ContainerMenu.GetIsItemEquipped(Handle, itemIndex, inContainer);

    /// <summary><c>RE::ContainerMenu::PopulateMenuObj(RE::BSPointerHandle&lt;RE::TESObjectREFR, RE::BSUntypedPointerHandle&lt;&gt;&gt;, const RE::InventoryUserUIInterfaceEntry&amp;, Scaleform::GFx::Value &amp;)</c></summary>
    public void PopulateMenuObj(
        WorldReferenceHandle inventoryRef,
        nint entry,
        nint menuObj)
    {
        ArgumentNullException.ThrowIfNull(inventoryRef);

        Bindings.ContainerMenu.PopulateMenuObj(Handle, inventoryRef.Handle, entry, menuObj);
    }

    /// <summary><c>RE::ContainerMenu::ProcessMessage(RE::UIMessage&amp;)</c></summary>
    public int ProcessMessage(UIMessage message)
    {
        ArgumentNullException.ThrowIfNull(message);

        return Bindings.ContainerMenu.ProcessMessage(Handle, message.Handle);
    }

    /// <summary><c>RE::ContainerMenu::TakeAllItems()</c></summary>
    public void TakeAllItems() =>
        Bindings.ContainerMenu.TakeAllItems(Handle);

    /// <summary><c>RE::ContainerMenu::ToggleItemEquipped(unsigned int, bool)</c></summary>
    public void ToggleItemEquipped(uint itemIndex, bool inContainer) =>
        Bindings.ContainerMenu.ToggleItemEquipped(Handle, itemIndex, inContainer);

    /// <summary><c>RE::ContainerMenu::UpdateItemPickpocketInfo(int, bool, int)</c></summary>
    public void UpdateItemPickpocketInfo(int index, bool inContainer, int count) =>
        Bindings.ContainerMenu.UpdateItemPickpocketInfo(Handle, index, inContainer, count);

    /// <summary><c>RE::ContainerMenu::UpdateList(bool)</c></summary>
    public void UpdateList(bool inContainer) =>
        Bindings.ContainerMenu.UpdateList(Handle, inContainer);
}
