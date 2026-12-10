using System;
using System.Collections.Generic;
using System.Linq;

namespace F4Forge.GeneratorApi;

// Shared by the native planner/emitter and the Roslyn generator. A mapping
// is admitted only when both ends implement the same owned wire contract.
internal sealed class WireType(string cpp, string managed, bool form = false)
{
    internal string Cpp { get; } = cpp;
    internal string Managed { get; } = managed;
    internal bool Form { get; } = form;
}

internal static class BindingTypes
{
    internal static readonly Dictionary<string, string> Scalars = new(StringComparer.Ordinal)
    {
        ["bool"] = "bool", ["std::int8_t"] = "sbyte", ["std::uint8_t"] = "byte",
        ["std::int16_t"] = "short", ["std::uint16_t"] = "ushort",
        ["std::int32_t"] = "int", ["std::uint32_t"] = "uint",
        ["std::int64_t"] = "long", ["std::uint64_t"] = "ulong",
        ["std::size_t"] = "ulong", ["float"] = "float", ["double"] = "double",
        ["int"] = "int", ["unsigned int"] = "uint",
        ["int32_t"] = "int", ["uint32_t"] = "uint",
        ["TESFormID"] = "uint", ["BSFixedString"] = "string",
        ["NiPoint3"] = "Position", ["std::string"] = "string", ["std::string_view"] = "string"
    };

    internal static WireType? Map(string spelling, IReadOnlyCollection<string> forms, bool result,
        IReadOnlyDictionary<string, string>? enabled = null)
    {
        if (spelling == "void")
            return result ? new WireType("void", "object?") : null;

        if (spelling == "const char *")
            return result ? new WireType("const char*", "string?") : null;

        var raw = spelling;
        var constant = raw.StartsWith("const ", StringComparison.Ordinal);
        if (constant) raw = raw.Substring(6);
        var pointer = raw.EndsWith(" *", StringComparison.Ordinal);
        var reference = raw.EndsWith(" &", StringComparison.Ordinal);
        if (pointer || reference) raw = raw.Substring(0, raw.Length - 2);
        var qualified = raw.StartsWith("RE::", StringComparison.Ordinal) ? raw : "RE::" + raw;
        if ((pointer || reference) && forms.Contains(qualified))
        {
            var cpp = (constant ? "const " : "") + qualified + (pointer ? "*" : "&");
            return new WireType(cpp, result ? "FormSnapshot?" : "Form", form: true);
        }

        if (pointer || (reference && !constant) ||
            !Scalars.TryGetValue(raw, out var managed) ||
            (enabled is not null && !enabled.ContainsKey(raw)))
            return null;

        var native = raw switch
        {
            "TESFormID" or "BSFixedString" or "NiPoint3" => "RE::" + raw,
            "int32_t" or "uint32_t" => "std::" + raw,
            _ => raw
        };
        // Top-level const in a value parameter is immaterial but the original
        // signature is retained and checked against the inventory.
        return new WireType((constant ? "const " : "") + native + (reference ? "&" : ""), managed);
    }
}
