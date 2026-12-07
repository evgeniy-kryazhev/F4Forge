using System.Text.RegularExpressions;

namespace F4Forge.Generator;

internal static partial class HeaderDiscovery
{
    public static string[] Scan(IEnumerable<string> directories, IReadOnlyList<string> includeDirectories)
    {
        var candidates = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var directory in directories)
        {
            foreach (var file in Directory.EnumerateFiles(directory, "*", SearchOption.AllDirectories))
            {
                if (Path.GetExtension(file).ToLowerInvariant() is ".h" or ".hh" or ".hpp" or ".hxx")
                {
                    candidates.Add(file);
                }
            }
        }

        KeepPublishedPluginHeaders(candidates);

        var includes = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
        var unguarded = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var file in candidates)
        {
            var contents = File.ReadAllText(file);
            if (PragmaOnce().IsMatch(contents))
            {
                includes.Add(file, FindIncludes(file, contents, candidates, includeDirectories));
            }
            else
            {
                unguarded.Add(file);
            }
        }

        // Avoid including a file without #pragma once both directly and through another header.
        unguarded.IntersectWith(includes.Values.SelectMany(dependencies => dependencies));
        candidates.ExceptWith(unguarded);

        // Umbrella headers establish the library's include order before the remaining headers.
        return candidates.OrderByDescending(file => includes.GetValueOrDefault(file)?.Count ?? 0).ToArray();
    }

    private static void KeepPublishedPluginHeaders(SortedSet<string> candidates)
    {
        // DearModdingUI ships client wrappers and ImGui fragments alongside its C ABI.
        var abiSuffix = Path.DirectorySeparatorChar + Path.Combine("DearModdingUI", "CUIAPI.h");
        var abiHeaders = candidates.Where(file =>
            file.EndsWith(abiSuffix, StringComparison.OrdinalIgnoreCase)).ToArray();
        foreach (var abi in abiHeaders)
        {
            var directory = Path.GetDirectoryName(abi) + Path.DirectorySeparatorChar;
            candidates.RemoveWhere(file => file != abi && file.StartsWith(directory, StringComparison.OrdinalIgnoreCase));
        }
    }

    private static HashSet<string> FindIncludes(
        string file,
        string contents,
        SortedSet<string> candidates,
        IReadOnlyList<string> includeDirectories)
    {
        var includes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var depth = 0;
        foreach (Match directive in Directive().Matches(contents))
        {
            var name = directive.Groups["name"].Value;
            if (name == "endif")
            {
                depth--;
            }
            else if (name != "include")
            {
                depth++;
            }
            else if (depth == 0 && directive.Groups["path"] is { Success: true } include)
            {
                var search = includeDirectories.AsEnumerable();
                if (directive.Groups["delimiter"].Value == "\"")
                {
                    search = search.Prepend(Path.GetDirectoryName(file)!);
                }
                var resolved = search.Select(directory => Path.GetFullPath(include.Value, directory))
                    .FirstOrDefault(File.Exists);
                if (resolved is not null && candidates.Contains(resolved))
                {
                    includes.Add(resolved);
                }
            }
        }

        return includes;
    }

    [GeneratedRegex(@"(?m)^[ \t]*#[ \t]*pragma[ \t]+once\b")]
    private static partial Regex PragmaOnce();

    [GeneratedRegex("""(?m)^[ \t]*#[ \t]*(?<name>if|ifdef|ifndef|endif|include)\b(?:[ \t]*(?<delimiter>[<"])(?<path>[^">\r\n]+)[>"])?""")]
    private static partial Regex Directive();
}
