using System.Text.Json;
using System.Text.Json.Serialization;
using CppAst;
using F4Forge.Generator.Parser;
using F4Forge.Generator.Parser.Model;

namespace F4Forge.Generator.Cli;

public static class LibraryInput
{
    private static readonly JsonSerializerOptions AbiOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
    };

    public static CppCompilation Parse(DirectoryInfo library, bool parseFunctionBodies = false)
    {
        var (directory, options, additionalHeaders) = GetInputs(library, parseFunctionBodies);
        return new CommonLibParser().Parse(directory, options: options, additionalHeaderDirectories: additionalHeaders);
    }

    public static NativeLibraryModel ParseModel(
        DirectoryInfo library,
        bool parseFunctionBodies,
        IReadOnlyList<FileInfo> archives) =>
        ParseModel(library, parseFunctionBodies, archives, sdkContract: false);

    /// <summary>Reads the declarations needed by the published SDK contract.</summary>
    public static NativeLibraryModel ParseSdkModel(DirectoryInfo library, IReadOnlyList<FileInfo> archives) =>
        ParseModel(library, parseFunctionBodies: true, archives, sdkContract: true);

    private static NativeLibraryModel ParseModel(
        DirectoryInfo library,
        bool parseFunctionBodies,
        IReadOnlyList<FileInfo> archives,
        bool sdkContract)
    {
        var (directory, options, additionalHeaders) = GetInputs(library, parseFunctionBodies);
        var workspace = FindWorkspace(directory);
        string[]? extraEntries = null;
        if (sdkContract)
        {
            if (workspace is null)
            {
                throw new InvalidDataException("The SDK format requires the CommonLibF4 checkout in the F4Forge workspace.");
            }

            var pluginInclude = Path.Combine(workspace.FullName, "native", "lib", "dearmoddingui-api", "include");
            options.IncludeFolders.Add(pluginInclude);
            extraEntries = [Path.Combine(pluginInclude, "DearModdingUI", "CUIAPI.h")];
        }

        var archivePaths = !sdkContract && archives.Count == 0 && parseFunctionBodies
            ? FindWorkspaceArchives(directory)
            : archives.Select(archive => archive.FullName);
        var model = new CommonLibParser().ParseModel(directory, options, archivePaths, additionalHeaders,
            verifyTemplateBodies: !sdkContract, additionalEntryHeaders: extraEntries);
        if (workspace is null)
        {
            return model;
        }

        using var abi = typeof(LibraryInput).Assembly.GetManifestResourceStream("CommonLibF4.LegacyAbi.json")
            ?? throw new InvalidDataException("The CommonLibF4 compatibility ABI is missing.");
        var compatibility = JsonSerializer.Deserialize<NativeCompatibilityAbi>(abi, AbiOptions)
            ?? throw new InvalidDataException("The CommonLibF4 compatibility ABI is empty.");
        return model with { CompatibilityAbi = compatibility };
    }

    private static (DirectoryInfo Directory, CppParserOptions Options, IReadOnlyList<DirectoryInfo> AdditionalHeaders)
        GetInputs(DirectoryInfo library, bool parseFunctionBodies)
    {
        var includeDirectory = new DirectoryInfo(Path.Combine(library.FullName, "include"));
        if (!includeDirectory.Exists)
        {
            includeDirectory = library;
        }

        var options = new CppParserOptions
        {
            ParseSystemIncludes = false,
            ParseFunctionBodies = parseFunctionBodies,
            AdditionalArguments = { "-std=c++23" },
        };
        var includePaths = Environment.GetEnvironmentVariable("INCLUDE");
        if (!string.IsNullOrWhiteSpace(includePaths))
        {
            options.SystemIncludeFolders.AddRange(
                includePaths.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
        }

        var additionalHeaders = new List<DirectoryInfo>();
        // The shared submodule declares part of the CommonLibF4 API in its own include tree.
        if (includeDirectory.Parent is { } parent)
        {
            var sharedHeaders = Path.Combine(parent.FullName, "lib", "commonlib-shared", "include");
            if (Directory.Exists(sharedHeaders))
            {
                additionalHeaders.Add(new DirectoryInfo(sharedHeaders));
                CommonLibHeaders.AddDependencies(options.SystemIncludeFolders);
                options.TargetCpu = CppTargetCpu.X86_64;
                options.TargetAbi = "msvc";
                options.Defines.AddRange(["NOMINMAX", "_MT", "NDEBUG",
                    "SPDLOG_COMPILED_LIB", "SPDLOG_WCHAR_TO_UTF8_SUPPORT", "SPDLOG_USE_STD_FORMAT"]);
                var precompiledHeader = Path.Combine(includeDirectory.FullName, "F4SE", "Impl", "PCH.h");
                if (File.Exists(precompiledHeader))
                {
                    // CommonLibF4 compiles headers with this preamble already in scope.
                    options.AdditionalArguments.Add("-include");
                    options.AdditionalArguments.Add(precompiledHeader);
                }
            }
        }

        return (includeDirectory, options, additionalHeaders);
    }

    private static IEnumerable<string> FindWorkspaceArchives(DirectoryInfo includeDirectory)
    {
        if (FindWorkspace(includeDirectory) is not { } workspace)
        {
            yield break;
        }

        var release = Path.Combine(workspace.FullName, "build", "windows", "x64", "release");
        foreach (var name in new[] { "commonlibf4.lib", "commonlib-shared.lib" })
        {
            var path = Path.Combine(release, name);
            if (File.Exists(path))
            {
                yield return path;
            }
        }
    }

    private static DirectoryInfo? FindWorkspace(DirectoryInfo includeDirectory)
    {
        var commonLib = includeDirectory.Parent;
        var libraries = commonLib?.Parent;
        var native = libraries?.Parent;
        var workspace = native?.Parent;
        if (workspace is null || commonLib?.Name != "commonlibf4" || libraries?.Name != "lib" || native?.Name != "native" ||
            !File.Exists(Path.Combine(workspace.FullName, "sdk", "F4Forge.slnx")))
        {
            return null;
        }

        return workspace;
    }
}
