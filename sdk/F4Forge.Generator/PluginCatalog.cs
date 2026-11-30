using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using CppSharp.Parser.AST;
using static F4Forge.Generator.CppSharpDeclarations;

namespace F4Forge.Generator;

// Versioned C plugin APIs expose an entry point returning a table of native functions.
internal sealed class PluginCatalog
{
    private readonly SortedDictionary<string, Class> records = new(StringComparer.Ordinal);
    private readonly List<Function> getters = [];
    private readonly SortedDictionary<string, string> macros = new(StringComparer.Ordinal);

    // GetPreprocessedEntities returns a base view. Use CppSharp's own borrowed
    // wrapper to access the expression attached to the macro by its preprocessor.
    [UnsafeAccessor(UnsafeAccessorKind.StaticMethod, Name = "__CreateInstance")]
    private static extern MacroDefinition MacroView(MacroDefinition? type, nint instance, bool skipVTables);

    public void Read(TranslationUnit unit)
    {
        foreach (var definition in Elements(unit.PreprocessedEntitiesCount, unit.GetPreprocessedEntities))
        {
            if (definition.Kind == DeclarationKind.MacroDefinition)
            {
                var macro = MacroView(null, definition.__Instance, false);
                macros[macro.Name] = macro.Expression;
            }
        }
        foreach (var record in Elements(unit.ClassesCount, unit.GetClasses))
        {
            if (!record.IsIncomplete && BridgeType.IsIdentifier(record.Name))
            {
                records.TryAdd(record.Name, record);
            }
        }
        foreach (var getter in Elements(unit.FunctionsCount, unit.GetFunctions))
        {
            if (getter.Name.EndsWith("_GetAPI", StringComparison.Ordinal) && getter.ParametersCount == 1 &&
                BridgeType.From(getter.GetParameters(0).QualifiedType)?.Managed == "uint")
            {
                getters.Add(getter);
            }
        }
    }

