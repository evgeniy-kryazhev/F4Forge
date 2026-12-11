namespace F4Forge.Net.Inventory;

/// <summary>A copied description of one stack in an inventory.</summary>
/// <param name="ItemFormId">Base item form.</param>
/// <param name="StackIndex">Position of the stack among the stacks of the same base item.</param>
/// <param name="Count">Number of items in the stack.</param>
/// <param name="Equipped">Whether the stack is equipped.</param>
/// <param name="Mods">Attached object modifications in engine order.</param>
/// <param name="Fingerprint">Hash of the modifications, count and equipped state when the stack was read.</param>
/// <param name="DisplayName">Name shown in menus, including a custom name.</param>
/// <param name="QuestItem">Whether the stack is a quest item.</param>
/// <param name="Value">Unscaled value of one item.</param>
/// <param name="Weight">Weight of one item.</param>
/// <param name="HealthPercent">Condition reported by the stack's extra data, or null if it has none.</param>
public sealed record InventoryItemSnapshot(
    uint ItemFormId,
    uint StackIndex,
    uint Count,
    bool Equipped,
    IReadOnlyList<ObjectModSlot> Mods,
    ulong Fingerprint,
    string DisplayName,
    bool QuestItem,
    int Value,
    float Weight,
    float? HealthPercent);
