# Working on F4Forge

F4Forge is an F4SE host for C# plugins in Fallout 4. The native host uses C++23 and CommonLibF4. The managed SDK targets .NET 10 on Windows x64.

## Mandatory change scope

- Make the smallest change that satisfies the user's request. Reuse existing code, models, and APIs wherever they meet the requirement.
- Edit only files and code directly required by the task. Do not include unrelated refactoring, renaming, reformatting, fixes, or configuration changes. Report unrelated findings separately.

## Mandatory native bridge

- Keep dependencies one-way (`SDK → bridge → CommonLibF4`). The bridge must work independently of the high-level SDK. Its implementation and generated routes must not reference SDK types or depend on SDK naming or feature conventions.
- Keep the bridge small and fast. Register each native method once under its canonical signature. Implement convenience names, overloads, and feature wrappers in the SDK.
- The F4Forge bridge is the only permitted communication path between managed code and native Fallout 4, F4SE, CommonLibF4, or integration plugins. This applies to the SDK, managed plugins, examples, and integration implementations.
- Route every native operation through a registered bridge method and every native event or callback through the bridge event channel. Generated bindings must obey the same rule. Obtaining a native address through the bridge does not authorize managed code to dereference it or call a function table directly.
- Never bypass the bridge with direct P/Invoke (`DllImport` or `LibraryImport`), DLL or export lookup, unmanaged delegates or function pointers, raw memory access, or callbacks registered directly with a native plugin. Keep native API invocation and callback translation on the native side of the bridge.
- If a required operation or event has no bridge route, report the missing binding. When generator work is authorized, add the route through `sdk/F4Forge.Generator/` and regenerate with `xmake build F4Forge.Bindings`.

## CommonLibF4 binding coverage

- Full generated coverage of the pinned CommonLibF4 API is a project requirement. Track missing declarations as coverage gaps, including private and protected members. For a declaration the generator cannot expose, record the specific technical reason in the generated catalog.
- Generate every CommonLibF4 binding and adapter through `sdk/F4Forge.Generator/`, including native call wrappers, registrations, event adapters, and matching C# declarations. Never handwrite a per-member or per-type adapter in the host, bridge, or SDK. A handwritten exception requires an explicit user request for that specific adapter.
- A request to add, extend, or fully cover an SDK feature authorizes work on the public C# SDK over the existing generated `Bindings` and `Events`. Keep the generator, native host, bridge, and generated outputs out of the change. Report any missing binding and the SDK operation it prevents.
- Change binding coverage only when the user explicitly requests work on the bindings or generator. Maintain one general CommonLibF4 generator. Implement reusable discovery, type mapping, and emission rules there. Do not introduce feature-specific generators, special cases, or handwritten adapters to complete an SDK request.
- Treat `build/generated/bindings/` as build output. Change the generator to update these files. Use the generated `API.md` to verify coverage.

## Extending the SDK

- For a plugin-facing feature, first look up the method or event in `build/generated/bindings/API.md`. Implement the convenience API in C# using the generated `Bindings` methods and `Events` payloads. For example, `GameEvents.OnGameLoaded` wraps `Events.TESLoadGameEvent`.
- Match each SDK namespace to its feature folder under `sdk/F4Forge.Common/`. For example, `Input/InputEvents.cs` belongs to `F4Forge.Input` and `Plugins/IPlugin.cs` belongs to `F4Forge.Plugins`. Use `F4Forge.Bridge` for the managed bridge in `sdk/F4Forge.Common/bridge/` and its generated `Bindings` and `Events` types. Use *plugin* for a managed extension and `PluginLoader` for its loader.
- Preserve direct access for plugin authors through `Bindings`, `Bridge.Invoke<T>`, and `Bridge.On<T>`. Callbacks run synchronously on the notifying thread. Native addresses in payloads are borrowed.

## Code readability

Use descriptive names, conventional formatting, and explicit control flow and error handling in every language. Give each logical step its own line. Use concise comments to explain non-obvious decisions, lifetime requirements, or invariants.

## Building and testing

Run commands from the repository root. Choose the check that exercises the changed layer.

| Task | Command |
| --- | --- |
| Regenerate the CommonLibF4 catalog | `xmake build F4Forge.Bindings` |
| Run managed tests | `dotnet test tests/dotnet/F4Forge.Tests/F4Forge.Tests.csproj -c Release` |
| Build and exercise the native host with a C# test plugin | `xmake build F4Forge.Hosting.Tests` followed by `xmake run F4Forge.Hosting.Tests` |
| Build the distributable host | `xmake build F4Forge` |
| Build the SDK and generator | `dotnet build sdk/F4Forge.slnx -c Release` |

## Deployment

Install `build/dist/F4Forge.dll` in `Data/F4SE/Plugins/`. Install managed plugins in `Data/F4Forge/` or its subdirectories. The host embeds the managed SDK. When a plugin starts using a newly generated type, deploy the corresponding host build with it. Check startup, plugin count, and plugin messages in `Data/F4SE/Plugins/F4Forge/Net.log`.
