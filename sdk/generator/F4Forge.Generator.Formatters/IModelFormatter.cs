using F4Forge.Generator.Parser.Model;

namespace F4Forge.Generator.Formatters;

/// <summary>Writes a native library model in a format supported by the generator CLI.</summary>
public interface IModelFormatter
{
    /// <summary>Gets the format name used by the CLI and the output extension.</summary>
    string Format { get; }

    /// <summary>Whether the formatter needs function body locations to select linkable methods.</summary>
    bool RequiresFunctionBodies => false;

    /// <summary>Writes the model to the specified file.</summary>
    /// <param name="outputPath">The output file path.</param>
    /// <param name="model">The declarations and types reported by the native parser.</param>
    void Write(string outputPath, NativeLibraryModel model);
}
