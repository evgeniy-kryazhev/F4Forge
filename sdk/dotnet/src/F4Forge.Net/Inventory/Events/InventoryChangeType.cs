namespace F4Forge.Net.Inventory.Events;

/// <summary>The <see cref="InventoryChangedEvent.ChangeType"/> values reported by the engine.</summary>
public static class InventoryChangeType
{
    /// <summary>A new stack was added to an item already in the inventory.</summary>
    public const string AddStack = "add_stack";

    /// <summary>A stack's count or contents changed, including attached object mods.</summary>
    public const string ChangedStack = "changed_stack";

    /// <summary>An item that was not in the inventory was added.</summary>
    public const string AddNewItem = "add_new_item";

    /// <summary>An item was removed from the inventory.</summary>
    public const string RemoveItem = "remove_item";

    /// <summary>The inventory was cleared.</summary>
    public const string Clear = "clear";

    /// <summary>The inventory weight was recalculated.</summary>
    public const string UpdateWeight = "update_weight";
}
