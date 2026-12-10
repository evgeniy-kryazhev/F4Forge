using System.Security.Cryptography;
using System.Text;

namespace F4Forge.Net.Hosting;

internal static class PluginConfigPath
{
    internal static string ForAssembly(string root, string sourceAssembly)
    {
        var relative = Path.GetRelativePath(root, sourceAssembly).Replace('\\', '/');
        if (Path.IsPathRooted(relative) || relative == ".." || relative.StartsWith("../", StringComparison.Ordinal))
        {
            throw new ArgumentException("The plugin assembly must be inside the managed deployment directory.", nameof(sourceAssembly));
        }
        // Match the loader's Windows path identity, and keep only a readable prefix
        // from the deployed filename. The full relative path distinguishes duplicate DLL names.
        var digest = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(relative.ToUpperInvariant())));
        var name = new string(Path.GetFileNameWithoutExtension(relative).Take(48)
            .Select(character => char.IsAsciiLetterOrDigit(character) || character is '-' or '_' ? character : '_').ToArray());
        return Path.Combine(root, "Config", $"{name}-{digest}.cfg");
    }
}
