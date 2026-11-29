namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Handles;
using F4Forge.Inventory;
using F4Forge.Rendering;

/// <summary>Typed view of <c>RE::PowerArmorModMenu</c>.</summary>
public sealed class PowerArmorModMenu : CommonLibObject
{
    internal PowerArmorModMenu(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static PowerArmorModMenu? FromHandle(nint address) => address == 0 ? null : new PowerArmorModMenu(address);

    /// <summary><c>RE::PowerArmorModMenu::BuildCanceled()</c></summary>
    public void BuildCanceled() =>
        Bindings.PowerArmorModMenu.BuildCanceled(Handle);

    /// <summary><c>RE::PowerArmorModMenu::BuildConfirmed(bool)</c></summary>
    public void BuildConfirmed(bool ownerIsWorkbench) =>
        Bindings.PowerArmorModMenu.BuildConfirmed(Handle, ownerIsWorkbench);

    /// <summary><c>RE::PowerArmorModMenu::CreateModdedInventoryItem()</c></summary>
    public void CreateModdedInventoryItem() =>
        Bindings.PowerArmorModMenu.CreateModdedInventoryItem(Handle);

    /// <summary><c>RE::PowerArmorModMenu::GetBuildConfirmButtonLabel()</c></summary>
    public nint GetBuildConfirmButtonLabel() =>
        Bindings.PowerArmorModMenu.GetBuildConfirmButtonLabel(Handle);

    /// <summary><c>RE::PowerArmorModMenu::GetBuildConfirmQuestion(char *, unsigned int)</c></summary>
    public void GetBuildConfirmQuestion(nint buffer, uint bufferLength) =>
        Bindings.PowerArmorModMenu.GetBuildConfirmQuestion(Handle, buffer, bufferLength);

    /// <summary><c>RE::PowerArmorModMenu::GetCanRepairSelectedItem()</c></summary>
    public bool GetCanRepairSelectedItem() =>
        Bindings.PowerArmorModMenu.GetCanRepairSelectedItem(Handle);

    /// <summary><c>RE::PowerArmorModMenu::GetCurrent3D()</c></summary>
    public NiAVObject? GetCurrent3D()
    {
        var result = Bindings.PowerArmorModMenu.GetCurrent3D(Handle);
        return ShareLifetime(NiAVObject.FromHandle(result));
    }

    /// <summary><c>RE::PowerArmorModMenu::GetCurrent3DLoaded()</c></summary>
    public bool GetCurrent3DLoaded() =>
        Bindings.PowerArmorModMenu.GetCurrent3DLoaded(Handle);

    /// <summary><c>RE::PowerArmorModMenu::GetInventoryEntryEquipState(const RE::InventoryUserUIInterfaceEntry&amp;)</c></summary>
    public int GetInventoryEntryEquipState(nint entry) =>
        Bindings.PowerArmorModMenu.GetInventoryEntryEquipState(Handle, entry);

    /// <summary><c>RE::PowerArmorModMenu::GetIsValidInventoryItem(const RE::BGSInventoryItem&amp;, unsigned int)</c></summary>
    public bool GetIsValidInventoryItem(BGSInventoryItem item, uint stackID)
    {
        ArgumentNullException.ThrowIfNull(item);

        return Bindings.PowerArmorModMenu.GetIsValidInventoryItem(Handle, item.Handle, stackID);
    }

    /// <summary><c>RE::PowerArmorModMenu::GetMenuName()</c></summary>
    public nint GetMenuName() =>
        Bindings.PowerArmorModMenu.GetMenuName(Handle);

    /// <summary><c>RE::PowerArmorModMenu::GetWorkbenchHasInventory()</c></summary>
    public bool GetWorkbenchHasInventory() =>
        Bindings.PowerArmorModMenu.GetWorkbenchHasInventory(Handle);

    /// <summary><c>RE::PowerArmorModMenu::HighlightWeaponPart()</c></summary>
    public void HighlightWeaponPart() =>
        Bindings.PowerArmorModMenu.HighlightWeaponPart(Handle);

    /// <summary><c>RE::PowerArmorModMenu::OnSwitchBaseItem()</c></summary>
    public void OnSwitchBaseItem() =>
        Bindings.PowerArmorModMenu.OnSwitchBaseItem(Handle);

    /// <summary><c>RE::PowerArmorModMenu::PopulateInventoryItemObj(RE::BSPointerHandle&lt;RE::TESObjectREFR, RE::BSUntypedPointerHandle&lt;&gt;&gt;, const RE::InventoryUserUIInterfaceEntry&amp;, Scaleform::GFx::Value &amp;)</c></summary>
    public void PopulateInventoryItemObj(
        WorldReferenceHandle owner,
        nint entry,
        nint itemObj)
    {
        ArgumentNullException.ThrowIfNull(owner);

        Bindings.PowerArmorModMenu.PopulateInventoryItemObj(Handle, owner.Handle, entry, itemObj);
    }

    /// <summary><c>RE::PowerArmorModMenu::PreDisplay()</c></summary>
    public void PreDisplay() =>
        Bindings.PowerArmorModMenu.PreDisplay(Handle);

    /// <summary><c>RE::PowerArmorModMenu::QCurrentModChoiceData()</c></summary>
    public nint QCurrentModChoiceData() =>
        Bindings.PowerArmorModMenu.QCurrentModChoiceData(Handle);

    /// <summary><c>RE::PowerArmorModMenu::RegisterMenuComponents(const Scaleform::GFx::FunctionHandler::Params &amp;)</c></summary>
    public void RegisterMenuComponents(nint @params) =>
        Bindings.PowerArmorModMenu.RegisterMenuComponents(Handle, @params);

    /// <summary><c>RE::PowerArmorModMenu::RepairSelectedItem()</c></summary>
    public void RepairSelectedItem() =>
        Bindings.PowerArmorModMenu.RepairSelectedItem(Handle);

    /// <summary><c>RE::PowerArmorModMenu::ResetHighlight()</c></summary>
    public void ResetHighlight() =>
        Bindings.PowerArmorModMenu.ResetHighlight(Handle);

    /// <summary><c>RE::PowerArmorModMenu::SetFilter()</c></summary>
    public void SetFilter() =>
        Bindings.PowerArmorModMenu.SetFilter(Handle);

    /// <summary><c>RE::PowerArmorModMenu::ShowBuildFailureMessage()</c></summary>
    public void ShowBuildFailureMessage() =>
        Bindings.PowerArmorModMenu.ShowBuildFailureMessage(Handle);

    /// <summary><c>RE::PowerArmorModMenu::ShowCurrent3D()</c></summary>
    public void ShowCurrent3D() =>
        Bindings.PowerArmorModMenu.ShowCurrent3D(Handle);

    /// <summary><c>RE::PowerArmorModMenu::ToggleItemEquipped()</c></summary>
    public void ToggleItemEquipped() =>
        Bindings.PowerArmorModMenu.ToggleItemEquipped(Handle);

    /// <summary><c>RE::PowerArmorModMenu::UpdateModChoiceList()</c></summary>
    public void UpdateModChoiceList() =>
        Bindings.PowerArmorModMenu.UpdateModChoiceList(Handle);
}
