using System.Text.Json;
using System.Text.RegularExpressions;
using CppAst;
using F4Forge.Generator.Parser.Model;

namespace F4Forge.Generator.Parser;

public class CommonLibParser
{
    private static readonly Regex PragmaOnce = new(@"^\s*#\s*pragma\s+once\b");

    /// <summary>
    /// Parses C or C++ headers and returns the AST and Clang diagnostics.
    /// </summary>
    /// <remarks>
    /// The calling application selects a runtime identifier to load CppAst's native Clang libraries.
    /// Check <see cref="CppCompilation.HasErrors"/> before using the declarations.
    /// </remarks>
    /// <param name="directory">The library's include directory.</param>
    /// <param name="entryHeaders">
    /// Entry headers in inclusion order, relative to the include directory or absolute.
    /// If omitted, all headers under the directory are included once in path order.
    /// </param>
    /// <param name="options">Clang options supplied by the caller, including dependency paths and defines.</param>
    /// <param name="additionalHeaderDirectories">Other library include roots to scan with the primary directory.</param>
    public CppCompilation Parse(
        DirectoryInfo directory,
        IEnumerable<string>? entryHeaders = null,
        CppParserOptions? options = null,
        IEnumerable<DirectoryInfo>? additionalHeaderDirectories = null)
    {
        return ParseCore(directory, entryHeaders, options, additionalHeaderDirectories, static (compilation, _) => compilation);
    }

    /// <summary>Parses declarations and verifies their external definitions against COFF archives.</summary>
    public NativeLibraryModel ParseModel(
        DirectoryInfo directory,
        CppParserOptions? options = null,
        IEnumerable<string>? archivePaths = null,
        IEnumerable<DirectoryInfo>? additionalHeaderDirectories = null,
        bool verifyTemplateBodies = true,
        IEnumerable<string>? additionalEntryHeaders = null)
    {
        var symbols = CoffArchiveSymbols.Read(archivePaths ?? []);
        return ParseCore(directory, null, options, additionalHeaderDirectories, (compilation, parserOptions) =>
        {
            var model = CommonLibModelBuilder.Build(compilation);
            return ClangArchiveDeclarations.Verify(model, compilation, parserOptions, symbols, verifyTemplateBodies);
        }, additionalEntryHeaders);
    }

    private static TResult ParseCore<TResult>(
        DirectoryInfo directory,
        IEnumerable<string>? entryHeaders,
        CppParserOptions? options,
        IEnumerable<DirectoryInfo>? additionalHeaderDirectories,
        Func<CppCompilation, CppParserOptions, TResult> project,
        IEnumerable<string>? additionalEntryHeaders = null)
    {
        ArgumentNullException.ThrowIfNull(directory);

        var includeDirectory = directory.FullName;
        if (!Directory.Exists(includeDirectory))
        {
            throw new DirectoryNotFoundException($"Include directory not found: {includeDirectory}");
        }

        var includeRoots = new[] { includeDirectory }
            .Concat(additionalHeaderDirectories?.Select(root => root.FullName) ?? [])
            .Distinct()
            .ToArray();
        var headers = new List<string>();
        if (entryHeaders is null)
        {
            headers.AddRange(includeRoots
                .SelectMany(root => Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories))
                .Where(IsHeader)
                .Distinct()
                .Order(StringComparer.Ordinal));
        }
        else
        {
            foreach (var entryHeader in entryHeaders)
            {
                ArgumentException.ThrowIfNullOrWhiteSpace(entryHeader);
                var headerPath = Path.GetFullPath(entryHeader, includeDirectory);
                if (!File.Exists(headerPath))
                {
                    throw new FileNotFoundException("Entry header not found.", headerPath);
                }

                headers.Add(headerPath);
            }
        }

        if (additionalEntryHeaders is not null)
        {
            headers.AddRange(additionalEntryHeaders.Select(header => Path.GetFullPath(header, includeDirectory)));
        }

        if (headers.Count == 0)
        {
            throw new ArgumentException($"No entry headers to parse in {includeDirectory}.", nameof(entryHeaders));
        }

        var parserOptions = options?.Clone() ?? new CppParserOptions();
        parserOptions.IncludeFolders.InsertRange(0, includeRoots);
        if (entryHeaders is null)
        {
            return ParseDiscoveredHeaders(headers, parserOptions, project);
        }

        return project(CppParser.ParseFiles(headers, parserOptions), parserOptions);
    }

    private static TResult ParseDiscoveredHeaders<TResult>(
        List<string> headers,
        CppParserOptions options,
        Func<CppCompilation, CppParserOptions, TResult> project)
    {
        var headersWithoutPragma = headers
            .Where(header => !File.ReadLines(header).Any(line => PragmaOnce.IsMatch(line)))
            .ToArray();
        if (headersWithoutPragma.Length == 0)
        {
            return project(CppParser.ParseFiles(headers, options), options);
        }

        var overlayDirectory = Directory.CreateTempSubdirectory("F4Forge-Headers-");
        try
        {
            var mappings = new List<Dictionary<string, string>>();
            for (var index = 0; index < headersWithoutPragma.Length; index++)
            {
                var header = headersWithoutPragma[index];
                var copy = Path.Combine(overlayDirectory.FullName, $"{index}.h");
                File.Copy(header, copy);
                // A header can be reached through an #include before the scan reaches it.
                // Appending the guard keeps the original declaration and diagnostic positions.
                File.AppendAllText(copy, "\n\n#pragma once\n");
                mappings.Add(new Dictionary<string, string>
                {
                    ["type"] = "file",
                    ["name"] = header.Replace('\\', '/'),
                    ["external-contents"] = copy.Replace('\\', '/'),
                });
            }

            var overlay = new Dictionary<string, object>
            {
                ["version"] = 0,
                ["use-external-names"] = false,
                ["roots"] = mappings,
            };
            var overlayPath = Path.Combine(overlayDirectory.FullName, "headers.json");
            File.WriteAllText(overlayPath, JsonSerializer.Serialize(overlay));
            options.AdditionalArguments.Add("-ivfsoverlay");
            options.AdditionalArguments.Add(overlayPath);
            return project(CppParser.ParseFiles(headers, options), options);
        }
        finally
        {
            overlayDirectory.Delete(recursive: true);
        }
    }

    private static bool IsHeader(string path)
    {
        return Path.GetExtension(path).ToLowerInvariant() is ".h" or ".hh" or ".hpp" or ".hxx";
    }
}
