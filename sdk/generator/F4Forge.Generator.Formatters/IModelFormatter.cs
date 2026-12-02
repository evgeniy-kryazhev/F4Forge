using F4Forge.Generator.Parser.Model;

namespace F4Forge.Generator.Formatters;

public interface IModelFormatter
{
    string Format { get; }

    void Write(string outputPath, NativeLibraryModel model);
}
