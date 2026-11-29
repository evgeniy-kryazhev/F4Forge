namespace F4Forge.Actors;

using F4Forge.Bridge;

/// <summary>Operations on <c>RE::CurrentRadiationSourceCount</c>.</summary>
public static class CurrentRadiationSourceCount
{
    /// <summary><c>RE::CurrentRadiationSourceCount::GetEventSource()</c></summary>
    public static nint GetEventSource() =>
        Bindings.CurrentRadiationSourceCount.GetEventSource();
}
