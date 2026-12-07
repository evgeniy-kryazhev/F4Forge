using F4Forge.Generator.Parser.Model;

namespace F4Forge.Generator.Formatters.Cpp;

public sealed class CppModelFormatter : IModelFormatter
{
    public string Format => "cpp";

    /// <inheritdoc />
    public bool RequiresFunctionBodies => true;

    public void Write(string outputPath, NativeLibraryModel model)
    {
        ModelOutput.WriteFile(outputPath, stream =>
        {
            using var writer = new StreamWriter(stream, leaveOpen: true);
            CppRegistryWriter.Write(writer, model);
        });
    }
}
