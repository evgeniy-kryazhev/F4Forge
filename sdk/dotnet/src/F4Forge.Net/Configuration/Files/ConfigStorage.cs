namespace F4Forge.Configuration;

internal static class ConfigStorage
{
    private const int UnableToRemoveReplaced = unchecked((int)0x80070497);

    internal static byte[]? Read(string path)
    {
        CheckLinks(path);
        FileStream stream;
        try
        {
            // Exclude in-place writers while permitting editors to publish by rename.
            stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete);
        }
        catch (Exception exception) when (exception is FileNotFoundException or DirectoryNotFoundException)
        {
            return null;
        }
        using (stream)
        using (var buffer = new MemoryStream())
        {
            stream.CopyTo(buffer);
            return buffer.ToArray();
        }
    }

    internal static string EnsureDirectory(string path)
    {
        CheckLinks(path);
        var directory = Path.GetDirectoryName(path)!;
        Directory.CreateDirectory(directory);
        RejectLink(directory);
        return directory;
    }

    internal static string Stage(string directory, byte[] bytes)
    {
        var path = Path.Combine(directory, $".{Guid.NewGuid():N}.tmp");
        var stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        try
        {
            using (stream)
            {
                stream.Write(bytes);
                stream.Flush(flushToDisk: true);
            }
            return path;
        }
        catch
        {
            File.Delete(path);
            throw;
        }
    }

    internal static void Publish(string staged, string path, byte[]? expected)
    {
        CheckLinks(path);
        if (expected is not null)
        {
            try
            {
                File.Replace(staged, path, destinationBackupFileName: null);
                return;
            }
            catch (Exception exception) when (exception is PlatformNotSupportedException or
                IOException { HResult: UnableToRemoveReplaced })
            {
                // MO2 redirects same-directory renames, but ReplaceFile can fail
                // inside its virtual filesystem. This error leaves both names intact.
                if (Read(path) is not { } current || !current.AsSpan().SequenceEqual(expected))
                {
                    throw new IOException("The configuration source changed; reload it before saving.", exception);
                }
            }
        }
        File.Move(staged, path, overwrite: expected is not null);
    }

    private static void CheckLinks(string path)
    {
        RejectLink(Path.GetDirectoryName(path)!);
        RejectLink(path);
    }

    private static void RejectLink(string path)
    {
        FileAttributes attributes;
        try
        {
            attributes = File.GetAttributes(path);
        }
        catch (Exception exception) when (exception is FileNotFoundException or DirectoryNotFoundException)
        {
            return;
        }
        if ((attributes & FileAttributes.ReparsePoint) != 0)
        {
            throw new IOException($"Configuration paths cannot use links or reparse points: '{path}'.");
        }
    }
}
