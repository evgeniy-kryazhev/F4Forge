namespace F4Forge.Rendering;

using F4Forge.Bridge;

/// <summary>Operations on <c>RE::BSTempEffectWeaponBlood</c>.</summary>
public static class BSTempEffectWeaponBlood
{
    /// <summary><c>RE::BSTempEffectWeaponBlood::ClearEffectForWeapon(RE::NiAVObject*)</c></summary>
    public static void ClearEffectForWeapon(NiAVObject? weapon3D) =>
        Bindings.BSTempEffectWeaponBlood.ClearEffectForWeapon(weapon3D?.Handle ?? 0);
}
