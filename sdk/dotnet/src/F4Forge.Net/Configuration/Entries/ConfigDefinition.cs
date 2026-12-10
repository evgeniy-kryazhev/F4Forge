namespace F4Forge.Configuration;

/// <summary>Identifies a configuration setting by its section and key.</summary>
public sealed record ConfigDefinition
{
    /// <summary>Creates a case-sensitive setting identifier.</summary>
    /// <param name="section">The section name.</param>
    /// <param name="key">The setting name within the section.</param>
    public ConfigDefinition(string section, string key)
    {
        ValidateName(section, nameof(section));
        ValidateName(key, nameof(key));
        Section = section;
        Key = key;
    }

    /// <summary>Gets the section name.</summary>
    public string Section { get; }

    /// <summary>Gets the setting name.</summary>
    public string Key { get; }

    /// <inheritdoc />
    public override string ToString() => $"[{Section}] {Key}";

    internal static void ValidateName(string name, string parameter)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name, parameter);
        if (name != name.Trim() || name[0] is '#' or ';' ||
            name.Any(character => char.IsControl(character) || character is '[' or ']' or '='))
        {
            throw new ArgumentException("A configuration name cannot contain CFG delimiters, control characters, or outer whitespace.", parameter);
        }
    }
}
