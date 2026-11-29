namespace F4Forge.Inventory;

using F4Forge.Bridge;

/// <summary>Operations on <c>RE::PowerArmorLightData</c>.</summary>
public static class PowerArmorLightData
{
    /// <summary><c>RE::PowerArmorLightData::GetEventSource()</c></summary>
    public static nint GetEventSource() =>
        Bindings.PowerArmorLightData.GetEventSource();
}
