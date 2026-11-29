namespace F4Forge.Inventory;

using F4Forge.Actors;
using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::ActorEquipManager</c>.</summary>
public sealed class ActorEquipManager : CommonLibObject
{
    internal ActorEquipManager(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ActorEquipManager? FromHandle(nint address) => address == 0 ? null : new ActorEquipManager(address);

    /// <summary><c>RE::ActorEquipManager::EquipObject(RE::Actor*, const RE::BGSObjectInstance&amp;, unsigned int, unsigned int, const RE::BGSEquipSlot*, bool, bool, bool, bool, bool)</c></summary>
    public bool EquipObject(
        Actor? actor,
        BGSObjectInstance @object,
        uint stackID,
        uint number,
        BGSEquipSlot? slot,
        bool queueEquip,
        bool forceEquip,
        bool playSounds,
        bool applyNow,
        bool locked)
    {
        ArgumentNullException.ThrowIfNull(@object);

        return Bindings.ActorEquipManager.EquipObject(
            Handle,
            actor?.Handle ?? 0,
            @object.Handle,
            stackID,
            number,
            slot?.Handle ?? 0,
            queueEquip,
            forceEquip,
            playSounds,
            applyNow,
            locked);
    }

    /// <summary><c>RE::ActorEquipManager::GetSingleton()</c></summary>
    public static ActorEquipManager? GetSingleton()
    {
        var result = Bindings.ActorEquipManager.GetSingleton();
        return ActorEquipManager.FromHandle(result);
    }

    /// <summary><c>RE::ActorEquipManager::UnequipItem(RE::Actor*, const RE::EquippedItem*, bool)</c></summary>
    public void UnequipItem(Actor? actor, nint equippedItem, bool queueEquip) =>
        Bindings.ActorEquipManager.UnequipItem(Handle, actor?.Handle ?? 0, equippedItem, queueEquip);

    /// <summary><c>RE::ActorEquipManager::UnequipObject(RE::Actor*, const RE::BGSObjectInstance*, unsigned int, const RE::BGSEquipSlot*, unsigned int, bool, bool, bool, bool, const RE::BGSEquipSlot*)</c></summary>
    public bool UnequipObject(
        Actor? actor,
        BGSObjectInstance? @object,
        uint number,
        BGSEquipSlot? slot,
        uint stackID,
        bool queueEquip,
        bool forceEquip,
        bool playSounds,
        bool applyNow,
        BGSEquipSlot? slotBeingReplaced) =>
        Bindings.ActorEquipManager.UnequipObject(
            Handle,
            actor?.Handle ?? 0,
            @object?.Handle ?? 0,
            number,
            slot?.Handle ?? 0,
            stackID,
            queueEquip,
            forceEquip,
            playSounds,
            applyNow,
            slotBeingReplaced?.Handle ?? 0);

    /// <summary>Enables SDK notifications from this live source. Call on its notifying thread.</summary>
    public void ObserveEquipmentChanges() =>
        Events.ActorEquipManagerEventEvent.ObserveActorEquipManager(Handle);
}
