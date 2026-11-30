namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Handles;

/// <summary>Typed view of <c>RE::ContainerMenuBase</c>.</summary>
public sealed class ContainerMenuBase : CommonLibObject
{
    internal ContainerMenuBase(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ContainerMenuBase? FromHandle(nint address) => address == 0 ? null : new ContainerMenuBase(address);

    /// <summary>Views the same native address as its primary GameMenuBase base subobject.</summary>
    public GameMenuBase AsGameMenuBase() => ShareLifetime(new GameMenuBase(Handle));

    /// <summary>Views the same native address as its primary IMenu base subobject.</summary>
    public IMenu AsIMenu() => ShareLifetime(new IMenu(Handle));

    /// <summary>Views the same native address as its primary SWFToCodeFunctionHandler base subobject.</summary>
    public SWFToCodeFunctionHandler AsSWFToCodeFunctionHandler() => ShareLifetime(new SWFToCodeFunctionHandler(Handle));

    /// <summary><c>RE::ContainerMenuBase::AdvanceMovie(float, unsigned long long)</c></summary>
    public void AdvanceMovie(float timeDelta, ulong time) =>
        Bindings.ContainerMenuBase.AdvanceMovie(Handle, timeDelta, time);

    /// <summary><c>RE::ContainerMenuBase::Call(const Scaleform::GFx::FunctionHandler::Params &amp;)</c></summary>
    public void Call(nint arg0) =>
        Bindings.ContainerMenuBase.Call(Handle, arg0);

    /// <summary><c>RE::ContainerMenuBase::ConfirmInvestment()</c></summary>
    public void ConfirmInvestment() =>
        Bindings.ContainerMenuBase.ConfirmInvestment(Handle);

    /// <summary><c>RE::ContainerMenuBase::DoItemTransfer(unsigned int, unsigned int, bool)</c></summary>
    public void DoItemTransfer(uint itemIndex, uint count, bool fromContainer) =>
        Bindings.ContainerMenuBase.DoItemTransfer(Handle, itemIndex, count, fromContainer);

    /// <summary><c>RE::ContainerMenuBase::GetCanEquipItem(unsigned int, bool)</c></summary>
    public bool GetCanEquipItem(uint itemIndex, bool inContainer) =>
        Bindings.ContainerMenuBase.GetCanEquipItem(Handle, itemIndex, inContainer);

    /// <summary><c>RE::ContainerMenuBase::GetDisplayBarterValues()</c></summary>
    public bool GetDisplayBarterValues() =>
        Bindings.ContainerMenuBase.GetDisplayBarterValues(Handle);

    /// <summary><c>RE::ContainerMenuBase::GetInventoryItemByListIndex(bool, unsigned int)</c></summary>
    public nint GetInventoryItemByListIndex(bool inContainer, uint index) =>
        Bindings.ContainerMenuBase.GetInventoryItemByListIndex(Handle, inContainer, index);

    /// <summary><c>RE::ContainerMenuBase::GetIsItemEquipped(unsigned int, bool)</c></summary>
    public bool GetIsItemEquipped(uint itemIndex, bool inContainer) =>
        Bindings.ContainerMenuBase.GetIsItemEquipped(Handle, itemIndex, inContainer);

    /// <summary><c>RE::ContainerMenuBase::GetItemValue(unsigned int, bool)</c></summary>
    public uint GetItemValue(uint itemIndex, bool inContainer) =>
        Bindings.ContainerMenuBase.GetItemValue(Handle, itemIndex, inContainer);

    /// <summary><c>RE::ContainerMenuBase::MapCodeObjectFunctions()</c></summary>
    public void MapCodeObjectFunctions() =>
        Bindings.ContainerMenuBase.MapCodeObjectFunctions(Handle);

    /// <summary><c>RE::ContainerMenuBase::PopulateMenuObj(RE::BSPointerHandle&lt;RE::TESObjectREFR, RE::BSUntypedPointerHandle&lt;&gt;&gt;, const RE::InventoryUserUIInterfaceEntry&amp;, Scaleform::GFx::Value &amp;)</c></summary>
    public void PopulateMenuObj(
        WorldReferenceHandle inventoryRef,
        nint entry,
        nint menuObj)
    {
        ArgumentNullException.ThrowIfNull(inventoryRef);

        Bindings.ContainerMenuBase.PopulateMenuObj(Handle, inventoryRef.Handle, entry, menuObj);
    }

    /// <summary><c>RE::ContainerMenuBase::PreDisplay()</c></summary>
    public void PreDisplay() =>
        Bindings.ContainerMenuBase.PreDisplay(Handle);

    /// <summary><c>RE::ContainerMenuBase::SetMenuSuppressed(bool)</c></summary>
    public void SetMenuSuppressed(bool suppressed) =>
        Bindings.ContainerMenuBase.SetMenuSuppressed(Handle, suppressed);

    /// <summary><c>RE::ContainerMenuBase::SetMessageBoxMode(bool)</c></summary>
    public void SetMessageBoxMode(bool messageBoxMode) =>
        Bindings.ContainerMenuBase.SetMessageBoxMode(Handle, messageBoxMode);

    /// <summary><c>RE::ContainerMenuBase::ToggleItemEquipped(unsigned int, bool)</c></summary>
    public void ToggleItemEquipped(uint itemIndex, bool inContainer) =>
        Bindings.ContainerMenuBase.ToggleItemEquipped(Handle, itemIndex, inContainer);

    /// <summary><c>RE::ContainerMenuBase::UpdateEncumbranceAndCaps(bool, int)</c></summary>
    public void UpdateEncumbranceAndCaps(bool inContainer, int capsDifferential) =>
        Bindings.ContainerMenuBase.UpdateEncumbranceAndCaps(Handle, inContainer, capsDifferential);

    /// <summary><c>RE::ContainerMenuBase::UpdateItemPickpocketInfo(int, bool, int)</c></summary>
    public void UpdateItemPickpocketInfo(int index, bool inContainer, int count) =>
        Bindings.ContainerMenuBase.UpdateItemPickpocketInfo(Handle, index, inContainer, count);

    /// <summary><c>RE::ContainerMenuBase::UpdateList(bool)</c></summary>
    public void UpdateList(bool inContainer) =>
        Bindings.ContainerMenuBase.UpdateList(Handle, inContainer);
}
