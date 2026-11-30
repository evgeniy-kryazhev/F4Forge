namespace F4Forge.Actors;

using F4Forge.Bridge;

/// <summary>Operations on <c>RE::LevelIncrease</c>.</summary>
public static class LevelIncrease
{
    /// <summary><c>RE::LevelIncrease::GetEventSource()</c></summary>
    public static nint GetEventSource() =>
        Bindings.LevelIncrease.GetEventSource();
}
