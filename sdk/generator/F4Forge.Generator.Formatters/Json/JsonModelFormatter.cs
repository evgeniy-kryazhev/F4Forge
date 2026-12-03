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
        var events = BridgeEventCatalog.Build(model, projection.Types);
        var data = BridgeDataCatalog.Build(model, projection.Types);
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
                    ParsedEvents = model.Events.Count,
                    ProjectedEvents = events.Events.Count,
                    EventsWithoutAdapters = model.Events.Count - events.Events.Count,
                    ProjectedDataDeclarations = data.Data.Count,
                    ProjectedEnums = data.Enums.Count,
                    DataGaps = data.CoverageGaps.Count,
                },
                NativeRoutes = projection.Methods.Select(registration => new
                {
                    registration.Route,
                    registration.Method.QualifiedName,
                    registration.NativeQualifiedName,
                    registration.Method.Location,
                    registration.Method.DeclarationId,
                    registration.Method.ArchiveSymbol,
                }),
                MethodGaps = projection.CoverageGaps,
                EventRoutes = events.Events.Select(entry => new
                {
                    entry.Channel,
                    entry.NativeType,
                    ObserveRoute = entry.InputHandler is null ? entry.ObserveSourceRoute : entry.ObserveInputRoute,
                    entry.Sources,
                    entry.Fields,
                }),
                EventGaps = events.CoverageGaps,
                DataRoutes = data.Data.Select(entry => new
                {
                    entry.Variable.QualifiedName,
                    entry.Variable.Location,
                    entry.GetRoute,
                    entry.SetRoute,
                    entry.AddressKey,
                    entry.ManagedType,
                }),
                DataGaps = data.CoverageGaps,
            },
        };
        ModelOutput.WriteFile(outputPath, stream => JsonSerializer.Serialize(stream, export, SerializerOptions));
    }
}
