using System.Text.Json;
using System.Text.Json.Serialization;
using F4Forge.Generator.Parser.Model;

namespace F4Forge.Generator.Formatters.Json;

public sealed class JsonModelFormatter : IModelFormatter
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() },
    };

    public string Format => "json";

    /// <inheritdoc />
    public bool RequiresFunctionBodies => true;

    public void Write(string outputPath, NativeLibraryModel model)
    {
        var projection = BridgeMethodCatalog.Build(model);
        var export = new
        {
            model.Types,
            model.Methods,
            model.Variables,
            model.Events,
            model.Diagnostics,
            Coverage = new
            {
                Summary = new
                {
                    ParsedMethods = model.Methods.Count,
                    ProjectedNativeRoutes = projection.Methods.Count,
                    MethodGaps = projection.CoverageGaps.Count,
                    EventsWithoutAdapters = model.Events.Count,
                    VariablesWithoutAdapters = model.Variables.Count,
                    FieldsWithoutAdapters = model.Types.Sum(type => type.Fields.Count),
                },
                NativeRoutes = projection.Methods.Select(registration => new
                {
                    registration.Route,
                    registration.Method.QualifiedName,
                    registration.Method.Location,
                    registration.Method.ArchiveSymbol,
                }),
                MethodGaps = projection.CoverageGaps,
            },
        };
        ModelOutput.WriteFile(outputPath, stream => JsonSerializer.Serialize(stream, export, SerializerOptions));
    }
}
