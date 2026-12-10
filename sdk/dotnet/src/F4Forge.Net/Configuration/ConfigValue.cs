using System.Globalization;
using System.Text;

namespace F4Forge.Configuration;

internal static class ConfigValue
{
    private static readonly CultureInfo Culture = CultureInfo.InvariantCulture;

    internal static bool Supports(Type type) => type.IsEnum || Type.GetTypeCode(type) is
        TypeCode.Boolean or TypeCode.String or TypeCode.Byte or TypeCode.SByte or
        TypeCode.Int16 or TypeCode.UInt16 or TypeCode.Int32 or TypeCode.UInt32 or
        TypeCode.Int64 or TypeCode.UInt64 or TypeCode.Single or TypeCode.Double or TypeCode.Decimal;

    internal static object? Parse(Type type, string text)
    {
        if (type.IsEnum)
        {
            return Enum.Parse(type, text, ignoreCase: true);
        }
        return Type.GetTypeCode(type) switch
        {
            TypeCode.String => text == "null" ? null : text.StartsWith('"') ? Unquote(text) : text,
            TypeCode.Boolean => bool.Parse(text),
            TypeCode.Byte => byte.Parse(text, NumberStyles.Integer, Culture),
            TypeCode.SByte => sbyte.Parse(text, NumberStyles.Integer, Culture),
            TypeCode.Int16 => short.Parse(text, NumberStyles.Integer, Culture),
            TypeCode.UInt16 => ushort.Parse(text, NumberStyles.Integer, Culture),
            TypeCode.Int32 => int.Parse(text, NumberStyles.Integer, Culture),
            TypeCode.UInt32 => uint.Parse(text, NumberStyles.Integer, Culture),
            TypeCode.Int64 => long.Parse(text, NumberStyles.Integer, Culture),
            TypeCode.UInt64 => ulong.Parse(text, NumberStyles.Integer, Culture),
            TypeCode.Single => ParseSingle(text),
            TypeCode.Double => ParseDouble(text),
            TypeCode.Decimal => decimal.Parse(text, NumberStyles.Float, Culture),
            _ => throw new NotSupportedException($"Configuration settings do not support {type}.")
        };
    }

    internal static string Format(object? value) => value switch
    {
        null => "null",
        string text => Quote(text),
        bool boolean => boolean ? "true" : "false",
        float single => single.ToString("R", Culture),
        double number => number.ToString("R", Culture),
        IFormattable formattable => formattable.ToString(null, Culture),
        _ => throw new NotSupportedException($"Configuration settings do not support {value.GetType()}.")
    };

    internal static bool Equal(object? left, object? right) => left switch
    {
        // Signed zero is distinguishable by operations such as division.
        float single when single == 0 && right is float other && other == 0 =>
            BitConverter.SingleToInt32Bits(single) == BitConverter.SingleToInt32Bits(other),
        double number when number == 0 && right is double other && other == 0 =>
            BitConverter.DoubleToInt64Bits(number) == BitConverter.DoubleToInt64Bits(other),
        _ => Equals(left, right)
    };

    private static float ParseSingle(string text)
    {
        var value = float.Parse(text, NumberStyles.Float, Culture);
        CheckInfinity(value, text);
        return value;
    }

    private static double ParseDouble(string text)
    {
        var value = double.Parse(text, NumberStyles.Float, Culture);
        CheckInfinity(value, text);
        return value;
    }

    private static void CheckInfinity(double value, string text)
    {
        if (double.IsInfinity(value) &&
            !text.Equals(value.ToString(Culture), StringComparison.OrdinalIgnoreCase) &&
            !(value > 0 && text.Equals("+Infinity", StringComparison.OrdinalIgnoreCase)))
        {
            throw new OverflowException("The number is outside the supported range.");
        }
    }

    private static string Quote(string text)
    {
        var escaped = new StringBuilder(text.Length + 2).Append('"');
        for (var index = 0; index < text.Length; index++)
        {
            var character = text[index];
            switch (character)
            {
                case '"': escaped.Append("\\\""); break;
                case '\\': escaped.Append("\\\\"); break;
                case '\r': escaped.Append("\\r"); break;
                case '\n': escaped.Append("\\n"); break;
                case '\t': escaped.Append("\\t"); break;
                default:
                    if (char.IsSurrogatePair(text, index))
                    {
                        escaped.Append(character).Append(text[++index]);
                    }
                    else if (char.IsControl(character) || char.IsSurrogate(character) || character is '\u2028' or '\u2029')
                    {
                        escaped.Append("\\u").Append(((int)character).ToString("X4", Culture));
                    }
                    else
                    {
                        escaped.Append(character);
                    }
                    break;
            }
        }
        return escaped.Append('"').ToString();
    }

    internal static string Unquote(string text)
    {
        var value = new StringBuilder(text.Length);
        for (var index = 1; index < text.Length; index++)
        {
            var character = text[index];
            if (character == '"' && index == text.Length - 1)
            {
                return value.ToString();
            }
            if (character == '"' || char.IsControl(character))
            {
                break;
            }
            if (character != '\\')
            {
                value.Append(character);
                continue;
            }
            if (++index >= text.Length)
            {
                break;
            }
            value.Append(text[index] switch
            {
                '"' => '"',
                '\\' => '\\',
                'r' => '\r',
                'n' => '\n',
                't' => '\t',
                'u' => ReadUnicodeEscape(text, ref index),
                _ => throw new FormatException("Invalid escape in quoted CFG value.")
            });
        }
        throw new FormatException("Invalid or unterminated quoted CFG value.");
    }

    private static char ReadUnicodeEscape(string text, ref int index)
    {
        if (text.Length - index < 5 ||
            !ushort.TryParse(text.AsSpan(index + 1, 4), NumberStyles.AllowHexSpecifier, Culture, out var value))
        {
            throw new FormatException("A CFG Unicode escape requires four hexadecimal digits.");
        }
        index += 4;
        return (char)value;
    }
}