    public void Write(StringBuilder native, StringBuilder managed, StringBuilder catalog, Action<Declaration, string> gap)
    {
        foreach (var getter in getters.DistinctBy(function => function.Name))
        {
            var prefix = getter.Name[..^"_GetAPI".Length];
            if (BridgeType.Desugar(getter.ReturnType.Type) is not PointerType pointer ||
                BridgeType.Desugar(pointer.QualifiedPointee.Type) is not TagType tag ||
                !records.TryGetValue(tag.Declaration.Name, out var table) ||
                !macros.ContainsKey(prefix + "_ABI_VERSION"))
            {
                gap(getter, "plugin entry point lacks a complete function table or ABI version macro");
                continue;
            }
            var version = prefix + "_ABI_VERSION";
            var resolve = $"plugins::Resolve<decltype(&::{getter.Name})>(\"{getter.Name}\", [](auto get) {{ return get({version}); }})";
            var available = prefix + ".Host.IsAvailable";
            native.AppendLine($"    registry.Register(\"{available}\", bindings::Call<+[]() {{ return {resolve} != nullptr; }}>);");
            managed.AppendLine($"\npublic static partial class Bindings\n{{\n    public static class {prefix}\n    {{");
            managed.AppendLine($"        public static class Host\n        {{\n            public static bool IsAvailable() => Bridge.Invoke<bool>(\"{available}\");\n        }}");
            var tables = new Dictionary<string, string> { [table.Name] = resolve };
            foreach (var field in Elements(table.FieldsCount, table.GetFields))
            {
                if (BridgeType.Desugar(field.QualifiedType.Type) is PointerType fieldPointer &&
                    BridgeType.Desugar(fieldPointer.QualifiedPointee.Type) is TagType child &&
                    records.ContainsKey(child.Declaration.Name))
                {
                    tables[child.Declaration.Name] = $"([]() {{ auto root = {resolve}; return root ? root->{field.Name} : nullptr; }})()";
                }
            }
            var callbacks = new SortedSet<string>(StringComparer.Ordinal);
            foreach (var (name, record) in records.Where(pair => pair.Key.StartsWith(prefix + "_", StringComparison.Ordinal)))
            {
                var shortName = name[(prefix.Length + 1)..];
                if (!BridgeType.IsIdentifier(shortName))
                {
                    continue;
                }
                var tableResolver = tables.GetValueOrDefault(name);
                var route = prefix + "." + shortName;
                managed.AppendLine($"        public static class @{shortName}\n        {{");
                if (tableResolver is null)
                {
                    WriteMethod(native, managed, route + ".Create", "Create", "NativeValue", [], $"{name}{{}}");
                }
                foreach (var field in Elements(record.FieldsCount, record.GetFields).DistinctBy(field => field.Name))
                {
                    var member = char.ToUpperInvariant(field.Name[0]) + field.Name[1..];
                    var slot = BridgeType.Desugar(field.QualifiedType.Type) as PointerType;
                    var function = slot is null ? null : BridgeType.Desugar(slot.QualifiedPointee.Type) as FunctionType;
                    var owner = new BridgeType(name + "&", "nint");
                    if (function is null)
                    {
                        if (tableResolver is null && BridgeType.From(field.QualifiedType) is { } mapped &&
                            !field.QualifiedType.Qualifiers.IsConst)
                        {
                            WriteMethod(native, managed, route + ".Set" + member, "Set" + member, "void",
                                [owner, mapped], $"a0.{field.Name} = a1");
                        }
                        continue;
                    }
                    var result = BridgeType.From(function.ReturnType, result: true);
                    var parameters = Elements(function.ParametersCount, function.GetParameters)
                        .Select(parameter => BridgeType.From(parameter.QualifiedType)).ToArray();
                    if (result is null || parameters.Any(parameter => parameter is null))
                    {
                        gap(field, "callback or function-table slot has an unsupported wire type");
                        continue;
                    }
                    var arguments = parameters.OfType<BridgeType>().ToArray();
                    var args = string.Join(", ", Enumerable.Range(0, arguments.Length).Select(index => $"a{index}"));
                    if (tableResolver is not null)
                    {
                        var expression = $"({tableResolver})->{field.Name}({args})";
                        WriteMethod(native, managed, route + "." + member, member, result.Managed,
                            arguments, expression, $"auto table = {tableResolver}; if (!table || !table->{field.Name})");
                    }
                    else
                    {
                        var eventName = name + "_" + member;
                        callbacks.Add(eventName);
                        var signature = string.Join(", ", arguments.Select((type, index) => $"{type.Native} a{index}"));
                        var values = arguments.Length == 0 ? "" : ", " + args;
                        var callbackFailure = prefix + "_RESULT_CALLBACK_FAILED";
                        var failure = macros.ContainsKey(callbackFailure) ? callbackFailure : "0";
                        var callback = $"+[]({signature}) noexcept -> {result.Native} {{ return plugins::Notify<{result.Native}>(\"{eventName}\", {failure}{values}); }}";
                        WriteMethod(native, managed, route + ".Enable" + member, "Enable" + member, "void",
                            [owner, new BridgeType("bool", "bool")], $"a0.{field.Name} = a1 ? {callback} : nullptr");
                    }
                }
                managed.AppendLine("        }");
            }
            managed.AppendLine("    }\n}");
            managed.AppendLine("\npublic static partial class Events\n{");
            foreach (var callback in callbacks)
            {
                managed.AppendLine($"    public const string {callback} = \"{callback}\";");
            }
            managed.AppendLine("}");
            managed.AppendLine($"\npublic static partial class NativeEnums\n{{\n    public enum {prefix}__Constants : uint\n    {{");
            foreach (var (name, expression) in macros.Where(pair => pair.Key.StartsWith(prefix + "_", StringComparison.Ordinal)))
            {
                var literal = expression.Trim().TrimEnd('u', 'U', 'l', 'L');
                var style = NumberStyles.None;
                if (literal.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
                {
                    literal = literal[2..];
                    style = NumberStyles.AllowHexSpecifier;
                }
                if (uint.TryParse(literal, style, CultureInfo.InvariantCulture, out var number))
                {
                    managed.AppendLine($"        @{name[(prefix.Length + 1)..]} = {number}u,");
                }
            }
            managed.AppendLine("    }\n}");
            catalog.AppendLine($"- `{getter.Name}` → `Bindings.{prefix}` ({tables.Count} native function tables, {callbacks.Count} callback channels)");
        }
    }

    private static void WriteMethod(StringBuilder native, StringBuilder managed, string route, string method,
        string result, IReadOnlyList<BridgeType> parameters, string expression, string? availability = null)
    {
        var declaration = string.Join(", ", parameters.Select((type, i) => $"{type.Managed} a{i}"));
        var signature = string.Join(", ", parameters.Select((type, i) => $"{type.Native} a{i}"));
        var nativeTypes = string.Concat(parameters.Select(type => ", " + type.Native));
        var arguments = string.Concat(parameters.Select((_, i) => $", (BridgeArgument)a{i}"));
        var body = result == "void" ? expression + ";" : "return " + expression + ";";
        var handler = $"bindings::Call<+[]({signature}) {{ {body} }}{nativeTypes}>";
        if (availability is not null)
        {
            handler = $"+[](std::span<const F4SEValue> arguments) noexcept -> F4SEValue {{ {availability} {{ return {{ValueType::Error, {{.error = InvokeError::RegistryUnavailable}}}}; }} return {handler}(arguments); }}";
        }
        native.AppendLine($"    registry.Register(\"{route}\", {handler});");
        var invoke = result switch { "void" => "InvokeVoid", "NativeValue" => "InvokeValue", _ => $"Invoke<{result}>" };
        managed.AppendLine($"            public static {result} @{method}({declaration}) => Bridge.{invoke}(\"{route}\"{arguments});");
    }
}
