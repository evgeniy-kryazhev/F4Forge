namespace F4Forge.World;

using F4Forge.Bridge;

/// <summary>Operations on <c>RE::TESHarvestEvent::ItemHarvested</c>.</summary>
public static class TESHarvestEventItemHarvested
{
    /// <summary><c>RE::TESHarvestEvent::ItemHarvested::GetEventSource()</c></summary>
    public static nint GetEventSource() =>
        Bindings.TESHarvestEventItemHarvested.GetEventSource();
}
