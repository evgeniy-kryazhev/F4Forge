using System.Diagnostics;
using System.Text.Json;

namespace F4Forge.Generator.Cli.Tests;

public sealed class CliLaunchTests : IDisposable
{
    private readonly DirectoryInfo testDirectory = Directory.CreateTempSubdirectory("F4Forge CLI ");

    [Fact]
    public async Task HelpListsSupportedOptions()
    {
        var result = await RunCli("--help");

        Assert.True(result.ExitCode == 0, result.StandardError);
        Assert.Contains("<library>", result.StandardOutput);
        Assert.Contains("--output", result.StandardOutput);
        Assert.Contains("--format", result.StandardOutput);
        Assert.Contains("--archive", result.StandardOutput);
        Assert.Contains("json", result.StandardOutput);
        Assert.Contains("cpp", result.StandardOutput);
        Assert.Contains("cs", result.StandardOutput);
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task ExportsCommonLibCppRegistry()
    {
        var library = FindCommonLibDirectory();
        var outputDirectory = Path.Combine(testDirectory.FullName, "cpp output");

        var result = await RunCli(library, "-o", outputDirectory, "-f", "cpp");

        Assert.True(result.ExitCode == 0, result.StandardError);
        var sourcePath = Path.Combine(outputDirectory, "model.cpp");
        Assert.Equal(sourcePath, result.StandardOutput.Trim());
        var source = File.ReadAllText(sourcePath);
        Assert.Contains("void RegisterCommonLibMethods", source);
        Assert.Contains("bindings::Call<", source);
        Assert.Contains("registry, \"RE::TESForm::GetFormID() const\");", source);
        Assert.Contains("Register_GetDensity<::RE::TESGrass, std::type_identity_t<signed char>", source);
        Assert.Contains("// Coverage gaps", source);
        Assert.Contains("// RE::BSScript::ObjectTypeInfo::HasPropertyGroups", source);
        Assert.DoesNotContain("\"RE::BSScript::ObjectTypeInfo::HasPropertyGroups() const\"", source);
        Assert.False(File.Exists(Path.Combine(outputDirectory, "model.json")));
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task ExportsCommonLibCSharpBindings()
    {
        var library = FindCommonLibDirectory();
        var outputDirectory = Path.Combine(testDirectory.FullName, "csharp output");

        var result = await RunCli(library, "-o", outputDirectory, "-f", "cs");

        Assert.True(result.ExitCode == 0, result.StandardError);
        var sourcePath = Path.Combine(outputDirectory, "model.cs");
        Assert.Equal(sourcePath, result.StandardOutput.Trim());
        var source = File.ReadAllText(sourcePath);
        Assert.Contains("public static uint @GetFormID(nint @instance)", source);
        Assert.Contains("Bridge.Invoke<uint>(\"RE::TESForm::GetFormID() const\"", source);
        Assert.Contains("Bridge.Invoke<sbyte>(\"RE::TESGrass::GetDensity() const\"", source);
        Assert.Contains("Bridge.InvokeVoid(", source);
        Assert.Contains("// Coverage gaps", source);
        Assert.DoesNotContain("\"RE::BSScript::ObjectTypeInfo::HasPropertyGroups() const\"", source);
    }

    [Fact]
    public async Task LibraryArgumentIsRequired()
    {
        var result = await RunCli();

        Assert.NotEqual(0, result.ExitCode);
        Assert.Contains("library", result.StandardError);
    }

    [Theory]
    [Trait("Category", "Integration")]
    [InlineData("--output", "--format")]
    [InlineData("-o", "-f")]
    public async Task ExportsCommonLibModelUsingExplicitOptions(string outputOption, string formatOption)
    {
        var library = FindCommonLibDirectory();
        var outputDirectory = Path.Combine(testDirectory.FullName, "custom output");

        var result = await RunCli(library, outputOption, "custom output", formatOption, "json");

        var modelPath = Path.Combine(outputDirectory, "model.json");
        AssertCommonLibExport(result, modelPath);
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task DefaultsToJsonInOutputNextToExecutableWithoutMsvcIncludePaths()
    {
        var library = FindCommonLibDirectory();
        var modelPath = Path.Combine(AppContext.BaseDirectory, "output", "model.json");
        try
        {
            var result = await RunCli([Path.Combine(library, "include")], discoverToolchain: true);

            AssertCommonLibExport(result, modelPath);
        }
        finally
        {
            File.Delete(modelPath);
        }
    }

    [Fact]
    public async Task DiscoversNestedHeadersAndImportsUnguardedHeadersOnce()
    {
        var library = CreateLibrary("""
            #include "nested/dependency.h"
            Dependency Create();
            """);
        var nested = Directory.CreateDirectory(Path.Combine(library, "include", "nested"));
        var dependencyPath = Path.Combine(nested.FullName, "dependency.h");
        File.WriteAllText(dependencyPath, "struct Dependency {};");
        File.WriteAllText(Path.Combine(nested.FullName, "standalone.hpp"), "struct Standalone {};");
        var outputDirectory = Path.Combine(testDirectory.FullName, "result");

        var result = await RunCli(library, "-o", outputDirectory);

        Assert.True(result.ExitCode == 0, result.StandardError);
        using var stream = File.OpenRead(Path.Combine(outputDirectory, "model.json"));
        using var document = JsonDocument.Parse(stream);
        var types = document.RootElement.GetProperty("types").EnumerateArray().ToArray();
        var dependency = Assert.Single(types, type => type.GetProperty("qualifiedName").GetString() == "Dependency");
        var location = dependency.GetProperty("location");
        Assert.Equal(dependencyPath, Path.GetFullPath(location.GetProperty("file").GetString()!));
        Assert.Equal(1, location.GetProperty("line").GetInt32());
        Assert.Contains(types, type => type.GetProperty("qualifiedName").GetString() == "Standalone");
    }

    [Fact]
    public async Task RejectsUnsupportedFormat()
    {
        var outputDirectory = Path.Combine(testDirectory.FullName, "result");

        var result = await RunCli(testDirectory.FullName, "--output", outputDirectory, "--format", "yaml");

        Assert.NotEqual(0, result.ExitCode);
        Assert.Contains("yaml", result.StandardError);
        Assert.Contains("json", result.StandardError);
        Assert.False(Directory.Exists(outputDirectory));
    }

    [Fact]
    public async Task RejectsMalformedArchive()
    {
        var archivePath = Path.Combine(testDirectory.FullName, "invalid.lib");
        var outputDirectory = Path.Combine(testDirectory.FullName, "result");
        File.WriteAllBytes(archivePath, new byte[68]);

        var result = await RunCli(testDirectory.FullName, "--archive", archivePath, "-o", outputDirectory, "-f", "cpp");

        Assert.NotEqual(0, result.ExitCode);
        Assert.Contains("Invalid COFF archive symbol index", result.StandardError);
        Assert.False(Directory.Exists(outputDirectory));
    }

    [Fact]
    public async Task ReportsParseErrorAndPreservesPreviousModel()
    {
        var library = CreateLibrary("#error CLI test header is invalid");
        var outputDirectory = testDirectory.CreateSubdirectory("result");
        var modelPath = Path.Combine(outputDirectory.FullName, "model.json");
        const string previousModel = "{}";
        File.WriteAllText(modelPath, previousModel);

        var result = await RunCli(library, "--output", outputDirectory.FullName);

        Assert.NotEqual(0, result.ExitCode);
        Assert.Contains("CLI test header is invalid", result.StandardError);
        Assert.Equal(previousModel, File.ReadAllText(modelPath));
    }

    private string CreateLibrary(string header)
    {
        var library = testDirectory.CreateSubdirectory("test library");
        var includeDirectory = library.CreateSubdirectory("include");
        File.WriteAllText(Path.Combine(includeDirectory.FullName, "example.h"), header);
        return library.FullName;
    }

    private static string FindCommonLibDirectory()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            var library = Path.Combine(directory.FullName, "native", "lib", "commonlibf4");
            if (File.Exists(Path.Combine(library, "include", "RE", "Fallout.h")))
            {
                return library;
            }
        }

        throw new DirectoryNotFoundException(
            "The CommonLibF4 checkout is missing. Initialize the repository submodules recursively before running the CLI integration tests.");
    }

    private static void AssertCommonLibExport(CliResult result, string modelPath)
    {
        Assert.True(result.ExitCode == 0,
            $"CommonLibF4 export failed.{Environment.NewLine}{result.StandardError}");
        Assert.Equal(modelPath, result.StandardOutput.Trim());

        using var stream = File.OpenRead(modelPath);
        using var document = JsonDocument.Parse(stream);
        var model = document.RootElement;
        var types = model.GetProperty("types");
        Assert.Contains(types.EnumerateArray(), type => type.GetProperty("qualifiedName").GetString() == "RE::TESForm");
        Assert.Contains(types.EnumerateArray(), type => type.GetProperty("qualifiedName").GetString() == "Scaleform::GFx::Movie");
        Assert.Contains(types.EnumerateArray(), type =>
            type.GetProperty("qualifiedName").GetString() == "REX::W32::D3D12_COMMAND_LIST_TYPE");
        var relocationId = Assert.Single(types.EnumerateArray(),
            type => type.GetProperty("qualifiedName").GetString() == "REL::ID");
        Assert.Contains(relocationId.GetProperty("fields").EnumerateArray(), field =>
            field.GetProperty("name").GetString() == "m_id" && field.GetProperty("access").GetString() == "Private");

        var methods = model.GetProperty("methods");
        Assert.Contains(methods.EnumerateArray(), method => method.GetProperty("qualifiedName").GetString() == "RE::TESForm::GetFormID");
        Assert.Contains(methods.EnumerateArray(), method => method.GetProperty("qualifiedName").GetString() == "F4SE::Init");
        Assert.Contains(methods.EnumerateArray(), method =>
            method.GetProperty("qualifiedName").GetString() == "REL::ID::address");
        Assert.Contains(methods.EnumerateArray(), method =>
            method.GetProperty("qualifiedName").GetString() == "RE::BSCRC32<std::basic_string_view<CharT>>::operator()" &&
            method.GetProperty("returnType").GetProperty("elementType").GetProperty("spelling").GetString() == "unsigned int");
        Assert.Contains(methods.EnumerateArray(), method =>
            method.GetProperty("qualifiedName").GetString() == "RE::BSCRC32<std::int32_t>::operator()" &&
            method.GetProperty("parameters")[0].GetProperty("type").GetProperty("spelling").GetString() == "int");
        Assert.Contains(methods.EnumerateArray(), method =>
            method.GetProperty("qualifiedName").GetString() == "RE::ACTOR_BASE_DATA::ACTOR_BASE_DATA" &&
            method.GetProperty("isImplicit").GetBoolean());

        var loadGame = Assert.Single(model.GetProperty("events").EnumerateArray(),
            item => item.GetProperty("payload").GetProperty("declarationName").GetString() == "RE::TESLoadGameEvent");
        Assert.Contains(loadGame.GetProperty("endpoints").EnumerateArray(), endpoint =>
            endpoint.GetProperty("kind").GetString() == "SourceGetter" &&
            endpoint.GetProperty("declarationName").GetString() == "RE::TESLoadGameEvent::GetEventSource");

        var radsDisplay = Assert.Single(model.GetProperty("events").EnumerateArray(),
            item => item.GetProperty("payload").GetProperty("declarationName").GetString() == "RE::CurrentRadsDisplayMagnitude");
        Assert.Contains(radsDisplay.GetProperty("endpoints").EnumerateArray(), endpoint =>
            endpoint.GetProperty("kind").GetString() == "SinkField" &&
            endpoint.GetProperty("declarationName").GetString() == "RE::PowerArmorGeometry::radsCount");
    }

    private Task<CliResult> RunCli(params string[] arguments)
    {
        return RunCli(arguments, discoverToolchain: false);
    }

    private async Task<CliResult> RunCli(string[] arguments, bool discoverToolchain)
    {
        var executableName = OperatingSystem.IsWindows() ? "F4Forge.Generator.Cli.exe" : "F4Forge.Generator.Cli";
        var startInfo = new ProcessStartInfo
        {
            FileName = Path.Combine(AppContext.BaseDirectory, executableName),
            WorkingDirectory = testDirectory.FullName,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true,
        };
        if (discoverToolchain && startInfo.Environment.TryGetValue("INCLUDE", out var includes) && includes is not null)
        {
            // Preserve a manually supplied spdlog path while testing discovery of MSVC and the Windows SDK.
            startInfo.Environment["INCLUDE"] = string.Join(Path.PathSeparator,
                includes.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .Where(directory => File.Exists(Path.Combine(directory, "spdlog", "spdlog.h"))));
        }

        foreach (var argument in arguments)
        {
            startInfo.ArgumentList.Add(argument);
        }

        using var process = Process.Start(startInfo) ?? throw new InvalidOperationException("Failed to start the CLI.");
        var standardOutput = process.StandardOutput.ReadToEndAsync();
        var standardError = process.StandardError.ReadToEndAsync();
        using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(1));
        try
        {
            await process.WaitForExitAsync(timeout.Token);
        }
        catch (OperationCanceledException)
        {
            if (!process.HasExited)
            {
                process.Kill(entireProcessTree: true);
                await process.WaitForExitAsync();
            }

            throw new TimeoutException("The CLI did not exit within one minute.");
        }

        return new CliResult(process.ExitCode, await standardOutput, await standardError);
    }

    public void Dispose()
    {
        testDirectory.Delete(recursive: true);
    }

    private sealed record CliResult(int ExitCode, string StandardOutput, string StandardError);
}
