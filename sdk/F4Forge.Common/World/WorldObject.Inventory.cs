namespace F4Forge.World;

using F4Forge.Actors;
using F4Forge.Bridge;
using F4Forge.Forms;

public sealed partial class WorldObject
{
    /// <summary>Queries the number of items or components of the supplied form.</summary>
    public unsafe bool TryGetItemCount(GameForm item, out uint count, bool countComponent = false)
    {
        ArgumentNullException.ThrowIfNull(item);
        uint nativeCount = 0;
        var found = Bindings.TESObjectREFR.GetItemCount(Handle, (nint)(&nativeCount), item.Handle, countComponent);
        count = nativeCount;
        return found;
    }

    /// <summary>Adjusts the weight for a live TESBoundObject and BGSInventoryItem stack.</summary>
    public unsafe float AdjustItemWeight(nint boundObject, nint stack, float weight, out bool modifyWholeStack)
    {
        byte modify = 0;
        var adjusted = Bindings.TESObjectREFR.AdjustItemWeight(Handle, boundObject, stack, weight, (nint)(&modify));
        modifyWholeStack = modify != 0;
        return adjusted;
    }

    /// <inheritdoc cref="Bindings.TESObjectREFR.ActivateRef"/>
    /// <remarks>Native arguments are objectToGet (<c>RE::TESBoundObject*</c>).</remarks>
    public bool Activate(WorldObject? actionRef, nint objectToGet, int count, bool defaultProcessingOnly, bool fromScript, bool looping) =>
        Bindings.TESObjectREFR.ActivateRef(Handle, actionRef?.Handle ?? 0, objectToGet, count, defaultProcessingOnly, fromScript, looping);

    /// <inheritdoc cref="Bindings.TESObjectREFR.AddInventoryItem"/>
    /// <remarks>Native arguments are item (<c>RE::TESBoundObject*</c>), extra (<c>RE::BSTSmartPointer&lt;RE::ExtraDataList, RE::BSTSmartPointerIntrusiveRefCount&gt;</c>), filter (<c>const RE::INSTANCE_FILTER*</c>).</remarks>
    public void AddInventoryItem(nint item, nint extra, uint count, WorldObject? oldContainer, nint filter, WorldObject? overrideRef) =>
        Bindings.TESObjectREFR.AddInventoryItem(Handle, item, extra, count, oldContainer?.Handle ?? 0, filter, overrideRef?.Handle ?? 0);

