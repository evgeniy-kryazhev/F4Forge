# F4Forge.Generator

## Building the SDK with CppAst

`dotnet build sdk/F4Forge.Common/F4Forge.Common.csproj -c Release` generates the published SDK contract with CppAst under `build/generated/cppast-sdk`. The build needs the Visual C++ and Windows SDK headers, the library submodules, and spdlog 1.16 headers. Set `INCLUDE` to the spdlog include directory when it is outside the configured toolchain paths.

The CLI exports the managed and native SDK files by default.

```powershell
dotnet run --project sdk/generator/F4Forge.Generator.Cli -c Release -- native/lib/commonlibf4 -o build/generated/cppast-sdk
```

The versioned contract preserves published C# declarations, native keys, and event snapshots. The formatter resolves the legacy method ABI and checks the published data and event declarations against CppAst. To update the contract for an intentional API change, run `ExportSdkContract.py` with the legacy generated directory, `CommonLibF4.LegacyAbi.json`, and the destination `F4Forge.SdkContract.json.gz`.

## Legacy generator

Run the generator from the repository root on Windows x64 with the .NET 10 SDK, Visual C++ tools and Windows SDK installed. NuGet supplies CppSharp and its native parser.

```powershell
dotnet run --project sdk/F4Forge.Generator -c Release -- native/lib/dearmoddingui-api/include build/font-bindings --header DearModdingUI/FontMetrics.h
```

The first argument is the public include directory. The second is the output directory. Repeat `--header` to select entry headers, or omit it to parse the headers in the directory tree together. Use `--archive` to supply the compiled implementations from a native `.lib`. Run with `--help` for include paths, build definitions and prefix headers.

`AutoRegistry.cpp` registers native functions with the host. `--parts` splits larger registries across several C++ compilation units. `AutoEventSinks.h` contains the event payload adapters. `Bindings.g.cs` exposes the registered operations, events, enums, layouts and field accessors. `CommonLib.g.cs` provides typed views over borrowed native objects and event sources. `API.md` lists routes and coverage gaps. Use a separate output directory for each standalone library.

From the repository root, run `xmake build F4Forge.Bindings` to process the pinned CommonLibF4, F4SE and Scaleform entry headers together with the DearModdingUI C ABI. Run `xmake build F4Forge.CommonLibBindings` to compile the generated C++.

CppSharp parses the native headers. Its declaration-context converter and AST visitor enumerate the declarations, including nested types and class members. The bridge retains the parser nodes for ABI details and selects concrete template instantiations for the same visitor.

F4Forge projects the wire API into two CppSharp translation units. `CSharpSources.Process` generates the files, namespaces and nested declarations from that model. The backend supplies bridge-specific record and handle declarations, method bodies, native registrations and event adapters. Plugin table calls and synchronous callback translation run in the native bridge.

The parser uses a temporary compatibility overlay for the pinned headers. The native compiler builds against the original submodules.

For a function-pointer parameter, subscribe with `Bridge.On<Bridge.NativeCallback>` using the generated callback channel constant next to the binding. Pass `true` to the binding to install the native handler. The callback carries arguments in declaration order and can return a scalar through `Reply`. Keep the subscription alive for the desired registration lifetime.
