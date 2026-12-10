namespace F4Forge.Configuration;

internal static class ConfigStorage
{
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

    internal static void Publish(string staged, string path, bool replace)
    {
        CheckLinks(path);
        if (replace)
        {
            try
            {
                File.Replace(staged, path, destinationBackupFileName: null);
            }
            catch (PlatformNotSupportedException)
            {
                File.Move(staged, path, overwrite: true);
            }
        }
        else
        {
            File.Move(staged, path);
        }
    }

    internal static bool Same(byte[]? first, byte[]? second) =>
        first is null ? second is null : second is not null && first.AsSpan().SequenceEqual(second);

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
