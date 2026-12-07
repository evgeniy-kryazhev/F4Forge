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
        Assert.Contains("sdk", result.StandardOutput);
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task ExportsThePublishedSdkContractByDefault()
    {
        var library = FindCommonLibDirectory();
        var output = Path.Combine(testDirectory.FullName, "sdk");

        var result = await RunCli(library, "-o", output);

        Assert.True(result.ExitCode == 0, result.StandardError);
        var bindings = File.ReadAllText(Path.Combine(output, "Bindings.g.cs"));
        var views = File.ReadAllText(Path.Combine(output, "CommonLib.g.cs"));
        var registry = string.Join(Environment.NewLine, Directory.EnumerateFiles(output, "AutoRegistry*.cpp")
            .Select(File.ReadAllText));
        Assert.Contains("namespace F4Forge.Bridge", bindings);
        Assert.Contains("public static partial class SourceEvents", bindings);
        Assert.Contains("public static partial class NativeVTables", bindings);
        Assert.Contains("private static void PublishCommonLibEvent", bindings);
        Assert.Contains("namespace F4Forge.CommonLib.Generated.RE", views);
        Assert.Contains("registry.Register(\"RE::TESForm::GetFormID() const\"", registry);
        Assert.Contains("registry.Register(\"RE::TESForm::formID.get\"", registry);
        Assert.Contains("registry.Register(\"TESLoadGameEvent.ObserveSource\"", registry);
        Assert.Contains("registry.Register(\"NativeVTables.GetAddress\"", registry);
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
        Assert.Contains("bindings::Construct<::F4SE::InitInfo>", source);
        Assert.Contains("F4SE::Init(const F4SE::LoadInterface*, F4SE::InitInfo)", source);
        Assert.Contains("F4SE::GetPluginInfo(std::basic_string_view<char, std::char_traits<char>>)", source);
        Assert.Contains("registry.Register(\"F4SE::GetPluginInfo(std::basic_string_view<char>)\"", source);
        Assert.Contains("registry.Register(\"RE::BSCRC32<RE::detail::BSFixedString<char, false>>::BSCRC32()\"", source);
        Assert.Contains("\"RE::GetEntry(RE::BSStringPool::Entry*&, const char*, bool)\"", source);
        Assert.Contains("\"RE::GetEntry(RE::BSStringPool::Entry*&, const wchar_t*, bool)\"", source);
        Assert.Contains("\"RE::NiMatrix3::NiMatrix3(const RE::NiPoint4&, const RE::NiPoint4&, const RE::NiPoint4&)\"", source);
        Assert.Contains("\"RE::BSSimpleList<RE::BGSDebrisData*>::pop_front()\"", source);
        Assert.Contains("plugins::Notify<void>(\"F4SE.MessagingInterface.RegisterListenerOverloada79b000800288a2c.Callback0\"", source);
        Assert.Contains("plugins::Notify<void>(\"F4SE::MessagingInterface::RegisterListener(", source);
        Assert.Contains("plugins::Notify<void>(\"F4SE::SerializationInterface::SetSaveCallback(", source);
        Assert.Contains("registry, \"RE::TESLoadGameEvent::GetEventSource()\");", source);
        Assert.Contains("registry, \"RE::BSScript::Array::operator[](unsigned int)\");", source);
        Assert.Contains("registry, \"RE::BSResourceNiBinaryStream::operator bool() const\");", source);
        Assert.Contains("registry, \"RE::BSResource::FileID::operator==(const RE::BSResource::FileID&) const\");", source);
        Assert.Contains("registry, \"RE::BGSInventoryItem::FindAndWriteStackData(", source);
        Assert.Contains("\"RE::ConsoleLog::PrintLine(const char*, ...)\", bindings::CallVariadic<", source);
        Assert.Contains("RegisterOperator_OperatorNew<::RE::BGSInventoryList, std::type_identity_t<void*> (*)(unsigned long long), unsigned long long>", source);
        Assert.Contains("CommonLib.Event::RE::TESLoadGameEvent.ObserveSource", source);
        Assert.Contains("CommonLib.Event::RE::TESLoadGameEvent.Observe::SourceGetter::RE::TESLoadGameEvent::GetEventSource", source);
        Assert.Contains("CommonLib.Data::F4SE::InitInfo::log.Get", source);
        Assert.Contains("CommonLib.Data::F4SE::InitInfo::log.Set", source);
        Assert.Contains("a consteval function can only be called during compilation", source);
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
        Assert.Contains("\"F4SE::GetPluginInfo(std::basic_string_view<char>)\"", source);
        Assert.Contains("Bridge.Invoke<sbyte>(\"RE::TESGrass::GetDensity() const\"", source);
        Assert.Contains("Bridge.InvokeVoid(", source);
        Assert.Contains("public static global::F4Forge.Bridge.NativeValue @Create()", source);
        Assert.Contains("public static bool @RegisterListener(nint @instance, bool @a_handler)", source);
        Assert.Contains("public const string @RegisterListenerCallback0", source);
        Assert.Contains("public static nint @OperatorIndex(nint @instance, uint @a_pos)", source);
        Assert.Contains("Bridge.Invoke<bool>(\"RE::BSResourceNiBinaryStream::operator bool() const\"", source);
        Assert.Contains("Bridge.InvokeVoid(\"RE::ConsoleLog::PrintLine(const char*, ...)\", [", source);
        Assert.Contains("public readonly record struct @RE__TESLoadGameEvent", source);
        Assert.Contains("Bridge.On(Name, Decode, handler);", source);
        Assert.Contains("public static bool @Get_log(nint @instance)", source);
        Assert.Contains("public static void @Set_log(nint @instance, bool @value)", source);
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
    public async Task ExportsJsonNextToExecutableWithoutMsvcIncludePaths()
    {
        var library = FindCommonLibDirectory();
        var modelPath = Path.Combine(AppContext.BaseDirectory, "output", "model.json");
        try
        {
            var result = await RunCli([Path.Combine(library, "include"), "-f", "json"], discoverToolchain: true);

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

        var result = await RunCli(library, "-o", outputDirectory, "-f", "json");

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
    public async Task InstantiatesCallableTemplateMembersAndReportsInvalidBodies()
    {
        var library = CreateLibrary("""
            template <class T>
            struct Operations {
                explicit Operations(int) {}
                ~Operations() {}
                T get() const { return T{}; }
                T requires_member() const { return T::missing; }
                T missing_return() const { T{}; }
            };
            static_assert(sizeof(Operations<int>) == 1);

            template <bool Enabled>
            struct Constrained {
                int get() const requires (Enabled) { return 1; }
            };
            static_assert(sizeof(Constrained<true>) == 1);
            static_assert(sizeof(Constrained<false>) == 1);

            struct Pool {
                template <class T> T get() const;
                template <> int get<int>() const { return 1; }
                template <> bool get<bool>() const { return true; }
                template <class T> T operator*() const { return T{1}; }
            };
            template int Pool::operator*<int>() const;
            """);
        var outputDirectory = Path.Combine(testDirectory.FullName, "result");

        var result = await RunCli(library, "-o", outputDirectory, "-f", "cpp");

        Assert.True(result.ExitCode == 0, result.StandardError);
        var source = File.ReadAllText(Path.Combine(outputDirectory, "model.cpp"));
        Assert.Contains("registry, \"Operations<int>::get() const\");", source);
        Assert.Contains("registry.Register(\"Operations<int>::Operations(int)\"", source);
        Assert.DoesNotContain("\"Operations<int>::requires_member() const\"", source);
        Assert.DoesNotContain("\"Operations<int>::missing_return() const\"", source);
        Assert.Contains("registry, \"Constrained<true>::get() const\");", source);
        Assert.DoesNotContain("\"Constrained<false>::get() const\"", source);
        Assert.Contains("the native template instantiation failed", source);
        Assert.Contains("registry, \"Pool::get<int>() const\");", source);
        Assert.Contains("registry, \"Pool::get<bool>() const\");", source);
        Assert.Contains("registry, \"Pool::operator* <int>() const\");", source);
    }

    [Fact]
    public async Task ExportsOwnedResultsAndCopiesBorrowedValuesThroughTheBridge()
    {
        var library = CreateLibrary("""
            struct Result {
                Result() = default;
                Result(const Result&) = delete;
                Result(Result&&) = delete;
                ~Result() noexcept {}
            };
            struct Input {
                Input(const Input&) {}
                Input(Input&&) = delete;
                ~Input() noexcept {}
            };
            inline Result MakeResult() { return {}; }
            inline int ReadInput(Input) { return 1; }
            inline float ReadArray(const float (&values)[2]) { return values[1]; }
            inline float ReadArrayParameter(const float values[2]) { return values[1]; }
            inline bool IsNull(decltype(nullptr)) { return true; }
            template <class T> struct DefaultPolicy {};
            template <class T, template <class> class Policy = DefaultPolicy>
            struct Box { T value; };
            inline int ReadBox(const Box<Box<int>>& value) { return value.value.value; }
            template <class T> class Source;
            inline bool HasSource(Source<int>* value) { return value != nullptr; }
            template <class T>
            struct Container {
            private:
                struct Cursor { T position; };
            public:
                using iterator = Cursor;
                iterator begin() const { return {1}; }
            };
            static_assert(sizeof(Container<int>) == 1);
            struct Message { int value; };
            inline int HandleCallback(int (*callback)(const Message&)) {
                const Message message{7};
                return callback(message);
            }
            """);
        var outputDirectory = Path.Combine(testDirectory.FullName, "result");

        var cpp = await RunCli(library, "-o", outputDirectory, "-f", "cpp");
        Assert.True(cpp.ExitCode == 0, cpp.StandardError);
        var nativeSource = File.ReadAllText(Path.Combine(outputDirectory, "model.cpp"));
        Assert.Contains("registry.Register(\"MakeResult()\"", nativeSource);
        Assert.Contains("registry.Register(\"ReadInput(Input)\"", nativeSource);
        Assert.Contains("registry.Register(\"ReadArray(std::type_identity_t<const float[2]>&)\"", nativeSource);
        Assert.Contains("registry.Register(\"ReadArrayParameter(const float*)\"", nativeSource);
        Assert.Contains("registry.Register(\"IsNull(std::nullptr_t)\"", nativeSource);
        Assert.Contains("registry.Register(\"ReadBox(", nativeSource);
        Assert.Contains("registry.Register(\"HasSource(Source<int>*)\"", nativeSource);
        Assert.Contains("\"Container<int>::begin() const\"", nativeSource);
        Assert.Contains("std::addressof(p0)", nativeSource);
        Assert.DoesNotContain("F4ForgeConstructionProbes", nativeSource);

        var csharp = await RunCli(library, "-o", outputDirectory, "-f", "cs");
        Assert.True(csharp.ExitCode == 0, csharp.StandardError);
        var managedSource = File.ReadAllText(Path.Combine(outputDirectory, "model.cs"));
        Assert.Contains("public static global::F4Forge.Bridge.NativeValue @MakeResult()", managedSource);
        Assert.Contains("public static int @ReadInput(nint", managedSource);
        Assert.Contains("public static float @ReadArray(nint", managedSource);
        Assert.Contains("public static float @ReadArrayParameter(nint", managedSource);
        Assert.Contains("public static bool @IsNull(nint", managedSource);
        Assert.Contains("public static int @ReadBox(nint", managedSource);
        Assert.Contains("public static bool @HasSource(nint", managedSource);
        Assert.Contains("public static global::F4Forge.Bridge.NativeValue @begin(nint", managedSource);
        Assert.Contains("public static int @HandleCallback(bool", managedSource);
    }

    [Fact]
    public async Task ExportsCallableTableFieldsAndRoutesCallbacksThroughTheBridge()
    {
        var library = CreateLibrary("""
            using Notify = void (*)(int) noexcept;
            struct Table {
                int (*read)(int);
                void (*subscribe)(Notify);
                void (*log)(int, ...);
            private:
                void (*hidden)();
            };
            """);
        var output = Path.Combine(testDirectory.FullName, "table");
        var cpp = await RunCli(library, "--format", "cpp", "-o", output);
        Assert.True(cpp.ExitCode == 0, cpp.StandardError);

        var native = File.ReadAllText(Path.Combine(output, "model.cpp"));
        Assert.Contains("registry.Register(\"Table::read(int)\"", native);
        Assert.Contains("const auto function = a0.read;", native);
        Assert.Contains("if (!function)", native);
        Assert.Contains("plugins::Notify<void>(\"Table::subscribe(void (*)(int) noexcept).Callback0\"", native);
        Assert.DoesNotContain("registry.Register(\"Table::hidden(", native);
        Assert.DoesNotContain("registry.Register(\"Table::log(", native);
        Assert.Contains("variadic function-pointer field", native);

        var csharp = await RunCli(library, "--format", "cs", "-o", output);
        Assert.True(csharp.ExitCode == 0, csharp.StandardError);
        var managed = File.ReadAllText(Path.Combine(output, "model.cs"));
        Assert.Contains("public static int @read(nint @instance, int @argument0)", managed);
        Assert.Contains("public static void @subscribe(nint @instance, bool @argument0)", managed);
        Assert.Contains("public const string @subscribeCallback0", managed);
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

        var result = await RunCli(library, "--output", outputDirectory.FullName, "--format", "json");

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

        var coverage = model.GetProperty("coverage");
        Assert.Equal(model.GetProperty("events").GetArrayLength(),
            coverage.GetProperty("summary").GetProperty("projectedEvents").GetInt32());
        Assert.Contains(coverage.GetProperty("dataRoutes").EnumerateArray(), entry =>
            entry.GetProperty("qualifiedName").GetString() == "F4SE::InitInfo::log" &&
            entry.GetProperty("setRoute").GetString() == "CommonLib.Data::F4SE::InitInfo::log.Set");
        Assert.Contains(coverage.GetProperty("dataGaps").EnumerateArray(), gap =>
            gap.GetString()!.Contains("REL::ID::m_id", StringComparison.Ordinal));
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
        using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(2));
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

            throw new TimeoutException("The CLI did not exit within two minutes.");
        }

        return new CliResult(process.ExitCode, await standardOutput, await standardError);
    }

    public void Dispose()
    {
        testDirectory.Delete(recursive: true);
    }

    private sealed record CliResult(int ExitCode, string StandardOutput, string StandardError);
}
