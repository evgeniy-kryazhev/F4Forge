namespace F4Forge.Net.UI;

/// <summary>Copied state of an engine menu instance.</summary>
/// <param name="Name">The registered name of the menu.</param>
/// <param name="IsOpen">Whether the instance is on the menu stack.</param>
/// <param name="UsesCursor">Whether the instance uses the cursor.</param>
/// <param name="HasMovie">Whether the instance has a Scaleform movie.</param>
/// <param name="RendererName">The name of its custom renderer, or an empty string.</param>
public sealed record MenuSnapshot(string Name, bool IsOpen, bool UsesCursor, bool HasMovie, string RendererName);
