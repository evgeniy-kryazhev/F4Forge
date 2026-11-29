namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.Magic;

/// <summary>Operations on <c>RE::nsStatsMenuUtils</c>.</summary>
public static class NsStatsMenuUtils
{
    /// <summary><c>RE::nsStatsMenuUtils::GetEffectDisplayInfo(RE::MagicItem*, RE::EffectItem*, float &amp;, float &amp;)</c></summary>
    public unsafe static void GetEffectDisplayInfo(MagicItem? item, EffectItem? effect, ref float magnitude, ref float duration)
    {
        fixed (float* magnitudePointer = &magnitude)
        fixed (float* durationPointer = &duration)
        {
            Bindings.NsStatsMenuUtils.GetEffectDisplayInfo(
                item?.Handle ?? 0,
                effect?.Handle ?? 0,
                (nint)magnitudePointer,
                (nint)durationPointer);
        }
    }
}
