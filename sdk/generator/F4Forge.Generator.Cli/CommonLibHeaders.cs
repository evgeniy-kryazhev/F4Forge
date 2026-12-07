namespace F4Forge.Generator.Cli;

public static class CommonLibHeaders
{
    public static void AddDependencies(List<string> includeFolders)
    {
        if (OperatingSystem.IsWindows() &&
            (!ContainsHeader(includeFolders, "algorithm") || !ContainsHeader(includeFolders, "Windows.h") ||
                !ContainsHeader(includeFolders, "corecrt.h")))
        {
            includeFolders.AddRange(WindowsHeaders.FindInstalled().Except(includeFolders, StringComparer.OrdinalIgnoreCase));
        }

        var spdlogHeader = Path.Combine("spdlog", "spdlog.h");
        if (ContainsHeader(includeFolders, spdlogHeader))
        {
            return;
        }

        var spdlogInclude = FindCachedSpdlog(spdlogHeader);
        if (spdlogInclude is null)
        {
            throw new DirectoryNotFoundException(
                "CommonLibF4 requires spdlog headers. Add the directory containing spdlog/spdlog.h to INCLUDE.");
        }

        includeFolders.Add(spdlogInclude);
    }

    private static bool ContainsHeader(IEnumerable<string> includeFolders, string header)
    {
        return includeFolders.Any(directory => File.Exists(Path.Combine(directory, header)));
    }

    private static string? FindCachedSpdlog(string header)
    {
        foreach (var packages in GetPackageDirectories())
        {
            // Match the dependency version pinned by commonlib-shared.
            var versionDirectory = Path.Combine(packages, "s", "spdlog", "v1.16.0");
            if (!Directory.Exists(versionDirectory))
            {
                continue;
            }

            var include = Directory.EnumerateDirectories(versionDirectory)
                .Order(StringComparer.Ordinal)
                .Select(installation => Path.Combine(installation, "include"))
                .FirstOrDefault(candidate => File.Exists(Path.Combine(candidate, header)));
            if (include is not null)
            {
                return include;
            }
        }

        return null;
    }

    private static IEnumerable<string> GetPackageDirectories()
    {
        var installDirectory = Environment.GetEnvironmentVariable("XMAKE_PKG_INSTALLDIR");
        if (!string.IsNullOrWhiteSpace(installDirectory))
        {
            yield return installDirectory;
        }

        var globalDirectory = Environment.GetEnvironmentVariable("XMAKE_GLOBALDIR");
        if (!string.IsNullOrWhiteSpace(globalDirectory))
        {
            yield return Path.Combine(globalDirectory, ".xmake", "packages");
        }

        yield return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), ".xmake", "packages");
        yield return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".xmake", "packages");
    }
}
