using F4Forge.Generator.Parser.Model;

namespace F4Forge.Generator.Formatters.CSharp;

/// <summary>Generates managed calls to native methods registered by the C++ formatter.</summary>
public sealed class CSharpModelFormatter : IModelFormatter
{
    /// <inheritdoc />
    public string Format => "cs";

    /// <inheritdoc />
    public bool RequiresFunctionBodies => true;

    /// <inheritdoc />
    public void Write(string outputPath, NativeLibraryModel model)
    {
        ModelOutput.WriteFile(outputPath, stream =>
        {
            using var writer = new StreamWriter(stream, leaveOpen: true);
            CSharpBindingsWriter.Write(writer, model);
        });
    }
}
