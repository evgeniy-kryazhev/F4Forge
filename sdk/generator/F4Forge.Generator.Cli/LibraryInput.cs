using CppAst;
using F4Forge.Generator.Parser;

namespace F4Forge.Generator.Cli;

public static class LibraryInput
{
    public static CppCompilation Parse(DirectoryInfo library, bool parseFunctionBodies = false)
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

        // The CommonLibF4 checkout ships its shared headers in a sibling submodule.
        if (includeDirectory.Parent is { } parent)
        {
            var sharedHeaders = Path.Combine(parent.FullName, "lib", "commonlib-shared", "include");
            if (Directory.Exists(sharedHeaders))
            {
                options.SystemIncludeFolders.Insert(0, sharedHeaders);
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

        return new CommonLibParser().Parse(includeDirectory, options: options);
    }
}