    /// <inheritdoc cref="Bindings.TESObjectREFR.AddLockChange"/>
    public void AddLockChange() =>
        Bindings.TESObjectREFR.AddLockChange(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.AddObjectToContainer"/>
    /// <remarks>Native arguments are obj (<c>RE::TESBoundObject*</c>), extra (<c>RE::BSTSmartPointer&lt;RE::ExtraDataList, RE::BSTSmartPointerIntrusiveRefCount&gt;</c>).</remarks>
    public void AddObjectToContainer(nint obj, nint extra, int count, WorldObject? oldContainer, int reason) =>
        Bindings.TESObjectREFR.AddObjectToContainer(Handle, obj, extra, count, oldContainer?.Handle ?? 0, reason);

    /// <inheritdoc cref="Bindings.TESObjectREFR.AddWornItem"/>
    /// <remarks>Native arguments are item (<c>RE::TESBoundObject*</c>), extra (<c>RE::BSTSmartPointer&lt;RE::ExtraDataList, RE::BSTSmartPointerIntrusiveRefCount&gt;</c>).</remarks>
    public unsafe bool AddWornItem(nint item, nint extra, int number, bool forceEquip, uint equipIndex) =>
        Bindings.TESObjectREFR.AddWornItem(Handle, item, extra, number, forceEquip, (nint)(&equipIndex));

    /// <inheritdoc cref="Bindings.TESObjectREFR.AddWornOutfitImpl"/>
    /// <remarks>Native arguments are outfit (<c>RE::BGSOutfit*</c>).</remarks>
    public void AddWornOutfit(nint outfit, bool queueItem) =>
        Bindings.TESObjectREFR.AddWornOutfitImpl(Handle, outfit, queueItem);

    /// <inheritdoc cref="Bindings.TESObjectREFR.AttachWeapon"/>
    /// <remarks>Native arguments are weapon (<c>const RE::BGSObjectInstanceT&lt;RE::TESObjectWEAP&gt; &amp;</c>).</remarks>
    public unsafe void AttachWeapon(nint weapon, uint equipIndex) =>
        Bindings.TESObjectREFR.AttachWeapon(Handle, weapon, (nint)(&equipIndex));

    /// <inheritdoc cref="Bindings.TESObjectREFR.CreateInventoryList"/>
    /// <remarks>Native arguments are container (<c>const RE::TESContainer*</c>).</remarks>
    public void CreateInventoryList(nint container) =>
        Bindings.TESObjectREFR.CreateInventoryList(Handle, container);

    /// <inheritdoc cref="Bindings.TESObjectREFR.DestroyInventoryList"/>
    public void DestroyInventoryList() =>
        Bindings.TESObjectREFR.DestroyInventoryList(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.FindAndWriteStackDataForInventoryItem"/>
    /// <remarks>Native arguments are item (<c>RE::TESBoundObject*</c>), compareFunc (<c>RE::BGSInventoryItem::StackDataCompareFunctor &amp;</c>), writeFunc (<c>RE::BGSInventoryItem::StackDataWriteFunctor &amp;</c>), objCompFn (<c>bool (*)(RE::TESBoundObject *, RE::TESBoundObject *)</c>).</remarks>
    public void FindAndWriteStackDataForInventoryItem(nint item, nint compareFunc, nint writeFunc, bool enableObjCompFn, bool alwaysContinue) =>
        Bindings.TESObjectREFR.FindAndWriteStackDataForInventoryItem(Handle, item, compareFunc, writeFunc, enableObjCompFn, alwaysContinue);

    /// <inheritdoc cref="Bindings.TESObjectREFR.GetGoldAmount"/>
    public long GoldAmount =>
        Bindings.TESObjectREFR.GetGoldAmount(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.GetHasOwner"/>
    public bool HasOwner =>
        Bindings.TESObjectREFR.GetHasOwner(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.GetInventoryObjectCount"/>
    /// <remarks>Native arguments are item (<c>const RE::TESBoundObject*</c>).</remarks>
    public uint GetInventoryObjectCount(nint item) =>
        Bindings.TESObjectREFR.GetInventoryObjectCount(Handle, item);

    /// <inheritdoc cref="Bindings.TESObjectREFR.GetLock"/>
    /// <returns>Borrowed native result (<c>RE::REFR_LOCK*</c>).</returns>
    public nint LockAddress =>
        Bindings.TESObjectREFR.GetLock(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.GetOwner"/>
    public GameForm? Owner =>
        GameForm.FromHandle(Bindings.TESObjectREFR.GetOwner(Handle));

    /// <inheritdoc cref="Bindings.TESObjectREFR.GetWeightInContainer"/>
    public float WeightInContainer =>
        Bindings.TESObjectREFR.GetWeightInContainer(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.HasContainer"/>
    /// <returns>Borrowed native result (<c>RE::BaseFormComponent*</c>).</returns>
    public nint GetContainerComponent() =>
        Bindings.TESObjectREFR.HasContainer(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.InitDefaultWornImpl"/>
    public void InitializeDefaultWornItems(bool weapon, bool allowChanges) =>
        Bindings.TESObjectREFR.InitDefaultWornImpl(Handle, weapon, allowChanges);

    /// <inheritdoc cref="Bindings.TESObjectREFR.IsAnOwner"/>
    public bool IsAnOwner(Actor? actor, bool useFaction, bool requiresOwner) =>
        Bindings.TESObjectREFR.IsAnOwner(Handle, actor?.Handle ?? 0, useFaction, requiresOwner);

    /// <inheritdoc cref="Bindings.TESObjectREFR.IsCrimeToActivate"/>
    public bool IsCrimeToActivate =>
        Bindings.TESObjectREFR.IsCrimeToActivate(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.PostRemoveWornObject"/>
    /// <remarks>Native arguments are item (<c>const RE::BGSObjectInstance&amp;</c>), equipSlot (<c>const RE::BGSEquipSlot*</c>).</remarks>
    public void PostRemoveWornObject(nint item, nint equipSlot) =>
        Bindings.TESObjectREFR.PostRemoveWornObject(Handle, item, equipSlot);

    /// <inheritdoc cref="Bindings.TESObjectREFR.RemoveAllObjectsWorn"/>
    public void RemoveAllObjectsWorn() =>
        Bindings.TESObjectREFR.RemoveAllObjectsWorn(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.RemoveItem"/>
    /// <remarks>Native arguments are data (<c>RE::TESObjectREFR::RemoveItemData &amp;</c>).</remarks>
    /// <returns>An owned native ObjectRefHandle. Dispose it on the engine thread.</returns>
    public NativeValue RemoveItem(nint data) =>
        Bindings.TESObjectREFR.RemoveItem(Handle, data);

    /// <inheritdoc cref="Bindings.TESObjectREFR.RemoveWeapon"/>
    /// <remarks>Native arguments are weapon (<c>const RE::BGSObjectInstanceT&lt;RE::TESObjectWEAP&gt; &amp;</c>).</remarks>
    public unsafe void RemoveWeapon(nint weapon, uint equipIndex, bool queue3DTasks) =>
        Bindings.TESObjectREFR.RemoveWeapon(Handle, weapon, (nint)(&equipIndex), queue3DTasks);

    /// <inheritdoc cref="Bindings.TESObjectREFR.ResetInventory"/>
    public void ResetInventory(bool leveledOnly) =>
        Bindings.TESObjectREFR.ResetInventory(Handle, leveledOnly);

    /// <inheritdoc cref="Bindings.TESObjectREFR.SendContainerChangedEvent"/>
    /// <remarks>Native arguments are baseObject (<c>const RE::TESBoundObject*</c>).</remarks>
    public void SendContainerChangedEvent(WorldObject? oldContainer, WorldObject? newContainer, nint baseObject, int count, uint referenceFormID, ushort uniqueID) =>
        Bindings.TESObjectREFR.SendContainerChangedEvent(Handle, oldContainer?.Handle ?? 0, newContainer?.Handle ?? 0, baseObject, count, referenceFormID, uniqueID);

    /// <inheritdoc cref="Bindings.TESObjectREFR.SetEquipStateLocked"/>
    /// <remarks>Native arguments are item (<c>RE::TESBoundObject*</c>).</remarks>
    public void SetEquipStateLocked(nint item, bool locked) =>
        Bindings.TESObjectREFR.SetEquipStateLocked(Handle, item, locked);

    /// <inheritdoc cref="Bindings.TESObjectREFR.UnequipArmorFromSlot"/>
    public void UnequipArmorFromSlot(int bipedObject, bool markAsReequippable) =>
        Bindings.TESObjectREFR.UnequipArmorFromSlot(Handle, bipedObject, markAsReequippable);
}
