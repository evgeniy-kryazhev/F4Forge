using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace F4Forge.Configuration;

// One store per plugin. The owning context serializes reads and writes.
internal sealed class ConfigurationStore(string directory, Action<string> warn)
{
    private sealed record FileState(string Path, JsonObject Values);
    private readonly Dictionary<ConfigurationSection, FileState> _files = [];
    private static readonly JsonSerializerOptions FileOptions = new() { WriteIndented = true };

    public void Restore(Type registrationType, ConfigurationSection section)
    {
        var name = Uri.EscapeDataString(registrationType.FullName ?? registrationType.Name);
        var path = Path.Combine(directory, name + ".json");
        JsonObject values = [];
        if (File.Exists(path))
        {
            try
            {
                values = JsonNode.Parse(File.ReadAllText(path)) as JsonObject
                    ?? throw new JsonException("Expected a JSON object.");
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException or JsonException)
            {
                warn($"Cannot read {path}: {error.Message}. Using plugin defaults.");
            }
        }
        _files.Add(section, new FileState(path, values));
        foreach (var property in section.Properties)
        {
            if (!values.TryGetPropertyValue(property.Name, out var stored))
            {
                continue;
            }
            try
            {
                var restored = JsonSerializer.Deserialize(stored, property.PropertyType);
                property.SetValue(section.Instance, restored);
            }
            catch (Exception error) when (error is JsonException or NotSupportedException or TargetInvocationException or ArgumentException)
            {
                warn($"Cannot restore {path}, property {property.Name}: {error.GetBaseException().Message}");
            }
        }
    }

    public void Save(ConfigurationSection section, PropertyInfo property, object? value)
    {
        var file = _files[section];
        var temporaryPath = file.Path + ".tmp";
        try
        {
            file.Values[property.Name] = JsonSerializer.SerializeToNode(value, property.PropertyType);
            Directory.CreateDirectory(directory);
            File.WriteAllText(temporaryPath, file.Values.ToJsonString(FileOptions));
            File.Move(temporaryPath, file.Path, overwrite: true);
        }
        catch (Exception error)
        {
            // Plugin converters may throw arbitrary exceptions. The live edit has already succeeded.
            warn($"Cannot save {property.Name} to {file.Path}: {error.Message}");
        }
    }
}
