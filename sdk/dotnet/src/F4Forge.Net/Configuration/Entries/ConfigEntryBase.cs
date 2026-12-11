namespace F4Forge.Configuration;

/// <summary>Exposes metadata shared by all configuration entries.</summary>
public abstract class ConfigEntryBase
{
    private readonly ConfigStore _owner;
    internal EventHandler<SettingChangedEventArgs>? ChangedHandlers;

    internal ConfigEntryBase(ConfigStore owner, ConfigDefinition definition, Type settingType, object? defaultValue,
        ConfigDescription description, string? constraint)
    {
        _owner = owner;
        Definition = definition;
        SettingType = settingType;
        DefaultValue = defaultValue;
        Description = description;
        Constraint = constraint;
        CurrentValue = defaultValue;
    }

    /// <summary>Gets the setting's section and key.</summary>
    public ConfigDefinition Definition { get; }

    /// <summary>Gets the setting's declared value type.</summary>
    public Type SettingType { get; }

    /// <summary>Gets the initial default value.</summary>
    public object? DefaultValue { get; }

    /// <summary>Gets the setting's description and optional validation rule.</summary>
    public ConfigDescription Description { get; }

    /// <summary>Occurs after this entry changes, on the caller's thread or the automatic reload worker.</summary>
    /// <remarks>Use the plugin's game-thread dispatcher for game operations. Handlers should be synchronous.</remarks>
    public event EventHandler<SettingChangedEventArgs> SettingChanged
    {
        add => _owner.AddHandler(ref ChangedHandlers, value);
        remove => _owner.RemoveHandler(ref ChangedHandlers, value);
    }

    /// <summary>Restores the default through the same validation, saving and notification path as a regular assignment.</summary>
    public void ResetToDefault() => _owner.SetValue(this, DefaultValue);

    internal object? CurrentValue { get; set; }
    internal string? Constraint { get; }
    internal object? GetValue() => _owner.GetValue(this);
    internal void SetValue(object? value) => _owner.SetValue(this, value);

    internal string? Validate(object? value)
    {
        try
        {
            if (Description.AcceptableValues is { } rule && !rule.IsValid(value))
            {
                return $"Value rejected. {Constraint}";
            }
            return null;
        }
        catch (Exception exception)
        {
            return $"Validation failed: {exception.Message}";
        }
    }
}
