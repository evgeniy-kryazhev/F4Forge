using System.Security.Cryptography;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;

namespace F4Forge.Net.Hosting;

// A deployment contains assemblies, their resolver metadata and symbols. Game
// assets and configuration remain in the original plugin directory.
internal static class PluginFiles
{
    internal static bool IsAssembly(string path) =>
        Path.GetExtension(path).Equals(".dll", StringComparison.OrdinalIgnoreCase);

    internal static bool IsManagedCandidate(string path, string sdkName)
    {
        try
        {
            using var stream = File.Open(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            using var pe = new PEReader(stream);
            if (!pe.HasMetadata)
            {
                return false;
            }
            var metadata = pe.GetMetadataReader();
            return metadata.IsAssembly &&
                !StringComparer.OrdinalIgnoreCase.Equals(metadata.GetString(metadata.GetAssemblyDefinition().Name), sdkName);
        }
        catch (BadImageFormatException)
        {
            return false;
        }
    }

    private static bool IsDeploymentFile(string path) =>
        IsAssembly(path) || Path.GetExtension(path).Equals(".pdb", StringComparison.OrdinalIgnoreCase) ||
        path.EndsWith(".deps.json", StringComparison.OrdinalIgnoreCase) ||
        path.EndsWith(".runtimeconfig.json", StringComparison.OrdinalIgnoreCase) ||
        path.EndsWith(".runtimeconfig.dev.json", StringComparison.OrdinalIgnoreCase);

    internal static string[] Scan(string root)
    {
        if (!Directory.Exists(root))
        {
            return [];
        }
        return Directory.EnumerateFiles(root, "*", new EnumerationOptions
        {
            RecurseSubdirectories = true,
            AttributesToSkip = FileAttributes.ReparsePoint,
            IgnoreInaccessible = false
        }).Where(IsDeploymentFile).Order(StringComparer.OrdinalIgnoreCase).ToArray();
    }

    internal static Dictionary<string, string> Capture(string root)
    {
        var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var path in Scan(root))
        {
            // Allow the compiler to replace or write source files. A stable hash
            // and the independent shadow-copy verification reject mixed snapshots.
            using var stream = File.Open(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            result.Add(path, Convert.ToHexString(SHA256.HashData(stream)));
        }
        return result;
    }

    internal static bool Same(Dictionary<string, string> left, Dictionary<string, string> right) =>
        left.Count == right.Count && left.All(item => right.TryGetValue(item.Key, out var hash) && hash == item.Value);

    internal static bool Contains(string directory, string path) =>
        path.StartsWith(Path.TrimEndingDirectorySeparator(directory) + Path.DirectorySeparatorChar,
            StringComparison.OrdinalIgnoreCase);

    internal static string CreateShadow(string directory)
    {
        var before = Capture(directory);
        var shadow = Path.Combine(Path.GetTempPath(), "F4Forge", "Shadow", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(shadow);
        try
        {
            foreach (var path in before.Keys)
            {
                var destination = Path.Combine(shadow, Path.GetRelativePath(directory, path));
                Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
                using var source = File.Open(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
                using var target = File.Create(destination);
                source.CopyTo(target);
            }
            var after = Capture(directory);
            var copied = Capture(shadow);
            if (!Same(before, after) || copied.Count != before.Count ||
                before.Any(item => !copied.TryGetValue(Path.Combine(shadow, Path.GetRelativePath(directory, item.Key)),
                    out var hash) || hash != item.Value))
            {
                throw new IOException("Plugin deployment changed during shadow copying.");
            }
            return shadow;
        }
        catch
        {
            DeleteShadow(shadow, System.Console.Error.WriteLine);
            throw;
        }
    }

    internal static void DeleteShadow(string? path, Action<string> report)
    {
        if (path is null)
        {
            return;
        }
        try
        {
            Directory.Delete(path, recursive: true);
        }
        catch (DirectoryNotFoundException)
        {
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            report($"Cannot remove shadow directory '{path}': {exception.Message}");
        }
    }
}
