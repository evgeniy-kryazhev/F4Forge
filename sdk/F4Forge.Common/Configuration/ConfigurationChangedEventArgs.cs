namespace F4Forge.Configuration;

/// <summary>A change already applied to the registered configuration instance.</summary>
public sealed class ConfigurationChangedEventArgs(
    IConfiguration configuration, string propertyName, object? oldValue, object? newValue) : EventArgs
{
    /// <summary>The live instance that was edited.</summary>
    public IConfiguration Configuration { get; } = configuration;
    /// <summary>The CLR property name.</summary>
    public string PropertyName { get; } = propertyName;
    /// <summary>The value before the setter ran.</summary>
    public object? OldValue { get; } = oldValue;
    /// <summary>The value returned by the getter after the setter ran.</summary>
    public object? NewValue { get; } = newValue;
}
