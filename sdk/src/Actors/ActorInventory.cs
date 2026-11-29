namespace F4Forge.Actors;

using F4Forge.Forms;
using F4Forge.World;

/// <summary>A view of a live actor's inventory. Counts are queried on each call.</summary>
public sealed class ActorInventory
{
    private readonly WorldObject _owner;

    internal ActorInventory(WorldObject owner) => _owner = owner;

    /// <summary>Gets the quantity of an item by its base form. Returns zero if the lookup fails.</summary>
    public uint GetItemCount(GameForm item)
    {
        return TryGetItemCount(item, out var count) ? count : 0;
    }

    /// <summary>Queries the engine for an item count. Set countComponent to count crafting components.</summary>
    public bool TryGetItemCount(GameForm item, out uint count, bool countComponent = false) =>
        _owner.TryGetItemCount(item, out count, countComponent);
}
