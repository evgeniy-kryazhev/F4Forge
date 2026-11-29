# Working on F4Forge

F4Forge is an F4SE host for C# plugins in Fallout 4. The native host uses C++23 and CommonLibF4. The managed SDK targets .NET 10 on Windows x64.

## CommonLibF4 binding coverage

- Full generated coverage of the pinned CommonLibF4 API is a project requirement. Track missing declarations as coverage gaps, including private and protected members. For a declaration the generator cannot expose, record the specific technical reason in the generated catalog.
- Generate every CommonLibF4 binding and adapter through `tools/HeaderParser/`, including native call wrappers, registrations, event adapters, and matching C# declarations. Never handwrite a per-member or per-type adapter in the host, bridge, or SDK. A handwritten exception requires an explicit user request for that specific adapter.
- A request to add, extend, or fully cover an SDK feature authorizes work on the public C# SDK over the existing generated `Bindings` and `Events`. Keep the generator, native host, bridge, and generated outputs out of the change. Report any missing binding and the SDK operation it prevents.
- Change binding coverage only when the user explicitly requests work on the bindings or generator. Maintain one general CommonLibF4 generator. Implement reusable discovery, type mapping, and emission rules there. Do not introduce feature-specific generators, special cases, or handwritten adapters to complete an SDK request.
- Treat `build/generated/bindings/` as build output. Change the generator to update these files. Use the generated `API.md` to verify coverage.

## Extending the SDK

- For a plugin-facing feature, first look up the method or event in `build/generated/bindings/API.md`. Implement the convenience API in C# using the generated `Bindings` methods and `Events` payloads. For example, `GameEvents.OnGameLoaded` wraps `Events.TESLoadGameEvent`.
- Match each SDK namespace to its feature folder under `sdk/src/`. For example, `Input/InputEvents.cs` belongs to `F4Forge.Input` and `Plugins/IPlugin.cs` belongs to `F4Forge.Plugins`. Use `F4Forge.Bridge` for the managed bridge in `sdk/src/bridge/` and its generated `Bindings` and `Events` types. Use *plugin* for a managed extension and `PluginLoader` for its loader.
- Preserve direct access for plugin authors through `Bindings`, `Bridge.Invoke<T>`, and `Bridge.On<T>`. Callbacks run synchronously on the notifying thread. Native addresses in payloads are borrowed.

## Code readability

Use descriptive names, conventional formatting, and explicit control flow and error handling in every language. Give each logical step its own line. Use concise comments to explain non-obvious decisions, lifetime requirements, or invariants.

## Building and testing

Run commands from the repository root. Choose the check that exercises the changed layer.

| Task | Command |
| --- | --- |
| Regenerate the CommonLibF4 catalog | `xmake build F4Forge.Bindings` |
| Run managed tests | `dotnet test F4Forge.slnx -c Release` |
| Build and exercise the native host with a C# test plugin | `xmake build F4Forge.Hosting.Tests` followed by `xmake run F4Forge.Hosting.Tests` |
| Build the distributable host | `xmake build F4Forge` |
| Build the example plugin | `dotnet build examples/HelloWorld/HelloWorld.csproj -c Release` |

## Deployment

Install `build/dist/F4Forge.dll` in `Data/F4SE/Plugins/`. Install managed plugins in `Data/F4Forge/` or its subdirectories. The host embeds the managed SDK. When a plugin starts using a newly generated type, deploy the corresponding host build with it. Check startup, plugin count, and plugin messages in `Data/F4SE/Plugins/F4Forge/Net.log`.
