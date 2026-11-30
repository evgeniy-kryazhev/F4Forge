using System.Reflection;

namespace F4Forge.Configuration;

/// <summary>Owns one plugin's settings. Both plugins and configuration views edit through this context.</summary>
public sealed class ConfigurationContext
{
    private readonly Lock _gate = new();
    private readonly Dictionary<Type, IConfiguration> _byType = [];
    private readonly Dictionary<IConfiguration, ConfigurationSection> _byInstance = new(ReferenceEqualityComparer.Instance);
    private IReadOnlyList<ConfigurationSection> _sections = Array.Empty<ConfigurationSection>();
    private readonly ConfigurationStore? _store;
    internal F4Forge.Hosting.PluginLoadContext? Owner { get; init; }

    /// <summary>Creates an in-memory context.</summary>
    public ConfigurationContext() { }

    internal ConfigurationContext(ConfigurationStore store) => _store = store;

    /// <summary>Raised synchronously on the editing thread after an effective change through SetValue.</summary>
    public event EventHandler<ConfigurationChangedEventArgs>? Changed;

    /// <summary>A snapshot of registrations. The instances in it stay live.</summary>
    public IReadOnlyList<ConfigurationSection> Sections => Volatile.Read(ref _sections);

    /// <summary>Registers and returns a configuration created with its public parameterless constructor.</summary>
    public TConfiguration AddConfiguration<TConfiguration>() where TConfiguration : class, IConfiguration, new()
        => AddConfiguration(static () => new TConfiguration());

    /// <summary>Creates the configuration once per registration type. Repeated calls return the existing instance.</summary>
    public TConfiguration AddConfiguration<TConfiguration>(Func<TConfiguration> factory)
        where TConfiguration : class, IConfiguration
    {
        ArgumentNullException.ThrowIfNull(factory);
        lock (_gate)
        {
            if (_byType.TryGetValue(typeof(TConfiguration), out var existing))
            {
                return (TConfiguration)existing;
            }
            var instance = factory() ?? throw new InvalidOperationException("A configuration factory returned null.");
            if (_byInstance.ContainsKey(instance))
            {
                throw new InvalidOperationException("This configuration instance already has a registration.");
            }
            var section = new ConfigurationSection(instance);
            _store?.Restore(typeof(TConfiguration), section);
            _byType.Add(typeof(TConfiguration), instance);
            _byInstance.Add(instance, section);
            Volatile.Write(ref _sections, Array.AsReadOnly(_byInstance.Values.ToArray()));
            return instance;
        }
    }

    /// <summary>Reads the current property value under the same lock as SetValue.</summary>
    public object? GetValue(IConfiguration configuration, string propertyName)
    {
        lock (_gate)
        {
            return FindProperty(configuration, propertyName).GetValue(configuration);
        }
    }

    /// <summary>Updates an editable property. Returns true when its effective value changed.</summary>
    public bool SetValue(IConfiguration configuration, string propertyName, object? value)
    {
        ConfigurationChangedEventArgs change;
        lock (_gate)
        {
            var property = FindProperty(configuration, propertyName);
            var type = property.PropertyType;
            var rejectsNull = type.IsValueType && Nullable.GetUnderlyingType(type) is null;
            if ((value is null && rejectsNull) || (value is not null && !type.IsInstanceOfType(value)))
            {
                throw new ArgumentException($"Value for {propertyName} must be assignable to {type}.", nameof(value));
            }
            var previous = property.GetValue(configuration);
            if (Equals(previous, value))
            {
                return false;
            }
            property.SetValue(configuration, value);
            var current = property.GetValue(configuration);
            if (Equals(previous, current))
            {
                return false;
            }
            _store?.Save(_byInstance[configuration], property, current);
            change = new ConfigurationChangedEventArgs(configuration, propertyName, previous, current);
        }
        // Plugin handlers may reenter or wait on another plugin. Never run them under the settings lock.
        Changed?.Invoke(this, change);
        return true;
    }

    private PropertyInfo FindProperty(IConfiguration configuration, string propertyName)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentException.ThrowIfNullOrEmpty(propertyName);
        if (!_byInstance.TryGetValue(configuration, out var section))
        {
            throw new ArgumentException("The configuration belongs to a different context or is unregistered.", nameof(configuration));
        }
        if (!section.ByName.TryGetValue(propertyName, out var property))
        {
            throw new ArgumentException($"No editable property named '{propertyName}' exists.", nameof(propertyName));
        }
        return property;
    }
}
