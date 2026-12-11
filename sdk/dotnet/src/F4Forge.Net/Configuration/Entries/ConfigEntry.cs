namespace F4Forge.Configuration;

/// <summary>A configuration setting with a strongly typed value.</summary>
/// <typeparam name="T">The setting's value type.</typeparam>
public sealed class ConfigEntry<T> : ConfigEntryBase
{
    internal ConfigEntry(ConfigStore owner, ConfigDefinition definition, T defaultValue, ConfigDescription description,
        string? constraint) : base(owner, definition, typeof(T), defaultValue, description, constraint)
    {
    }

    /// <summary>Gets the initial default value.</summary>
    public new T DefaultValue => (T)base.DefaultValue!;

    /// <summary>Gets or sets the current value. Rejected assignments leave it unchanged and are logged.</summary>
    public T Value
    {
        get => (T)GetValue()!;
        set => SetValue(value);
    }
}
