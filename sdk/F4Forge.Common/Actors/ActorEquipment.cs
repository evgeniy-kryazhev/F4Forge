namespace F4Forge.Actors;

using F4Forge.Bridge;
using F4Forge.Forms;

/// <summary>Changes a live actor's equipment using item base forms and the game's default slot.</summary>
public sealed class ActorEquipment
{
    private readonly Actor _actor;

    internal ActorEquipment(Actor actor) => _actor = actor;

    /// <summary>Equips the specified quantity from an inventory stack. Returns whether the engine accepted the request.</summary>
    public bool Equip(GameForm item, uint count = 1, uint stackId = 0)
    {
        var manager = GetManagerForItem(item, count);
        if (manager == 0)
        {
            return false;
        }

        using var instance = Bindings.BGSObjectInstance.Create(item.Handle, instanceData: 0);
        return Bindings.ActorEquipManager.EquipObject(manager, _actor.Handle, instance.Address,
            stackID: stackId, number: count, slot: 0, queueEquip: false, forceEquip: false,
            playSounds: true, applyNow: true, locked: false);
    }

    /// <summary>Unequips the specified quantity from an inventory stack. Returns whether the engine accepted the request.</summary>
    public bool Unequip(GameForm item, uint count = 1, uint stackId = 0)
    {
        var manager = GetManagerForItem(item, count);
        if (manager == 0)
        {
            return false;
        }

        using var instance = Bindings.BGSObjectInstance.Create(item.Handle, instanceData: 0);
        return Bindings.ActorEquipManager.UnequipObject(manager, _actor.Handle, instance.Address,
            number: count, slot: 0, stackID: stackId, queueEquip: false, forceEquip: false,
            playSounds: true, applyNow: true, slotBeingReplaced: 0);
    }

    private static nint GetManagerForItem(GameForm item, uint count)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentOutOfRangeException.ThrowIfZero(count);
        if (!Bindings.TESForm.IsBoundObject(item.Handle))
        {
            return 0;
        }
        return Bindings.ActorEquipManager.GetSingleton();
    }
}
