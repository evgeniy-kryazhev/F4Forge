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

    public void Write(string outputPath, NativeLibraryModel model)
    {
        ModelOutput.WriteFile(outputPath, stream => JsonSerializer.Serialize(stream, model, SerializerOptions));
    }
}
