namespace F4Forge.Net.Inventory;

/// <summary>The weight of one item of a stack before and after the owner's adjustments.</summary>
/// <param name="BaseWeight">The item's weight, including the weight of its modifications.</param>
/// <param name="Weight">The weight after the owner's adjustments, such as perks.</param>
/// <param name="WholeStack">Whether the engine applies the adjustment to the stack as a whole rather than to each item.</param>
public sealed record AdjustedItemWeight(float BaseWeight, float Weight, bool WholeStack);
