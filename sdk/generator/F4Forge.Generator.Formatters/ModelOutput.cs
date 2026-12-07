namespace F4Forge.Generator.Formatters;

public static class ModelOutput
{
    public static void WriteFile(string outputPath, Action<Stream> write)
    {
        // Keep the previous export intact until the new output has been written completely.
        var temporaryPath = $"{outputPath}.{Guid.NewGuid():N}.tmp";
        try
        {
            using (var stream = new FileStream(temporaryPath, FileMode.CreateNew, FileAccess.Write))
            {
                write(stream);
            }

            File.Move(temporaryPath, outputPath, overwrite: true);
        }
        finally
        {
            File.Delete(temporaryPath);
        }
    }
}
