namespace F4Forge.Net.UI;

/// <summary>Identifies an engine menu by name for type-based menu lookups.</summary>
public interface IMenuName
{
    /// <summary>The name used by the engine UI registry.</summary>
    static abstract string MenuName { get; }
}
