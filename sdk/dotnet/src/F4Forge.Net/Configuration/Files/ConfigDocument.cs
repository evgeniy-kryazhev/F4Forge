using System.Text;

namespace F4Forge.Configuration;

internal static class ConfigDocument
{
    private static readonly UTF8Encoding Utf8 = new(false, true);

    internal static Dictionary<ConfigDefinition, ConfigStore.StoredValue> Parse(byte[] bytes)
    {
        // Accept an optional UTF-8 BOM, while rejecting invalid UTF-8 and other encodings.
        ReadOnlySpan<byte> input = bytes;
        if (input.StartsWith("\uFEFF"u8))
        {
            input = input[3..];
        }
        using var reader = new StringReader(Utf8.GetString(input));
        Dictionary<ConfigDefinition, ConfigStore.StoredValue> values = [];
        string? section = null;
        var lineNumber = 0;
        while (reader.ReadLine() is { } line)
        {
            lineNumber++;
            var text = line.Trim();
            if (text.Length == 0 || text[0] is '#' or ';')
            {
                continue;
            }
            try
            {
                if (text.StartsWith('[') && text.EndsWith(']'))
                {
                    section = text[1..^1].Trim();
                    ConfigDefinition.ValidateName(section, nameof(section));
                    continue;
                }
                var separator = text.IndexOf('=');
                if (section is null || separator < 0)
                {
                    throw new FormatException("Expected a section header or a key-value pair inside a section.");
                }
                var definition = new ConfigDefinition(section, text[..separator].TrimEnd());
                var value = text[(separator + 1)..].TrimStart();
                if (value.StartsWith('"'))
                {
                    _ = ConfigValue.Unquote(value);
                }
                else if (value.Any(char.IsControl))
                {
                    throw new FormatException("Control characters in a value must be escaped inside quotes.");
                }
                if (!values.TryAdd(definition, new ConfigStore.StoredValue(value, $"Line {lineNumber}")))
                {
                    throw new FormatException($"Duplicate setting {definition}.");
                }
            }
            catch (Exception exception) when (exception is FormatException or ArgumentException)
            {
                throw new FormatException($"Line {lineNumber}: {exception.Message}", exception);
            }
        }
        return values;
    }

    internal static byte[] Write(IReadOnlyDictionary<ConfigDefinition, ConfigStore.StoredValue> raw,
        IEnumerable<ConfigEntryBase> entries)
    {
        var known = entries.ToDictionary(entry => entry.Definition);
        var definitions = raw.Keys.Union(known.Keys)
            .OrderBy(definition => definition.Section, StringComparer.Ordinal)
            .ThenBy(definition => definition.Key, StringComparer.Ordinal);
        var text = new StringBuilder("## F4Forge plugin configuration\n");
        string? section = null;
        foreach (var definition in definitions)
        {
            if (section != definition.Section)
            {
                section = definition.Section;
                text.Append("\n[").Append(section).Append("]\n");
            }
            text.Append('\n');
            string value;
            if (known.TryGetValue(definition, out var entry))
            {
                AppendComment(text, entry.Description.Description);
                AppendComment(text, $"Type: {entry.SettingType.Name}");
                AppendComment(text, $"Default: {ConfigValue.Format(entry.DefaultValue)}");
                AppendComment(text, entry.Constraint);
                value = ConfigValue.Format(entry.CurrentValue);
            }
            else
            {
                value = raw[definition].Text;
            }
            text.Append(definition.Key).Append(" = ").Append(value).Append('\n');
        }
        return Utf8.GetBytes(text.ToString());
    }

    private static void AppendComment(StringBuilder text, string? comment)
    {
        if (string.IsNullOrEmpty(comment))
        {
            return;
        }
        using var lines = new StringReader(comment);
        while (lines.ReadLine() is { } line)
        {
            text.Append("# ").Append(line).Append('\n');
        }
    }
}
