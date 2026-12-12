namespace F4Forge.Net.Inventory;

/// <summary>The engine state of one inventory stack.</summary>
/// <param name="Equipped">Whether the engine reports the stack as equipped.</param>
/// <param name="EquipStateLocked">Whether the stack's equip state is locked.</param>
/// <param name="Temporary">Whether the engine marks the stack as temporary.</param>
/// <param name="DisplayName">The name the engine shows for the stack, including a custom name.</param>
public sealed record InventoryStackStatus(bool Equipped, bool EquipStateLocked, bool Temporary, string DisplayName);
