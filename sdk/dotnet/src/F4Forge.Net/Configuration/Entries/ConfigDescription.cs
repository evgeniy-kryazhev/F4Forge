namespace F4Forge.Configuration;

/// <summary>Describes a setting and optionally restricts its values.</summary>
public sealed class ConfigDescription
{
    /// <summary>Creates metadata for a configuration setting.</summary>
    /// <param name="description">Human-readable text written above the setting.</param>
    /// <param name="acceptableValues">The optional validation rule.</param>
    public ConfigDescription(string description, AcceptableValueBase? acceptableValues = null)
    {
        ArgumentNullException.ThrowIfNull(description);
        Description = description;
        AcceptableValues = acceptableValues;
    }

    /// <summary>Gets the human-readable description.</summary>
    public string Description { get; }

    /// <summary>Gets the optional validation rule.</summary>
    public AcceptableValueBase? AcceptableValues { get; }
}
