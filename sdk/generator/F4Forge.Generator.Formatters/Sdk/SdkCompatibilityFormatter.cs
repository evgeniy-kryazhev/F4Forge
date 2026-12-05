using System.IO.Compression;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using F4Forge.Generator.Formatters.Cpp;
using F4Forge.Generator.Parser.Model;

namespace F4Forge.Generator.Formatters.Sdk;

/// <summary>Emits the published F4Forge SDK contract from verified native declarations.</summary>
public static class SdkCompatibilityFormatter
{
    public const string Format = "sdk";

    /// <summary>Writes the managed SDK, registry source files, and event adapters.</summary>
    public static void Write(DirectoryInfo output, NativeLibraryModel model, Stream contractStream)
    {
        if (model.CompatibilityAbi is null)
        {
            throw new InvalidDataException("The SDK format requires the CommonLibF4 checkout in the F4Forge workspace.");
        }

        using var decoded = new GZipStream(contractStream, CompressionMode.Decompress, leaveOpen: true);
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web)
        {
            Converters = { new JsonStringEnumConverter() },
        };
        var contract = JsonSerializer.Deserialize<Contract>(decoded, options)
            ?? throw new InvalidDataException("The published SDK contract is empty.");
        var methods = new List<BridgeMethodCatalog.MethodRegistration>();
        NativeCompatibilityCatalog.AddMethods(model, methods);
        var registrations = methods.ToDictionary(method => method.Route, StringComparer.Ordinal);
        var exportedMethods = contract.Native.SelectMany(file => file.Parts)
            .Select(part => part.NativeMethod).OfType<string>();
        if (!registrations.Keys.ToHashSet(StringComparer.Ordinal).SetEquals(exportedMethods))
        {
            throw new InvalidDataException("The published SDK contract and the legacy method ABI disagree.");
        }

        ValidateEvents(model, contract.Events);
        ValidateData(model, contract.Native);
        output.Create();
        foreach (var file in contract.Managed.Concat(contract.Native))
        {
            ModelOutput.WriteFile(Path.Combine(output.FullName, file.Name), stream =>
            {
                using var writer = new StreamWriter(stream, new UTF8Encoding(false)) { NewLine = "\n" };
                foreach (var part in file.Parts)
                {
                    if (part.NativeMethod is { } method)
                    {
                        CppRegistryWriter.WriteRegistration(writer, registrations[method]);
                    }
                    else if (part.ManagedRoute is { } route)
                    {
                        writer.Write(registrations[route].Route);
                    }
                    else if (part.NativeData is { } data)
                    {
                        WriteData(writer, data);
                    }
                    else
                    {
                        writer.Write(part.Text);
                    }
                }
            });
        }

        ModelOutput.WriteFile(Path.Combine(output.FullName, "API.md"), stream =>
        {
            using var writer = new StreamWriter(stream, new UTF8Encoding(false));
            writer.WriteLine("# Published F4Forge bridge routes");
            writer.WriteLine();
            foreach (var route in contract.Routes)
            {
                writer.WriteLine($"- `{route}`");
            }
        });
    }

    private static void ValidateEvents(NativeLibraryModel model, IReadOnlyList<string> events)
    {
        var types = model.Types.Select(type => RemoveWhitespace(type.QualifiedName)).ToHashSet(StringComparer.Ordinal);
        var missingEvents = events.Where(name => !types.Contains(RemoveWhitespace(name))).ToArray();
        if (missingEvents.Length != 0)
        {
            throw new InvalidDataException($"CppAst did not find published event declarations: {string.Join(", ", missingEvents)}.");
        }
    }

    private static string RemoveWhitespace(string name) =>
        string.Concat(name.Where(character => !char.IsWhiteSpace(character)));

    private static void ValidateData(NativeLibraryModel model, IReadOnlyList<FileRecipe> files)
    {
        var aliases = model.CompatibilityAbi!.Aliases.ToDictionary(
            alias => $"{alias.Namespace}::{alias.Name}", alias => $"{alias.Namespace}::{alias.Type}", StringComparer.Ordinal);
        string Family(string name) => RemoveWhitespace(NativeCompatibilityCatalog.DeclarationFamily(name, aliases));

        var fields = model.Types.SelectMany(type => type.Fields.Select(field => $"{type.QualifiedName}::{field.Name}"))
            .Concat(model.Variables.Select(variable => variable.QualifiedName))
            .Select(Family)
            .ToHashSet(StringComparer.Ordinal);
        var missing = files.SelectMany(file => file.Parts).Select(part => part.NativeData).OfType<NativeData>()
            .Select(data => data.Declaration)
            .Distinct(StringComparer.Ordinal)
            .Where(name => !fields.Contains(Family(name)))
            .ToArray();
        if (missing.Length != 0)
        {
            throw new InvalidDataException(
                $"CppAst did not find {missing.Length} published data declarations, including {string.Join(", ", missing.Take(8))}.");
        }
    }

    private static void WriteData(TextWriter writer, NativeData data)
    {
        var declaration = data.Declaration;
        var separator = declaration.LastIndexOf("::", StringComparison.Ordinal);
        var owner = declaration[..separator];
        var field = declaration[(separator + 2)..];
        var callback = data.Operation switch
        {
            DataOperation.StaticAddress => $"+[]() {{ return std::addressof(::{declaration}); }}",
            DataOperation.Address => $"+[]({owner}& self) -> const volatile void* {{ return std::addressof(self.{field}); }}, {owner}&",
            DataOperation.Get => $"+[]({owner}& self) {{ return self.{field}; }}, {owner}&",
            DataOperation.Set => $"+[]({owner}& self, {data.ValueType} value) {{ self.{field} = value; }}, {owner}&, {data.ValueType}",
            _ => throw new InvalidDataException($"Unknown published data operation for '{data.Route}'."),
        };
        writer.WriteLine($"    registry.Register(\"{data.Route}\", bindings::Call<{callback}>);");
    }

    private sealed record Contract(
        IReadOnlyList<string> Routes,
        IReadOnlyList<string> Events,
        IReadOnlyList<FileRecipe> Managed,
        IReadOnlyList<FileRecipe> Native);

    private sealed record FileRecipe(string Name, IReadOnlyList<RecipePart> Parts);

    private sealed record RecipePart(string? Text, string? ManagedRoute, string? NativeMethod, NativeData? NativeData);

    private sealed record NativeData(string Route, DataOperation Operation, string? ValueType)
    {
        public string Declaration => Route[..Route.LastIndexOf('.')];
    }

    private enum DataOperation { StaticAddress, Address, Get, Set }
}
