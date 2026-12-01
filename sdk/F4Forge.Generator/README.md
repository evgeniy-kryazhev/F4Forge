# F4Forge.Generator

Run the generator from the repository root on Windows x64 with the .NET 10 SDK, Visual C++ tools and Windows SDK installed. NuGet supplies CppSharp and its native parser.

```powershell
dotnet run --project sdk/F4Forge.Generator -c Release -- native/lib/dearmoddingui-api/include build/font-bindings --header DearModdingUI/FontMetrics.h
```

The first argument is the public include directory. The second is the output directory. Repeat `--header` to select entry headers, or omit it to parse the headers in the directory tree together. Use `--archive` to supply the compiled implementations from a native `.lib`. Run with `--help` for include paths, build definitions and prefix headers.

`AutoRegistry.cpp` registers native functions with the host. `--parts` splits larger registries across several C++ compilation units. `AutoEventSinks.h` contains the event payload adapters. `Bindings.g.cs` exposes the registered operations, events, enums, layouts and field accessors. `CommonLib.g.cs` provides typed views over borrowed native objects and event sources. `API.md` lists routes and coverage gaps. Use a separate output directory for each standalone library.

From the repository root, run `xmake build F4Forge.Bindings` to process the pinned CommonLibF4, F4SE and Scaleform entry headers together with the DearModdingUI C ABI. Run `xmake build F4Forge.CommonLibBindings` to compile the generated C++.

CppSharp parses the native headers and emits C# method signatures and enums through its `CSharpSources` generator. F4Forge projects native declarations onto the bridge ABI, supplies the `Bridge.Invoke` method bodies, and generates matching native registrations and event adapters. Native handles, owned return values and variadic arguments use the bridge's wire types. Plugin table calls and synchronous callback translation run in the native bridge.

The parser uses a temporary compatibility overlay for the pinned headers. The native compiler builds against the original submodules.

For a function-pointer parameter, subscribe with `Bridge.On<Bridge.NativeCallback>` using the generated callback channel constant next to the binding. Pass `true` to the binding to install the native handler. The callback carries arguments in declaration order and can return a scalar through `Reply`. Keep the subscription alive for the desired registration lifetime.
