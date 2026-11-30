namespace F4Forge.Actors;

using F4Forge.Bridge;

/// <summary>Operations on <c>RE::ActorUtils</c>.</summary>
public static class ActorUtils
{
    /// <summary><c>RE::ActorUtils::GetEquippedArmorDamageResistance(RE::Actor*, const RE::ActorValueInfo*)</c></summary>
    public static float GetEquippedArmorDamageResistance(Actor? actor, ActorValueInfo? info) =>
        Bindings.ActorUtils.GetEquippedArmorDamageResistance(actor?.Handle ?? 0, info?.Handle ?? 0);
}
