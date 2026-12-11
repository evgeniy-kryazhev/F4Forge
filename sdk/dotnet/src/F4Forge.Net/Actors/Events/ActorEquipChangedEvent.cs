using F4Forge.Net.Events;

namespace F4Forge.Net.Actors.Events;

/// <summary>An actor equipped or unequipped an inventory item.</summary>
/// <param name="ActorFormId">The actor reference ID.</param>
/// <param name="ItemFormId">The base item ID, or zero when absent.</param>
/// <param name="StackIndex">The inventory stack position, as reported by the engine.</param>
/// <param name="Equipped">True when the item was equipped; false when it was unequipped.</param>
public sealed record ActorEquipChangedEvent(uint ActorFormId, uint ItemFormId, uint StackIndex, bool Equipped) : IGameEvent
{
    /// <inheritdoc />
    public static string EventName => "game.actor.equip.changed";
}
