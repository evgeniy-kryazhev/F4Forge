using F4Forge.Net.Events;

namespace F4Forge.Net.Actors.Events;

/// <summary>A reference's 3D was loaded or unloaded.</summary>
/// <param name="FormId">The reference ID.</param>
/// <param name="Loaded">True when the object was loaded; false when it was unloaded.</param>
public sealed record ObjectLoadedEvent(uint FormId, bool Loaded) : IGameEvent
{
    /// <inheritdoc />
    public static string EventName => "game.object.loaded";
}
