using System.Reflection;
using System.Runtime.CompilerServices;

namespace F4Forge.Configuration;

/// <summary>One live configuration and its editable properties, discovered at registration.</summary>
public sealed class ConfigurationSection
{
    internal ConfigurationSection(IConfiguration instance)
    {
        Instance = instance;
        var properties = instance.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public)
            .Where(property => property.GetMethod is { IsPublic: true }
                && property.SetMethod is { IsPublic: true } setter
                && property.GetIndexParameters().Length == 0
                && !setter.ReturnParameter.GetRequiredCustomModifiers().Contains(typeof(IsExternalInit)))
            .OrderBy(property => property.Name, StringComparer.Ordinal)
            .ToArray();
        Properties = Array.AsReadOnly(properties);
        ByName = properties.ToDictionary(property => property.Name, StringComparer.Ordinal);
    }

    /// <summary>The same object returned to the plugin.</summary>
    public IConfiguration Instance { get; }
    /// <summary>Editable inherited and declared properties.</summary>
    public IReadOnlyList<PropertyInfo> Properties { get; }
    internal IReadOnlyDictionary<string, PropertyInfo> ByName { get; }
}
