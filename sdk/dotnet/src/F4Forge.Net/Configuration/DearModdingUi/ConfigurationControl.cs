using System.Collections;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using F4Forge.Net.Serialization;
using F4Forge.Net.UI.DearModdingUi;

namespace F4Forge.Configuration.DearModdingUi;

internal sealed class ConfigurationControl(ConfigEntryBase entry, DearModdingUiField field, object? current,
    object?[]? choices = null)
{
    internal ConfigEntryBase Entry { get; } = entry;
    internal DearModdingUiField Field { get; private set; } = field;
    internal object? Current { get; set; } = current;

    internal static ConfigurationControl? Create(ConfigEntryBase entry, string generation)
    {
        var definition = entry.Definition;
        var identity = $"{definition.Section}\0{definition.Key}";
        var id = $"{generation}.{Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(identity)))}";
        var description = entry.Description.Description;
        var label = Label(description.Length == 0 ? definition.ToString() : $"{definition} — {description}");
        var current = entry.GetValue();
        var rule = entry.Description.AcceptableValues;
        var ruleType = rule?.GetType();
        var ruleKind = ruleType is { IsGenericType: true } ? ruleType.GetGenericTypeDefinition() : null;

        if (ruleKind == typeof(AcceptableValueList<>))
        {
            var values = (IEnumerable)ruleType!.GetProperty(nameof(AcceptableValueList<int>.Values))!.GetValue(rule)!;
            return Choice(entry, id, label, current, values);
        }
        if (current is bool boolean)
        {
            return new ConfigurationControl(entry, new DearModdingUiField(id, label, "bool", boolean), current);
        }
        if (entry.SettingType.IsEnum && !entry.SettingType.IsDefined(typeof(FlagsAttribute), inherit: false))
        {
            return Choice(entry, id, label, current, Enum.GetValues(entry.SettingType));
        }
        if (ruleKind == typeof(AcceptableValueRange<>))
        {
            var minimum = ruleType!.GetProperty(nameof(AcceptableValueRange<int>.Minimum))!.GetValue(rule)!;
            var maximum = ruleType.GetProperty(nameof(AcceptableValueRange<int>.Maximum))!.GetValue(rule)!;
            return Slider(entry, id, label, current, minimum, maximum);
        }
        return null;
    }

    internal object? ReadEdit(object? input, IDataSerializer serializer)
    {
        var payload = serializer.Serialize(input);
        object? value;
        object displayed;
        if (choices is not null)
        {
            var option = serializer.Deserialize<string>(payload);
            var index = Array.FindIndex(Field.Options!, item => item.Id == option);
            if (index < 0)
            {
                throw new FormatException("Unknown settings option.");
            }
            value = choices[index];
            displayed = option;
        }
        else if (Field.Type == "int")
        {
            var number = serializer.Deserialize<int>(payload);
            if (number < (int)Field.Min! || number > (int)Field.Max!)
            {
                throw new FormatException("The value is outside the slider range.");
            }
            value = ConfigValue.Parse(Entry.SettingType, ConfigValue.Format(number));
            displayed = number;
        }
        else if (Field.Type == "float")
        {
            var number = serializer.Deserialize<float>(payload);
            if (!float.IsFinite(number) || number < (float)Field.Min! || number > (float)Field.Max!)
            {
                throw new FormatException("The value is outside the slider range.");
            }
            value = displayed = number;
        }
        else
        {
            value = displayed = serializer.Deserialize<bool>(payload);
        }
        Field = Field with { Value = displayed };
        return value;
    }

    internal bool HasSameField(ConfigurationControl other)
    {
        var left = Field;
        var right = other.Field;
        return (left with { Options = null }) == (right with { Options = null }) &&
            ConfigValue.Equal(left.Value, right.Value) &&
            (left.Options is null ? right.Options is null :
                right.Options is not null && left.Options.SequenceEqual(right.Options));
    }

    internal static string Label(string text)
    {
        var label = new StringBuilder();
        var byteCount = 0;
        foreach (var rune in text.Replace("##", "# #", StringComparison.Ordinal).EnumerateRunes())
        {
            var character = Rune.IsControl(rune) ? new Rune(' ') : rune;
            byteCount += character.Utf8SequenceLength;
            if (byteCount > 255)
            {
                break;
            }
            label.Append(character.ToString());
        }
        var result = label.ToString();
        return string.IsNullOrWhiteSpace(result) ? "Settings" : result;
    }

    private static ConfigurationControl? Choice(ConfigEntryBase entry, string id, string label, object? current, IEnumerable values)
    {
        var options = new List<DearModdingUiOption>();
        var choices = new List<object?>();
        string? selected = null;
        foreach (var value in values)
        {
            if (choices.Any(choice => ConfigValue.Equal(choice, value)))
            {
                continue;
            }
            if (options.Count == 128)
            {
                return null;
            }
            var optionId = options.Count.ToString(CultureInfo.InvariantCulture);
            options.Add(new DearModdingUiOption(optionId, Label(ConfigValue.Format(value))));
            choices.Add(value);
            if (ConfigValue.Equal(value, current))
            {
                selected = optionId;
            }
        }
        return selected is null ? null :
            new ConfigurationControl(entry, new DearModdingUiField(id, label, "choice", selected, Options: options.ToArray()),
                current, choices.ToArray());
    }

    private static ConfigurationControl? Slider(ConfigEntryBase entry, string id, string label,
        object? current, object minimum, object maximum)
    {
        if (current is float single && minimum is float low && maximum is float high)
        {
            const float limit = float.MaxValue / 2;
            if (low >= -limit && high <= limit && low < high && single >= low && single <= high)
            {
                return new ConfigurationControl(entry, new DearModdingUiField(id, label, "float", single, low, high), current);
            }
        }
        else if (current is sbyte or byte or short or ushort or int or uint or long or ulong)
        {
            var lowInteger = Convert.ToDecimal(minimum, CultureInfo.InvariantCulture);
            var highInteger = Convert.ToDecimal(maximum, CultureInfo.InvariantCulture);
            var value = Convert.ToDecimal(current, CultureInfo.InvariantCulture);
            if (lowInteger >= int.MinValue / 2 && highInteger <= int.MaxValue / 2 &&
                lowInteger < highInteger && value >= lowInteger && value <= highInteger)
            {
                return new ConfigurationControl(entry,
                    new DearModdingUiField(id, label, "int", (int)value, (int)lowInteger, (int)highInteger), current);
            }
        }
        return null;
    }
}
