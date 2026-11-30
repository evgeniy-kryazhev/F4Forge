namespace F4Forge.Forms;

using F4Forge.Audio;
using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Inventory;
using F4Forge.Rendering;
using F4Forge.Strings;
using F4Forge.World;

/// <summary>Typed view of <c>RE::TESForm</c>.</summary>
public sealed class TESForm : CommonLibObject
{
    internal TESForm(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TESForm? FromHandle(nint address) => address == 0 ? null : new TESForm(address);

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary><c>RE::TESForm::Activate(RE::TESObjectREFR*, RE::TESObjectREFR*, RE::TESBoundObject*, int)</c></summary>
    public bool Activate(TESObjectREFR? itemActivated, TESObjectREFR? actionRef, TESBoundObject? objectToGet, int count) =>
        Bindings.TESForm.Activate(Handle, itemActivated?.Handle ?? 0, actionRef?.Handle ?? 0, objectToGet?.Handle ?? 0, count);

    /// <summary><c>RE::TESForm::AddChange(unsigned int)</c></summary>
    public bool AddChange(uint changeFlags) =>
        Bindings.TESForm.AddChange(Handle, changeFlags);

    /// <summary><c>RE::TESForm::AddCompileIndex(unsigned int &amp;, RE::TESFile*)</c></summary>
    public unsafe static void AddCompileIndex(ref uint id, TESFile? file)
    {
        fixed (uint* idPointer = &id)
        {
            Bindings.TESForm.AddCompileIndex((nint)idPointer, file?.Handle ?? 0);
        }
    }

    /// <summary><c>RE::TESForm::BelongsInGroup(RE::FORM*, bool, bool)</c></summary>
    public bool BelongsInGroup(nint groupFORM, bool allowParentGroups, bool currentOnly) =>
        Bindings.TESForm.BelongsInGroup(Handle, groupFORM, allowParentGroups, currentOnly);

    /// <summary><c>RE::TESForm::CheckSaveGame(RE::BGSSaveFormBuffer*) const</c></summary>
    public bool CheckSaveGame(nint saveGameBuffer) =>
        Bindings.TESForm.CheckSaveGame(Handle, saveGameBuffer);

    /// <summary><c>RE::TESForm::ClearData()</c></summary>
    public void ClearData() =>
        Bindings.TESForm.ClearData(Handle);

    /// <summary><c>RE::TESForm::ClearDataComponent()</c></summary>
    public void ClearDataComponent() =>
        Bindings.TESForm.ClearDataComponent(Handle);

    /// <summary><c>RE::TESForm::Copy(RE::TESForm*)</c></summary>
    public void Copy(TESForm? copy) =>
        Bindings.TESForm.Copy(Handle, copy?.Handle ?? 0);

    /// <summary><c>RE::TESForm::CopyComponent(RE::BaseFormComponent*)</c></summary>
    public void CopyComponent(BaseFormComponent? arg0) =>
        Bindings.TESForm.CopyComponent(Handle, arg0?.Handle ?? 0);

    /// <summary><c>RE::TESForm::CreateDuplicateForm(bool, RE::BSTScatterTable&lt;RE::BSCRC32&lt;RE::TESForm *&gt;, std::equal_to&lt;RE::TESForm *&gt;, RE::BSTScatterTableTraits&lt;RE::TESForm *, RE::TESForm *&gt;, RE::BSTScatterTableHeapAllocator&gt; *)</c></summary>
    public TESForm? CreateDuplicateForm(bool createEditorID, nint copyMap)
    {
        var result = Bindings.TESForm.CreateDuplicateForm(Handle, createEditorID, copyMap);
        return ShareLifetime(TESForm.FromHandle(result));
    }

    /// <summary><c>RE::TESForm::CreateGroupData(RE::FORM*, RE::FORM_GROUP*)</c></summary>
    public void CreateGroupData(nint outGroupFORM, nint parentGroup) =>
        Bindings.TESForm.CreateGroupData(Handle, outGroupFORM, parentGroup);

    /// <summary><c>RE::TESForm::FindInFileFast(RE::TESFile*)</c></summary>
    public bool FindInFileFast(TESFile? file) =>
        Bindings.TESForm.FindInFileFast(Handle, file?.Handle ?? 0);

    /// <summary><c>RE::TESForm::FinishLoadGame(RE::BGSLoadFormBuffer*)</c></summary>
    public void FinishLoadGame(nint loadGameBuffer) =>
        Bindings.TESForm.FinishLoadGame(Handle, loadGameBuffer);

    /// <summary><c>RE::TESForm::GetAllForms()</c></summary>
    public static NativeValue GetAllForms() =>
        Bindings.TESForm.GetAllForms();

    /// <summary><c>RE::TESForm::GetAllFormsByEditorID()</c></summary>
    public static NativeValue GetAllFormsByEditorID() =>
        Bindings.TESForm.GetAllFormsByEditorID();

    /// <summary><c>RE::TESForm::GetDangerous() const</c></summary>
    public bool GetDangerous() =>
        Bindings.TESForm.GetDangerous(Handle);

    /// <summary><c>RE::TESForm::GetDelete()</c></summary>
    public bool GetDelete() =>
        Bindings.TESForm.GetDelete(Handle);

    /// <summary><c>RE::TESForm::GetDescriptionOwnerFile() const</c></summary>
    public TESFile? GetDescriptionOwnerFile()
    {
        var result = Bindings.TESForm.GetDescriptionOwnerFile(Handle);
        return ShareLifetime(TESFile.FromHandle(result));
    }

    /// <summary><c>RE::TESForm::GetDesirability(RE::TBO_InstanceData*, const RE::TESForm*) const</c></summary>
    public float GetDesirability(TBOInstanceData? instanceData, TESForm? user) =>
        Bindings.TESForm.GetDesirability(Handle, instanceData?.Handle ?? 0, user?.Handle ?? 0);

    /// <summary><c>RE::TESForm::GetFile(int) const</c></summary>
    public TESFile? GetFile(int index)
    {
        var result = Bindings.TESForm.GetFile(Handle, index);
        return ShareLifetime(TESFile.FromHandle(result));
    }

    /// <summary><c>RE::TESForm::GetFilledSlots() const</c></summary>
    public uint GetFilledSlots() =>
        Bindings.TESForm.GetFilledSlots(Handle);

    /// <summary><c>RE::TESForm::GetFilledSlotsImpl() const</c></summary>
    public uint GetFilledSlotsImpl() =>
        Bindings.TESForm.GetFilledSlotsImpl(Handle);

    /// <summary><c>RE::TESForm::GetFormByEditorID(const RE::detail::BSFixedString&lt;char, false&gt; &amp;)</c></summary>
    public static TESForm? GetFormByEditorID(DetailBSFixedStringOfCharAndFalse editorID)
    {
        ArgumentNullException.ThrowIfNull(editorID);

        var result = Bindings.TESForm.GetFormByEditorID(editorID.Handle);
        return TESForm.FromHandle(result);
    }

    /// <summary><c>RE::TESForm::GetFormByID(unsigned int)</c></summary>
    public static TESForm? GetFormByID(uint formID)
    {
        var result = Bindings.TESForm.GetFormByID(formID);
        return TESForm.FromHandle(result);
    }

    /// <summary><c>RE::TESForm::GetFormByNumericID(unsigned int)</c></summary>
    public static TESForm? GetFormByNumericID(uint searchID)
    {
        var result = Bindings.TESForm.GetFormByNumericID(searchID);
        return TESForm.FromHandle(result);
    }

    /// <summary><c>RE::TESForm::GetFormCode() const</c></summary>
    public uint GetFormCode() =>
        Bindings.TESForm.GetFormCodeOverload67e12d359c592b11(Handle);

    /// <summary><c>RE::TESForm::GetFormCode(RE::ENUM_FORM_ID)</c></summary>
    public static uint GetFormCode(int formType) =>
        Bindings.TESForm.GetFormCodeOverload96cbb8221dc4fdf5(formType);

    /// <summary><c>RE::TESForm::GetFormDetailedString(char *, unsigned int) const</c></summary>
    public void GetFormDetailedString(nint dest, uint size) =>
        Bindings.TESForm.GetFormDetailedString(Handle, dest, size);

    /// <summary><c>RE::TESForm::GetFormEditorID() const</c></summary>
    public nint GetFormEditorID() =>
        Bindings.TESForm.GetFormEditorID(Handle);

    /// <summary><c>RE::TESForm::GetFormEditorIDLength() const</c></summary>
    public uint GetFormEditorIDLength() =>
        Bindings.TESForm.GetFormEditorIDLength(Handle);

    /// <summary><c>RE::TESForm::GetFormEnumString()</c></summary>
    public static NativeValue GetFormEnumString() =>
        Bindings.TESForm.GetFormEnumString();

    /// <summary><c>RE::TESForm::GetFormFlags() const</c></summary>
    public uint GetFormFlags() =>
        Bindings.TESForm.GetFormFlags(Handle);

    /// <summary><c>RE::TESForm::GetFormID() const</c></summary>
    public uint GetFormID() =>
        Bindings.TESForm.GetFormID(Handle);

    /// <summary><c>RE::TESForm::GetFormType() const</c></summary>
    public int GetFormType() =>
        Bindings.TESForm.GetFormType(Handle);

    /// <summary><c>RE::TESForm::GetFormTypeFromString(const char *)</c></summary>
    public static int GetFormTypeFromString(nint formTypeString) =>
        Bindings.TESForm.GetFormTypeFromString(formTypeString);

    /// <summary><c>RE::TESForm::GetFormTypeString() const</c></summary>
    public nint GetFormTypeString() =>
        Bindings.TESForm.GetFormTypeStringOverloaddfe5a91398332995(Handle);

    /// <summary><c>RE::TESForm::GetFormTypeString(RE::ENUM_FORM_ID)</c></summary>
    public static nint GetFormTypeString(int formType) =>
        Bindings.TESForm.GetFormTypeStringOverloadace5398034aa3a39(formType);

    /// <summary><c>RE::TESForm::GetIgnoredBySandbox() const</c></summary>
    public bool GetIgnoredBySandbox() =>
        Bindings.TESForm.GetIgnoredBySandbox(Handle);

    /// <summary><c>RE::TESForm::GetKnown() const</c></summary>
    public bool GetKnown() =>
        Bindings.TESForm.GetKnown(Handle);

    /// <summary><c>RE::TESForm::GetLocalFormID()</c></summary>
    public uint GetLocalFormID() =>
        Bindings.TESForm.GetLocalFormID(Handle);

    /// <summary><c>RE::TESForm::GetMustUpdate() const</c></summary>
    public bool GetMustUpdate() =>
        Bindings.TESForm.GetMustUpdate(Handle);

    /// <summary><c>RE::TESForm::GetObjectTemplate()</c></summary>
    public BGSModTemplateItems? GetObjectTemplate()
    {
        var result = Bindings.TESForm.GetObjectTemplate(Handle);
        return ShareLifetime(BGSModTemplateItems.FromHandle(result));
    }

    /// <summary><c>RE::TESForm::GetObjectTypeName() const</c></summary>
    public nint GetObjectTypeName() =>
        Bindings.TESForm.GetObjectTypeName(Handle);

    /// <summary><c>RE::TESForm::GetObstacle() const</c></summary>
    public bool GetObstacle() =>
        Bindings.TESForm.GetObstacle(Handle);

    /// <summary><c>RE::TESForm::GetOnLocalMap() const</c></summary>
    public bool GetOnLocalMap() =>
        Bindings.TESForm.GetOnLocalMap(Handle);

    /// <summary><c>RE::TESForm::GetPlayable(const RE::TBO_InstanceData*) const</c></summary>
    public bool GetPlayable(TBOInstanceData? data) =>
        Bindings.TESForm.GetPlayable(Handle, data?.Handle ?? 0);

    /// <summary><c>RE::TESForm::GetPreviewTransform()</c></summary>
    public BGSPreviewTransform? GetPreviewTransform()
    {
        var result = Bindings.TESForm.GetPreviewTransform(Handle);
        return ShareLifetime(BGSPreviewTransform.FromHandle(result));
    }

    /// <summary><c>RE::TESForm::GetRandomAnim() const</c></summary>
    public bool GetRandomAnim() =>
        Bindings.TESForm.GetRandomAnim(Handle);

    /// <summary><c>RE::TESForm::GetRefCount() const</c></summary>
    public uint GetRefCount() =>
        Bindings.TESForm.GetRefCount(Handle);

    /// <summary><c>RE::TESForm::GetRevertFile() const</c></summary>
    public TESFile? GetRevertFile()
    {
        var result = Bindings.TESForm.GetRevertFile(Handle);
        return ShareLifetime(TESFile.FromHandle(result));
    }

    /// <summary><c>RE::TESForm::GetSavedFormType() const</c></summary>
    public int GetSavedFormType() =>
        Bindings.TESForm.GetSavedFormType(Handle);

    /// <summary><c>RE::TESForm::GetSoundTagComponent()</c></summary>
    public BGSSoundTagComponent? GetSoundTagComponent()
    {
        var result = Bindings.TESForm.GetSoundTagComponent(Handle);
        return ShareLifetime(BGSSoundTagComponent.FromHandle(result));
    }

    /// <summary><c>RE::TESForm::GetTextForParsedSubTag(const RE::detail::BSFixedString&lt;char, false&gt; &amp;) const</c></summary>
    public nint GetTextForParsedSubTag(DetailBSFixedStringOfCharAndFalse subTag)
    {
        ArgumentNullException.ThrowIfNull(subTag);

        return Bindings.TESForm.GetTextForParsedSubTag(Handle, subTag.Handle);
    }

    /// <summary><c>RE::TESForm::InitItemImpl()</c></summary>
    public void InitItemImpl() =>
        Bindings.TESForm.InitItemImpl(Handle);

    /// <summary><c>RE::TESForm::InitLoadGame(RE::BGSLoadFormBuffer*)</c></summary>
    public void InitLoadGame(nint loadGameBuffer) =>
        Bindings.TESForm.InitLoadGame(Handle, loadGameBuffer);

    /// <summary><c>RE::TESForm::InitializeData()</c></summary>
    public void InitializeData() =>
        Bindings.TESForm.InitializeData(Handle);

    /// <summary><c>RE::TESForm::InitializeDataComponent()</c></summary>
    public void InitializeDataComponent() =>
        Bindings.TESForm.InitializeDataComponent(Handle);

    /// <summary><c>RE::TESForm::Is(RE::ENUM_FORM_ID) const</c></summary>
    public bool Is(int type) =>
        Bindings.TESForm.Is(Handle, type);

    /// <summary><c>RE::TESForm::IsActor() const</c></summary>
    public bool IsActor() =>
        Bindings.TESForm.IsActor(Handle);

    /// <summary><c>RE::TESForm::IsAlchemyItem() const</c></summary>
    public bool IsAlchemyItem() =>
        Bindings.TESForm.IsAlchemyItem(Handle);

    /// <summary><c>RE::TESForm::IsBoundObject() const</c></summary>
    public bool IsBoundObject() =>
        Bindings.TESForm.IsBoundObject(Handle);

    /// <summary><c>RE::TESForm::IsCreated() const</c></summary>
    public bool IsCreated() =>
        Bindings.TESForm.IsCreated(Handle);

    /// <summary><c>RE::TESForm::IsDeleted()</c></summary>
    public bool IsDeleted() =>
        Bindings.TESForm.IsDeleted(Handle);

    /// <summary><c>RE::TESForm::IsDisabled()</c></summary>
    public bool IsDisabled() =>
        Bindings.TESForm.IsDisabled(Handle);

    /// <summary><c>RE::TESForm::IsFormTypeChild(unsigned char)</c></summary>
    public bool IsFormTypeChild(byte type) =>
        Bindings.TESForm.IsFormTypeChild(Handle, type);

    /// <summary><c>RE::TESForm::IsHeadingMarker() const</c></summary>
    public bool IsHeadingMarker() =>
        Bindings.TESForm.IsHeadingMarker(Handle);

    /// <summary><c>RE::TESForm::IsHeadtrackMarker() const</c></summary>
    public bool IsHeadtrackMarker() =>
        Bindings.TESForm.IsHeadtrackMarker(Handle);

    /// <summary><c>RE::TESForm::IsInitialized() const</c></summary>
    public bool IsInitialized() =>
        Bindings.TESForm.IsInitialized(Handle);

    /// <summary><c>RE::TESForm::IsMagicItem() const</c></summary>
    public bool IsMagicItem() =>
        Bindings.TESForm.IsMagicItem(Handle);

    /// <summary><c>RE::TESForm::IsNot(RE::ENUM_FORM_ID) const</c></summary>
    public bool IsNot(int type) =>
        Bindings.TESForm.IsNot(Handle, type);

    /// <summary><c>RE::TESForm::IsObject() const</c></summary>
    public bool IsObject() =>
        Bindings.TESForm.IsObject(Handle);

    /// <summary><c>RE::TESForm::IsParentForm()</c></summary>
    public bool IsParentForm() =>
        Bindings.TESForm.IsParentForm(Handle);

    /// <summary><c>RE::TESForm::IsParentFormTree()</c></summary>
    public bool IsParentFormTree() =>
        Bindings.TESForm.IsParentFormTree(Handle);

    /// <summary><c>RE::TESForm::IsPlayer() const</c></summary>
    public bool IsPlayer() =>
        Bindings.TESForm.IsPlayer(Handle);

    /// <summary><c>RE::TESForm::IsPlayerRef() const</c></summary>
    public bool IsPlayerRef() =>
        Bindings.TESForm.IsPlayerRef(Handle);

    /// <summary><c>RE::TESForm::IsReference()</c></summary>
    public TESObjectREFR? IsReference()
    {
        var result = Bindings.TESForm.IsReferenceOverloaddf47c079e02e57dc(Handle);
        return ShareLifetime(TESObjectREFR.FromHandle(result));
    }

    /// <summary><c>RE::TESForm::IsReference() const</c></summary>
    public TESObjectREFR? IsReferenceReadOnly()
    {
        var result = Bindings.TESForm.IsReferenceOverloade1a2c6c37faec067(Handle);
        return ShareLifetime(TESObjectREFR.FromHandle(result));
    }

    /// <summary><c>RE::TESForm::IsWater() const</c></summary>
    public bool IsWater() =>
        Bindings.TESForm.IsWater(Handle);

    /// <summary><c>RE::TESForm::IsWeapon() const</c></summary>
    public bool IsWeapon() =>
        Bindings.TESForm.IsWeapon(Handle);

    /// <summary><c>RE::TESForm::Load(RE::TESFile*)</c></summary>
    public bool Load(TESFile? file) =>
        Bindings.TESForm.Load(Handle, file?.Handle ?? 0);

    /// <summary><c>RE::TESForm::LoadEdit(RE::TESFile*)</c></summary>
    public bool LoadEdit(TESFile? file) =>
        Bindings.TESForm.LoadEdit(Handle, file?.Handle ?? 0);

    /// <summary><c>RE::TESForm::LoadGame(RE::BGSLoadFormBuffer*)</c></summary>
    public void LoadGame(nint loadGameBuffer) =>
        Bindings.TESForm.LoadGame(Handle, loadGameBuffer);

    /// <summary><c>RE::TESForm::LoadObjectBound(RE::TESFile*)</c></summary>
    public void LoadObjectBound(TESFile? file) =>
        Bindings.TESForm.LoadObjectBound(Handle, file?.Handle ?? 0);

    /// <summary><c>RE::TESForm::LoadPartial(RE::TESFile*)</c></summary>
    public bool LoadPartial(TESFile? file) =>
        Bindings.TESForm.LoadPartial(Handle, file?.Handle ?? 0);

    /// <summary><c>RE::TESForm::LoadPreviewTransform(RE::TESFile*)</c></summary>
    public void LoadPreviewTransform(TESFile? file) =>
        Bindings.TESForm.LoadPreviewTransform(Handle, file?.Handle ?? 0);

    /// <summary><c>RE::TESForm::LoopingActivate(RE::TESObjectREFR*, RE::TESObjectREFR*)</c></summary>
    public bool LoopingActivate(TESObjectREFR? itemActivated, TESObjectREFR? actionRef) =>
        Bindings.TESForm.LoopingActivate(Handle, itemActivated?.Handle ?? 0, actionRef?.Handle ?? 0);

    /// <summary><c>RE::TESForm::QAvailableInGame() const</c></summary>
    public bool QAvailableInGame() =>
        Bindings.TESForm.QAvailableInGame(Handle);

    /// <summary><c>RE::TESForm::QHasCurrents() const</c></summary>
    public bool QHasCurrents() =>
        Bindings.TESForm.QHasCurrents(Handle);

    /// <summary><c>RE::TESForm::QIsLODLandObject() const</c></summary>
    public bool QIsLODLandObject() =>
        Bindings.TESForm.QIsLODLandObject(Handle);

    /// <summary><c>RE::TESForm::RemoveChange(unsigned int)</c></summary>
    public void RemoveChange(uint changeFlags) =>
        Bindings.TESForm.RemoveChange(Handle, changeFlags);

    /// <summary><c>RE::TESForm::Revert(RE::BGSLoadFormBuffer*)</c></summary>
    public void Revert(nint loadGameBuffer) =>
        Bindings.TESForm.Revert(Handle, loadGameBuffer);

    /// <summary><c>RE::TESForm::SaveGame(RE::BGSSaveFormBuffer*)</c></summary>
    public void SaveGame(nint saveGameBuffer) =>
        Bindings.TESForm.SaveGame(Handle, saveGameBuffer);

    /// <summary><c>RE::TESForm::SaveObjectBound()</c></summary>
    public void SaveObjectBound() =>
        Bindings.TESForm.SaveObjectBound(Handle);

    /// <summary><c>RE::TESForm::SavePreviewTransform(RE::CHUNK_ID)</c></summary>
    public void SavePreviewTransform(int arg0) =>
        Bindings.TESForm.SavePreviewTransform(Handle, arg0);

    /// <summary><c>RE::TESForm::SetAltered(bool)</c></summary>
    public void SetAltered(bool altered) =>
        Bindings.TESForm.SetAltered(Handle, altered);

    /// <summary><c>RE::TESForm::SetDelete(bool)</c></summary>
    public void SetDelete(bool deleted) =>
        Bindings.TESForm.SetDelete(Handle, deleted);

    /// <summary><c>RE::TESForm::SetFormEditorID(const char *)</c></summary>
    public bool SetFormEditorID(nint editorID) =>
        Bindings.TESForm.SetFormEditorID(Handle, editorID);

    /// <summary><c>RE::TESForm::SetFormID(unsigned int, bool)</c></summary>
    public void SetFormID(uint formID, bool updateFile) =>
        Bindings.TESForm.SetFormID(Handle, formID, updateFile);

    /// <summary><c>RE::TESForm::SetInGameFormFlags(unsigned short, bool)</c></summary>
    public void SetInGameFormFlags(ushort flags, bool @value) =>
        Bindings.TESForm.SetInGameFormFlags(Handle, flags, @value);

    /// <summary><c>RE::TESForm::SetOnLocalMap(bool)</c></summary>
    public void SetOnLocalMap(bool val) =>
        Bindings.TESForm.SetOnLocalMap(Handle, val);

    /// <summary><c>RE::TESForm::SetTemporary()</c></summary>
    public void SetTemporary() =>
        Bindings.TESForm.SetTemporary(Handle);
}
