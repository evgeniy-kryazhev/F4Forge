namespace F4Forge.Net.Inventory;

/// <summary>The outcome of attaching or removing an object modification on an inventory stack.
/// The inventory is read again after the change, because stacks can split or merge.</summary>
/// <param name="Success">The engine's success flag for the change.</param>
/// <param name="StackIndex">Position of the resulting stack, or null if it could not be found.</param>
/// <param name="Fingerprint">Fingerprint of the resulting stack, or null if it could not be found.</param>
public sealed record ObjectModChange(bool Success, uint? StackIndex, ulong? Fingerprint)
{
    /// <summary>Creates a descriptor for the resulting stack.</summary>
    /// <param name="original">The descriptor the change was made with.</param>
    /// <returns>A descriptor for the changed stack, or null if the stack could not be found.</returns>
    public InventoryItemInstance? Instance(InventoryItemInstance original)
    {
        ArgumentNullException.ThrowIfNull(original);
        return StackIndex is { } stackIndex && Fingerprint is { } fingerprint
            ? original with { StackIndex = stackIndex, Fingerprint = fingerprint }
            : null;
    }
}
