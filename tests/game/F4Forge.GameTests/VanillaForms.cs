namespace F4Forge.GameTests;

// Form IDs from Fallout4.esm that every installation has.
internal static class VanillaForms
{
    public const uint Player = 0x00000014;
    public const uint HealthActorValue = 0x000002D4;
    public const uint Stimpak = 0x00023736;

    // Load-order index 0x7F is never used by a real load order.
    public const uint Missing = 0x7F000800;
}
