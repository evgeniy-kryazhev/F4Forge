using System.CodeDom.Compiler;
using F4Forge.Generator.Parser.Model;

namespace F4Forge.Generator.Formatters.CSharp;

public static class CSharpEventWriter
{
    private const string Bridge = "global::F4Forge.Bridge.Bridge";
    private const string BridgeArgument = "global::F4Forge.Bridge.BridgeArgument";

    public static void Write(IndentedTextWriter writer, IReadOnlyList<BridgeEventCatalog.EventRegistration> events)
    {
        if (events.Count == 0)
        {
            return;
        }

        writer.WriteLineNoTabs(string.Empty);
        writer.WriteLine("public static class Events");
        writer.WriteLine("{");
        writer.Indent++;
        var names = new HashSet<string>(StringComparer.Ordinal);
        foreach (var entry in events)
        {
            var name = UniqueName(names, entry.NativeType.Replace("::", "__"));
            var fields = new List<string> { "nint Address" };
            var fieldNames = new HashSet<string>(StringComparer.Ordinal)
            {
                name, "Address", "Name", "Subscribe", "Decode", "Deconstruct", "Equals", "GetHashCode", "ToString",
                "ObserveSource", "ObserveInput",
            };
            var arguments = new List<string> { "unchecked((nint)values[0])" };
            foreach (var field in entry.Fields)
            {
                fields.Add($"{field.ManagedType} @{UniqueName(fieldNames, field.Name)}");
                arguments.Add(Decode(field.ManagedType, $"values[{arguments.Count}]"));
            }

            writer.WriteLine($"public readonly record struct @{name}({string.Join(", ", fields)})");
            writer.WriteLine("{");
            writer.Indent++;
            writer.WriteLine($"public const string Name = \"{entry.Channel}\";");
            writer.WriteLine($"public static global::System.IDisposable Subscribe(global::System.EventHandler<@{name}> handler)");
            writer.WriteLine($"    => {Bridge}.On(Name, Decode, handler);");
            writer.WriteLineNoTabs(string.Empty);
            writer.WriteLine($"public static @{name} Decode({Bridge}.NativeCallback callback)");
            writer.WriteLine("{");
            writer.Indent++;
            writer.WriteLine("var values = callback.Arguments.Span;");
            writer.WriteLine($"if (values.Length != {arguments.Count})");
            writer.WriteLine("{");
            writer.Indent++;
            writer.WriteLine("throw new global::System.ArgumentException(\"Unexpected native event payload length.\", nameof(callback));");
            writer.Indent--;
            writer.WriteLine("}");
            writer.WriteLine($"return new @{name}({string.Join(", ", arguments)});");
            writer.Indent--;
            writer.WriteLine("}");

            if (entry.InputHandler is null)
            {
                writer.WriteLine($"public static void ObserveSource(nint source) => {Bridge}.InvokeVoid(\"{entry.ObserveSourceRoute}\", ({BridgeArgument})source);");
            }
            else
            {
                writer.WriteLine($"public static void ObserveInput() => {Bridge}.InvokeVoid(\"{entry.ObserveInputRoute}\");");
            }

            foreach (var source in entry.Sources)
            {
                var nameForSource = UniqueName(fieldNames, $"Observe_{source.Endpoint.DeclarationName.Replace("::", "__")}");
                var fromGetter = source.Endpoint.Kind == NativeEventEndpointKind.SourceGetter;
                var parameters = fromGetter ? "" : "nint owner";
                var values = fromGetter ? "" : $", ({BridgeArgument})owner";
                writer.WriteLine($"public static void @{nameForSource}({parameters}) => {Bridge}.InvokeVoid(\"{source.Route}\"{values});");
            }
            writer.Indent--;
            writer.WriteLine("}");
            writer.WriteLineNoTabs(string.Empty);
        }
        writer.Indent--;
        writer.WriteLine("}");
    }

    private static string Decode(string type, string bits) => type switch
    {
        "bool" => $"{bits} != 0",
        "float" => $"global::System.BitConverter.UInt32BitsToSingle((uint){bits})",
        "double" => $"global::System.BitConverter.UInt64BitsToDouble({bits})",
        _ => $"unchecked(({type}){bits})",
    };

    private static string UniqueName(HashSet<string> names, string name)
    {
        var candidate = name;
        for (var suffix = 2; !names.Add(candidate); suffix++)
        {
            candidate = $"{name}_{suffix}";
        }
        return candidate;
    }
}
