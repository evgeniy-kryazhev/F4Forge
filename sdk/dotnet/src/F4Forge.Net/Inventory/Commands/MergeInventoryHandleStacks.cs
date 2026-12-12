using F4Forge.Net.Operations;

namespace F4Forge.Net.Inventory.Commands;

/// <summary>Merges the identical stacks of the inventory item that an engine inventory handle refers to.
/// Stack descriptors read before the merge become invalid; read the inventory again afterwards.</summary>
/// <param name="Handle">The engine's inventory handle; this is not a Form ID.</param>
/// <remarks>The result is false when the engine does not know the handle or merged nothing.</remarks>
public sealed record MergeInventoryHandleStacks(uint Handle) : ICommand<bool>
{
    /// <inheritdoc />
    public string MethodName => "inventory.merge_handle_stacks";

    /// <inheritdoc />
    public object Arguments => new { Handle };
}
