namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Handles;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::BarterMenu</c>.</summary>
public sealed class BarterMenu : CommonLibObject
{
    internal BarterMenu(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BarterMenu? FromHandle(nint address) => address == 0 ? null : new BarterMenu(address);

    /// <summary>Views the same native address as its primary ContainerMenuBase base subobject.</summary>
    public ContainerMenuBase AsContainerMenuBase() => ShareLifetime(new ContainerMenuBase(Handle));

    /// <summary>Views the same native address as its primary GameMenuBase base subobject.</summary>
    public GameMenuBase AsGameMenuBase() => ShareLifetime(new GameMenuBase(Handle));

    /// <summary>Views the same native address as its primary IMenu base subobject.</summary>
    public IMenu AsIMenu() => ShareLifetime(new IMenu(Handle));

    /// <summary>Views the same native address as its primary SWFToCodeFunctionHandler base subobject.</summary>
    public SWFToCodeFunctionHandler AsSWFToCodeFunctionHandler() => ShareLifetime(new SWFToCodeFunctionHandler(Handle));

    /// <summary><c>RE::BarterMenu::ClearTradingData()</c></summary>
    public void ClearTradingData() =>
        Bindings.BarterMenu.ClearTradingData(Handle);

    /// <summary><c>RE::BarterMenu::CompleteTrade()</c></summary>
    public void CompleteTrade() =>
        Bindings.BarterMenu.CompleteTrade(Handle);

    /// <summary><c>RE::BarterMenu::ConfirmInvestment()</c></summary>
    public void ConfirmInvestment() =>
        Bindings.BarterMenu.ConfirmInvestment(Handle);

    /// <summary><c>RE::BarterMenu::DoItemTransfer(unsigned int, unsigned int, bool)</c></summary>
    public void DoItemTransfer(uint itemIndex, uint count, bool fromContainer) =>
        Bindings.BarterMenu.DoItemTransfer(Handle, itemIndex, count, fromContainer);

    /// <summary><c>RE::BarterMenu::GetCapsOwedByPlayer()</c></summary>
    public long GetCapsOwedByPlayer() =>
        Bindings.BarterMenu.GetCapsOwedByPlayer(Handle);

    /// <summary><c>RE::BarterMenu::GetDisplayBarterValues()</c></summary>
    public bool GetDisplayBarterValues() =>
        Bindings.BarterMenu.GetDisplayBarterValues(Handle);

    /// <summary><c>RE::BarterMenu::GetInventoryItemByListIndex(bool, unsigned int)</c></summary>
    public nint GetInventoryItemByListIndex(bool inContainer, uint index) =>
        Bindings.BarterMenu.GetInventoryItemByListIndex(Handle, inContainer, index);

    /// <summary><c>RE::BarterMenu::GetItemValue(unsigned int, bool)</c></summary>
    public uint GetItemValue(uint itemIndex, bool inContainer) =>
        Bindings.BarterMenu.GetItemValue(Handle, itemIndex, inContainer);

    /// <summary><c>RE::BarterMenu::OnButtonEventRelease(const RE::detail::BSFixedString&lt;char, false&gt; &amp;)</c></summary>
    public bool OnButtonEventRelease(DetailBSFixedStringOfCharAndFalse eventName)
    {
        ArgumentNullException.ThrowIfNull(eventName);

        return Bindings.BarterMenu.OnButtonEventRelease(Handle, eventName.Handle);
    }

    /// <summary><c>RE::BarterMenu::PopulateMenuObj(RE::BSPointerHandle&lt;RE::TESObjectREFR, RE::BSUntypedPointerHandle&lt;&gt;&gt;, const RE::InventoryUserUIInterfaceEntry&amp;, Scaleform::GFx::Value &amp;)</c></summary>
    public void PopulateMenuObj(
        WorldReferenceHandle inventoryRef,
        nint entry,
        nint menuObj)
    {
        ArgumentNullException.ThrowIfNull(inventoryRef);

        Bindings.BarterMenu.PopulateMenuObj(Handle, inventoryRef.Handle, entry, menuObj);
    }

    /// <summary><c>RE::BarterMenu::ProcessMessage(RE::UIMessage&amp;)</c></summary>
    public int ProcessMessage(UIMessage message)
    {
        ArgumentNullException.ThrowIfNull(message);

        return Bindings.BarterMenu.ProcessMessage(Handle, message.Handle);
    }

    /// <summary><c>RE::BarterMenu::SetMenuSuppressed(bool)</c></summary>
    public void SetMenuSuppressed(bool suppressed) =>
        Bindings.BarterMenu.SetMenuSuppressed(Handle, suppressed);

    /// <summary><c>RE::BarterMenu::UpdateEncumbranceAndCaps(bool, int)</c></summary>
    public void UpdateEncumbranceAndCaps(bool inContainer, int capsDifferential) =>
        Bindings.BarterMenu.UpdateEncumbranceAndCaps(Handle, inContainer, capsDifferential);

    /// <summary><c>RE::BarterMenu::UpdateList(bool)</c></summary>
    public void UpdateList(bool inContainer) =>
        Bindings.BarterMenu.UpdateList(Handle, inContainer);
}
