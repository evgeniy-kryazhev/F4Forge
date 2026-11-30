namespace F4Forge.AI;

using F4Forge.Actors;
using F4Forge.Bridge;
using F4Forge.Forms;
using F4Forge.World;

/// <summary>Operations on <c>RE::AIFormulas</c>.</summary>
public static class AIFormulas
{
    /// <summary><c>RE::AIFormulas::ComputePickpocketSuccess(float, float, int, float, RE::Actor*, RE::Actor*, RE::TESForm*, bool)</c></summary>
    public static uint ComputePickpocketSuccess(
        float thiefSkill,
        float targetSkill,
        int valueStolen,
        float weightStolen,
        Actor? thief,
        Actor? target,
        TESForm? itemPickpocketing,
        bool placingItem) =>
        Bindings.AIFormulas.ComputePickpocketSuccess(
            thiefSkill,
            targetSkill,
            valueStolen,
            weightStolen,
            thief?.Handle ?? 0,
            target?.Handle ?? 0,
            itemPickpocketing?.Handle ?? 0,
            placingItem);

    /// <summary><c>RE::AIFormulas::GetBarterValue(float, float, bool, RE::TESObjectREFR*)</c></summary>
    public static float GetBarterValue(float baseValue, float charisma, bool selling, TESObjectREFR? refTarget) =>
        Bindings.AIFormulas.GetBarterValue(baseValue, charisma, selling, refTarget?.Handle ?? 0);
}
