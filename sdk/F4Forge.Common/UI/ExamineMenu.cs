namespace F4Forge.UI;

using F4Forge.Audio;
using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;
using F4Forge.Handles;
using F4Forge.Input;
using F4Forge.Inventory;
using F4Forge.Rendering;
using F4Forge.Workshops;

/// <summary>Typed view of <c>RE::ExamineMenu</c>.</summary>
public sealed class ExamineMenu : CommonLibObject
{
    internal ExamineMenu(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ExamineMenu? FromHandle(nint address) => address == 0 ? null : new ExamineMenu(address);

    /// <summary>Views the same native address as its primary WorkbenchMenuBase base subobject.</summary>
    public WorkbenchMenuBase AsWorkbenchMenuBase() => ShareLifetime(new WorkbenchMenuBase(Handle));

    /// <summary>Views the same native address as its primary GameMenuBase base subobject.</summary>
    public GameMenuBase AsGameMenuBase() => ShareLifetime(new GameMenuBase(Handle));

    /// <summary>Views the same native address as its primary IMenu base subobject.</summary>
    public IMenu AsIMenu() => ShareLifetime(new IMenu(Handle));

    /// <summary>Views the same native address as its primary SWFToCodeFunctionHandler base subobject.</summary>
    public SWFToCodeFunctionHandler AsSWFToCodeFunctionHandler() => ShareLifetime(new SWFToCodeFunctionHandler(Handle));

    /// <summary><c>RE::ExamineMenu::AddLooseModToModChoiceArray(RE::BGSMod::Attachment::Mod *, unsigned char)</c></summary>
    public bool AddLooseModToModChoiceArray(BGSModAttachmentMod? mod, byte rank) =>
        Bindings.ExamineMenu.AddLooseModToModChoiceArray(Handle, mod?.Handle ?? 0, rank);

    /// <summary><c>RE::ExamineMenu::AdvanceMovie(float, unsigned long long)</c></summary>
    public void AdvanceMovie(float timeDelta, ulong time) =>
        Bindings.ExamineMenu.AdvanceMovie(Handle, timeDelta, time);

    /// <summary><c>RE::ExamineMenu::AttachModToPreview(bool)</c></summary>
    public void AttachModToPreview(bool storeModelPosition) =>
        Bindings.ExamineMenu.AttachModToPreview(Handle, storeModelPosition);

    /// <summary><c>RE::ExamineMenu::BuildConfirmed(bool)</c></summary>
    public void BuildConfirmed(bool ownerIsWorkbench) =>
        Bindings.ExamineMenu.BuildConfirmed(Handle, ownerIsWorkbench);

    /// <summary><c>RE::ExamineMenu::BuildPossibleModList(RE::TESBoundObject*)</c></summary>
    public void BuildPossibleModList(TESBoundObject? @object) =>
        Bindings.ExamineMenu.BuildPossibleModList(Handle, @object?.Handle ?? 0);

    /// <summary><c>RE::ExamineMenu::BuildWeaponScrappingArray()</c></summary>
    public void BuildWeaponScrappingArray() =>
        Bindings.ExamineMenu.BuildWeaponScrappingArray(Handle);

    /// <summary><c>RE::ExamineMenu::Call(const Scaleform::GFx::FunctionHandler::Params &amp;)</c></summary>
    public void Call(nint arg0) =>
        Bindings.ExamineMenu.Call(Handle, arg0);

    /// <summary><c>RE::ExamineMenu::ConsumeSelectedItems(bool, const RE::BGSSoundDescriptorForm*)</c></summary>
    public void ConsumeSelectedItems(bool autoBuild, BGSSoundDescriptorForm? consumeSound) =>
        Bindings.ExamineMenu.ConsumeSelectedItems(Handle, autoBuild, consumeSound?.Handle ?? 0);

    /// <summary><c>RE::ExamineMenu::CreateModdedInventoryItem()</c></summary>
    public void CreateModdedInventoryItem() =>
        Bindings.ExamineMenu.CreateModdedInventoryItem(Handle);

    /// <summary><c>RE::ExamineMenu::FindWeaponMods(RE::TESBoundObject*, Scaleform::GFx::Value &amp;)</c></summary>
    public void FindWeaponMods(TESBoundObject? @object, nint modList) =>
        Bindings.ExamineMenu.FindWeaponMods(Handle, @object?.Handle ?? 0, modList);

    /// <summary><c>RE::ExamineMenu::GetBuildConfirmButtonLabel()</c></summary>
    public nint GetBuildConfirmButtonLabel() =>
        Bindings.ExamineMenu.GetBuildConfirmButtonLabel(Handle);

    /// <summary><c>RE::ExamineMenu::GetBuildConfirmQuestion(char *, unsigned int)</c></summary>
    public void GetBuildConfirmQuestion(nint buffer, uint bufferLength) =>
        Bindings.ExamineMenu.GetBuildConfirmQuestion(Handle, buffer, bufferLength);

    /// <summary><c>RE::ExamineMenu::GetCanRepairSelectedItem()</c></summary>
    public bool GetCanRepairSelectedItem() =>
        Bindings.ExamineMenu.GetCanRepairSelectedItem(Handle);

    /// <summary><c>RE::ExamineMenu::GetCurrent3D()</c></summary>
    public NiAVObject? GetCurrent3D()
    {
        var result = Bindings.ExamineMenu.GetCurrent3D(Handle);
        return ShareLifetime(NiAVObject.FromHandle(result));
    }

    /// <summary><c>RE::ExamineMenu::GetCurrent3DLoaded()</c></summary>
    public bool GetCurrent3DLoaded() =>
        Bindings.ExamineMenu.GetCurrent3DLoaded(Handle);

    /// <summary><c>RE::ExamineMenu::GetCurrentName()</c></summary>
    public nint GetCurrentName() =>
        Bindings.ExamineMenu.GetCurrentName(Handle);

    /// <summary><c>RE::ExamineMenu::GetCurrentObj()</c></summary>
    public TESBoundObject? GetCurrentObj()
    {
        var result = Bindings.ExamineMenu.GetCurrentObj(Handle);
        return ShareLifetime(TESBoundObject.FromHandle(result));
    }

    /// <summary><c>RE::ExamineMenu::GetInitialObjectInstanceExtra()</c></summary>
    public BGSObjectInstanceExtra? GetInitialObjectInstanceExtra()
    {
        var result = Bindings.ExamineMenu.GetInitialObjectInstanceExtra(Handle);
        return ShareLifetime(BGSObjectInstanceExtra.FromHandle(result));
    }

    /// <summary><c>RE::ExamineMenu::GetInventoryEntryEquipState(const RE::InventoryUserUIInterfaceEntry&amp;)</c></summary>
    public int GetInventoryEntryEquipState(nint entry) =>
        Bindings.ExamineMenu.GetInventoryEntryEquipState(Handle, entry);

    /// <summary><c>RE::ExamineMenu::GetIsValidInventoryItem(const RE::BGSInventoryItem&amp;, unsigned int)</c></summary>
    public bool GetIsValidInventoryItem(BGSInventoryItem item, uint stackID)
    {
        ArgumentNullException.ThrowIfNull(item);

        return Bindings.ExamineMenu.GetIsValidInventoryItem(Handle, item.Handle, stackID);
    }

    /// <summary><c>RE::ExamineMenu::GetItemExtraDataList()</c></summary>
    public ExtraDataList? GetItemExtraDataList()
    {
        var result = Bindings.ExamineMenu.GetItemExtraDataList(Handle);
        return ShareLifetime(ExtraDataList.FromHandle(result));
    }

    /// <summary><c>RE::ExamineMenu::GetMenuName()</c></summary>
    public nint GetMenuName() =>
        Bindings.ExamineMenu.GetMenuName(Handle);

    /// <summary><c>RE::ExamineMenu::GetObjectInstanceExtra()</c></summary>
    public BGSObjectInstanceExtra? GetObjectInstanceExtra()
    {
        var result = Bindings.ExamineMenu.GetObjectInstanceExtra(Handle);
        return ShareLifetime(BGSObjectInstanceExtra.FromHandle(result));
    }

    /// <summary><c>RE::ExamineMenu::GetRankSuffix(unsigned int)</c></summary>
    public nint GetRankSuffix(uint rank) =>
        Bindings.ExamineMenu.GetRankSuffix(Handle, rank);

    /// <summary><c>RE::ExamineMenu::GetSelectedIndex()</c></summary>
    public uint GetSelectedIndex() =>
        Bindings.ExamineMenu.GetSelectedIndex(Handle);

    /// <summary><c>RE::ExamineMenu::HighlightWeaponPart()</c></summary>
    public void HighlightWeaponPart() =>
        Bindings.ExamineMenu.HighlightWeaponPart(Handle);

    /// <summary><c>RE::ExamineMenu::MapCodeObjectFunctions()</c></summary>
    public void MapCodeObjectFunctions() =>
        Bindings.ExamineMenu.MapCodeObjectFunctions(Handle);

    /// <summary><c>RE::ExamineMenu::NextItemPart()</c></summary>
    public void NextItemPart() =>
        Bindings.ExamineMenu.NextItemPart(Handle);

    /// <summary><c>RE::ExamineMenu::OnButtonEvent(const RE::ButtonEvent*)</c></summary>
    public void OnButtonEvent(ButtonEvent? arg0) =>
        Bindings.ExamineMenu.OnButtonEvent(Handle, arg0?.Handle ?? 0);

    /// <summary><c>RE::ExamineMenu::OnCursorMoveEvent(const RE::CursorMoveEvent*)</c></summary>
    public void OnCursorMoveEvent(nint arg0) =>
        Bindings.ExamineMenu.OnCursorMoveEvent(Handle, arg0);

    /// <summary><c>RE::ExamineMenu::OnHideMenu()</c></summary>
    public void OnHideMenu() =>
        Bindings.ExamineMenu.OnHideMenu(Handle);

    /// <summary><c>RE::ExamineMenu::OnSwitchBaseItem()</c></summary>
    public void OnSwitchBaseItem() =>
        Bindings.ExamineMenu.OnSwitchBaseItem(Handle);

    /// <summary><c>RE::ExamineMenu::OnThumbstickEvent(const RE::ThumbstickEvent*)</c></summary>
    public void OnThumbstickEvent(nint arg0) =>
        Bindings.ExamineMenu.OnThumbstickEvent(Handle, arg0);

    /// <summary><c>RE::ExamineMenu::PopulateInventoryItemObj(RE::BSPointerHandle&lt;RE::TESObjectREFR, RE::BSUntypedPointerHandle&lt;&gt;&gt;, const RE::InventoryUserUIInterfaceEntry&amp;, Scaleform::GFx::Value &amp;)</c></summary>
    public void PopulateInventoryItemObj(
        WorldReferenceHandle owner,
        nint entry,
        nint itemObj)
    {
        ArgumentNullException.ThrowIfNull(owner);

        Bindings.ExamineMenu.PopulateInventoryItemObj(Handle, owner.Handle, entry, itemObj);
    }

    /// <summary><c>RE::ExamineMenu::PreviousItemPart()</c></summary>
    public void PreviousItemPart() =>
        Bindings.ExamineMenu.PreviousItemPart(Handle);

    /// <summary><c>RE::ExamineMenu::ProcessMessage(RE::UIMessage&amp;)</c></summary>
    public int ProcessMessage(UIMessage message)
    {
        ArgumentNullException.ThrowIfNull(message);

        return Bindings.ExamineMenu.ProcessMessage(Handle, message.Handle);
    }

    /// <summary><c>RE::ExamineMenu::QIgnoreRank()</c></summary>
    public bool QIgnoreRank() =>
        Bindings.ExamineMenu.QIgnoreRank(Handle);

    /// <summary><c>RE::ExamineMenu::RegisterMenuComponents(const Scaleform::GFx::FunctionHandler::Params &amp;)</c></summary>
    public void RegisterMenuComponents(nint @params) =>
        Bindings.ExamineMenu.RegisterMenuComponents(Handle, @params);

    /// <summary><c>RE::ExamineMenu::RenameCurrent(const char *)</c></summary>
    public void RenameCurrent(nint newName) =>
        Bindings.ExamineMenu.RenameCurrent(Handle, newName);

    /// <summary><c>RE::ExamineMenu::RepairSelectedItem()</c></summary>
    public void RepairSelectedItem() =>
        Bindings.ExamineMenu.RepairSelectedItem(Handle);

    /// <summary><c>RE::ExamineMenu::ResetHighlight()</c></summary>
    public void ResetHighlight() =>
        Bindings.ExamineMenu.ResetHighlight(Handle);

    /// <summary><c>RE::ExamineMenu::RevertToInventoryItem()</c></summary>
    public void RevertToInventoryItem() =>
        Bindings.ExamineMenu.RevertToInventoryItem(Handle);

    /// <summary><c>RE::ExamineMenu::SetDataForConditionCheck()</c></summary>
    public void SetDataForConditionCheck() =>
        Bindings.ExamineMenu.SetDataForConditionCheck(Handle);

    /// <summary><c>RE::ExamineMenu::SetFilter()</c></summary>
    public void SetFilter() =>
        Bindings.ExamineMenu.SetFilter(Handle);

    /// <summary><c>RE::ExamineMenu::SetMouseRotation(bool)</c></summary>
    public void SetMouseRotation(bool rotation) =>
        Bindings.ExamineMenu.SetMouseRotation(Handle, rotation);

    /// <summary><c>RE::ExamineMenu::ShouldHandleEvent(const RE::InputEvent*)</c></summary>
    public bool ShouldHandleEvent(InputEvent? arg0) =>
        Bindings.ExamineMenu.ShouldHandleEvent(Handle, arg0?.Handle ?? 0);

    /// <summary><c>RE::ExamineMenu::ShouldInitToFirstMod()</c></summary>
    public bool ShouldInitToFirstMod() =>
        Bindings.ExamineMenu.ShouldInitToFirstMod(Handle);

    /// <summary><c>RE::ExamineMenu::ShouldShowModSlot(const RE::BGSKeyword*)</c></summary>
    public bool ShouldShowModSlot(BGSKeyword? keyword) =>
        Bindings.ExamineMenu.ShouldShowModSlot(Handle, keyword?.Handle ?? 0);

    /// <summary><c>RE::ExamineMenu::ShowConfirmMenu(RE::ExamineConfirmMenu::InitData *, RE::ExamineConfirmMenu::ICallback *)</c></summary>
    public void ShowConfirmMenu(ExamineConfirmMenuInitData? data, ExamineConfirmMenuICallback? callback) =>
        Bindings.ExamineMenu.ShowConfirmMenu(Handle, data?.Handle ?? 0, callback?.Handle ?? 0);

    /// <summary><c>RE::ExamineMenu::ShowCurrent3D()</c></summary>
    public void ShowCurrent3D() =>
        Bindings.ExamineMenu.ShowCurrent3D(Handle);

    /// <summary><c>RE::ExamineMenu::SwitchMod(int, Scaleform::GFx::Value &amp;)</c></summary>
    public void SwitchMod(int index, nint entryList) =>
        Bindings.ExamineMenu.SwitchMod(Handle, index, entryList);

    /// <summary><c>RE::ExamineMenu::ToggleItemEquipped()</c></summary>
    public void ToggleItemEquipped() =>
        Bindings.ExamineMenu.ToggleItemEquipped(Handle);

    /// <summary><c>RE::ExamineMenu::TryCreate()</c></summary>
    public bool TryCreate() =>
        Bindings.ExamineMenu.TryCreate(Handle);

    /// <summary><c>RE::ExamineMenu::UpdateItemCard(bool)</c></summary>
    public void UpdateItemCard(bool compare) =>
        Bindings.ExamineMenu.UpdateItemCard(Handle, compare);

    /// <summary><c>RE::ExamineMenu::UpdateItemList(int)</c></summary>
    public void UpdateItemList(int indexToSelect) =>
        Bindings.ExamineMenu.UpdateItemList(Handle, indexToSelect);

    /// <summary><c>RE::ExamineMenu::UpdateModChoiceList()</c></summary>
    public void UpdateModChoiceList() =>
        Bindings.ExamineMenu.UpdateModChoiceList(Handle);

    /// <summary><c>RE::ExamineMenu::UpdateModSlotList()</c></summary>
    public void UpdateModSlotList() =>
        Bindings.ExamineMenu.UpdateModSlotList(Handle);
}
