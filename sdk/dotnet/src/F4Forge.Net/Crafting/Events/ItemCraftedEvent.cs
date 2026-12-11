using F4Forge.Net.Events;

namespace F4Forge.Net.Crafting.Events;

/// <summary>An item was crafted at a workbench.</summary>
/// <param name="WorkbenchFormId">The workbench base furniture ID, or zero when absent.</param>
/// <param name="RecipeFormId">The constructible object (recipe) ID, or zero when absent.</param>
/// <param name="CreatedItemFormId">The recipe's created object ID, or zero when absent.</param>
public sealed record ItemCraftedEvent(uint WorkbenchFormId, uint RecipeFormId, uint CreatedItemFormId) : IGameEvent
{
    /// <inheritdoc />
    public static string EventName => "game.item.crafted";
}
