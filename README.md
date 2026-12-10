<div align="center">

<img src="assets/f4forge-logo.svg" alt="F4Forge — winged gear logo" width="560">

<h1>F4Forge</h1>

<p><strong>An open-source C# modding framework for Fallout 4</strong></p>

[![Development status](https://img.shields.io/badge/status-early%20development-FF9800?style=flat-square)](#project-status)
[![.NET](https://img.shields.io/badge/.NET-10-512BD4?style=flat-square&logo=dotnet)](https://dotnet.microsoft.com/)
[![C++](https://img.shields.io/badge/C%2B%2B-23-00599C?style=flat-square&logo=cplusplus)](#build-and-test)
[![Platform](https://img.shields.io/badge/platform-Windows%20x64-444444?style=flat-square)](#installation)
[![License](https://img.shields.io/badge/license-MIT-FF9800?style=flat-square)](LICENSE)

[**Nexus Mods**](https://www.nexusmods.com/fallout4/mods/110330) · [**Releases**](https://github.com/evgeniy-kryazhev/F4Forge/releases) · [**Documentation**](#documentation) · [**Report an issue**](https://github.com/evgeniy-kryazhev/F4Forge/issues)

</div>

---

## About

F4Forge is a modular SDK host built on F4SE that lets developers create Fallout 4 plugins in C#.

My goal is to make Fallout 4 modding more accessible to .NET developers and give mod authors a way to work with the game through a managed API, without having to write native C++ code for every plugin.

## Project status

> [!IMPORTANT]
> F4Forge is still in early development. The API is experimental and may change without backward compatibility. Game API coverage is incomplete, and not every integration has been verified in-game.

There is still a lot of work ahead, but I hope to bring F4Forge to a stable release and make it a useful tool for the Fallout 4 modding community.

## What you can build with F4Forge

The current SDK provides a foundation for the following capabilities. These are implemented areas, not a promise of complete engine coverage.

| Area | Capabilities |
| --- | --- |
| **Managed plugins** | C# plugin discovery, isolated assembly contexts, startup and shutdown lifecycle |
| **Game objects** | Typed forms, actors, references, player queries and actor value operations |
| **Game events** | Lifecycle, saves, actors, player location, input and menu notifications |
| **Papyrus** | Dynamic calls to global functions, script methods and properties; native callback registration |
| **UI** | Scaleform operations, pause menu integration and optional PrismaUI_F4 views |
| **Console** | Command handling and synchronous interception |
| **Threading** | Game-thread scheduling and asynchronous notifications |
| **Infrastructure** | Shared message and event channels, configurable serialization, logging and diagnostics |

## Installation

**Requirements:** Fallout 4, F4SE and .NET 10 x64 Runtime.

For players, the framework is distributed as a single native DLL with the managed SDK embedded. Managed plugins and their dependencies are installed separately.

Install `build/bin/F4Forge.dll` in `Data/F4SE/Plugins/`, or use the single-DLL ZIP created by
`scripts/build-archive.ps1`. The plugin loads the embedded .NET SDK directly from memory.
For a manual upgrade, remove `F4Forge.Core.dll` from `Data/F4SE/Plugins/` and any standalone
`F4Forge.Net.dll` from that directory or its `F4Forge/` subdirectory. In MO2, fully replace the previous mod.
Players need F4SE and .NET Runtime 10 x64. No separate `nethost.dll` is required:
its code is included in the plugin. The CLR startup configuration is created in a temporary file and then deleted.

> [!NOTE]
> Managed plugins execute as trusted code in the game process. Assembly load contexts isolate dependencies, not permissions.

## Create your first plugin

Place plugin DLLs in `Data/F4ForgeNet/`; subfolders of any depth are supported.
The loader searches for DLLs recursively without manifests. Libraries that do not implement `IPlugin`,
SDK copies, and native DLLs are skipped. Each plugin DLL references `F4Forge.Net.dll`
and contains exactly one public class implementing `IPlugin` with a parameterless constructor.
`IPlugin` and `PluginContext` are in `F4Forge.Net.Plugins`. Existing managed extensions
must be updated to this API and rebuilt.

```text
Data/
  F4SE/Plugins/
    F4Forge.dll
  F4ForgeNet/
    MyPlugin.dll
    OtherPlugin/
      OtherPlugin.dll
      Dependency.dll
```

Place dependencies next to the plugin DLL. `context.Directory` points to that DLL's folder.
Plugins are discovered in path order. Each plugin's `StartAsync` runs independently;
completion order does not provide a dependency mechanism between plugins.

```csharp
using F4Forge.Net.Plugins;

public sealed class MyPlugin : IPlugin
{
    public Task StartAsync(PluginContext context, CancellationToken cancellationToken)
    {
        context.Messages.Register<object?, string>("myplugin.title", _ => "My plugin");
        return Task.CompletedTask;
    }

    public ValueTask DisposeAsync()
    {
        // Stop background work and release resources owned by the plugin.
        return ValueTask.CompletedTask;
    }
}
```

The SDK automatically removes registrations when a plugin stops or fails to start.
Shutdown cancels startup and asynchronous notifications, waits for them to complete,
calls `DisposeAsync`, and unloads the assembly context. The game thread does not wait for this process.
Notifications, interceptors, and returning to the game thread are described in
[async-lifecycle.md](docs/async-lifecycle.md).
Typed notifications use `context.Subscribe<TEvent>(handler)`;
the channel name is defined once in the event type through `IGameEvent.EventName`.
Data requests use `Messages.Query(IQuery<TResult>)`, and state changes use
`Messages.Execute(ICommand<TResult>)`; contracts and examples are described in
[operations.md](docs/operations.md).
Dynamic calls to functions and properties in other Papyrus scripts are available through
`new GamePapyrus(context)`; PrismaUI and F4SE UI examples are in [papyrus.md](docs/papyrus.md) and [ui-extensions.md](docs/ui-extensions.md).
Plugins are isolated through `AssemblyLoadContext`; individual plugin errors are logged to
`F4Forge/Net.log`. Automatic plugin reloading is not implemented yet.

## Architecture

```mermaid
flowchart TD
    G["Fallout 4 / F4SE / CommonLibF4"] <--> N["Native game modules"]
    subgraph Native["F4Forge.dll"]
        N <--> C["Message channel · Events · Serializer"]
    end
    C <--> B["Native / managed ABI"]
    B <--> M["F4Forge.Net — embedded .NET SDK"]
    M <--> P1["C# plugin A"]
    M <--> P2["C# plugin B"]
    M <--> P3["C# plugin C"]
```

| Component | Role |
| --- | --- |
| [`native/src/core/`](native/src/core/) | Shared message and event channels, serializers and component registry |
| [`native/src/modules/`](native/src/modules/) | Self-registering game adapters and features |
| [`native/src/loaders/`](native/src/loaders/) | SDK hosting |
| [`sdk/dotnet/F4Forge.Net/`](sdk/dotnet/F4Forge.Net/) | Managed API, plugin loading and interop |
| [`sdk/`](sdk/) | Language-specific SDKs, each with its own loading policy |

The build embeds `F4Forge.Net.dll` in `F4Forge.dll` and also produces a standalone SDK assembly for plugin developers to reference.

<details>
<summary><strong>Shared channel and extension contracts</strong></summary>

The SDK uses the existing channels and typed contracts:

| Purpose | API | Namespace |
| --- | --- | --- |
| Calls and responses | `context.Messages`, `IMessageChannel` | `F4Forge.Net.Messaging` |
| Typed queries and state changes | `Query`, `Execute`, `IQuery<T>`, `ICommand<T>` | `F4Forge.Net.Operations` |
| Notifications | `context.Events`, `IEventChannel`, `IGameEvent` | `F4Forge.Net.Events` |
| Game object resolution and types | `new GameObjects(context.Messages)`, `Form`, `IFormQuery<T>`, `IFormType<T>` | `F4Forge.Net.Objects` |
| Console handlers | `new GameConsole(context.Messages)`, `IConsole` | `F4Forge.Net.Console` |
| Synchronous decisions before an action | `new GameInterception(context)` | `F4Forge.Net.Interception` |
| Script calls | `new GamePapyrus(context)` | `F4Forge.Net.Papyrus` |
| Plugin diagnostics | `new GameDiagnostics(context)` | `F4Forge.Net.Diagnostics` |
| Game thread scheduling | `new GameThread(context).RunAsync(...)` | `F4Forge.Net.Threading` |

`Query` and `Execute` call the same `IMessageChannel`; they have no separate transport.
Create the services you need and keep their instances to reuse them. The plugin context
still owns its registrations and queued work. `Subscribe<T>()` is an instance method on
`PluginContext`.
Facade names follow the [SDK naming standard](docs/naming.md).
`GameObjects.Query` creates an object of the required C# type from the channel response.
`IFormType<T>` defines type checking and wrapper creation with the same `FormId`, `Session`,
and plugin channel. Custom types can be added without a central registry;
see [foundations.md](docs/foundations.md) for an example.

Specific events, queries, and commands are organized into modules by purpose:
`Player`, `Actors`, `Objects`, `Game`, `Saves`, and `UI`.
Console handlers are grouped under `Console`; state-changing commands are placed
in the `Commands` subfolders of their respective modules.

Request: `{"method":"myplugin.title","arguments":null}`.
Response: `{"success":true,"value":"My plugin"}` or
`{"success":false,"error":{"code":"method_not_found","message":"..."}}`.

C#: `context.Messages.Call<string>("myplugin.title", null)`.
C++: register a handler through `Channel::Add` and call it through `Channel::Call`.
The channel is synchronous, serializes handler execution, and allows nested calls on the same thread.
Do not wait inside a handler for another thread that accesses the channel. JSON
buffers are copied during the call; pointers and game objects are not passed through the channel.
The message size limit is 1 MiB. The channel does not automatically dispatch calls to the game thread.

Native modules start before components in the `ComponentPhase::Sdk` phase.
To add a feature, add a file in `native/src/modules/` with `ComponentRegistration` and a separate
C# extension class in the SDK. The central router and interop table remain unchanged.
To add an SDK, define its build rule in the root `xmake.lua` and add
a loader in `native/src/loaders/` with component registration. Run `xmake f` again after adding files.
All native adapters are included in the native host; new language DLLs use their own `F4Forge.<Language>` name.

</details>

<details>
<summary><strong>Event delivery and subscription semantics</strong></summary>

The event channel is available through `channel.Events()` in C++ and `context.Events` in C#:

```cpp
channel.Events().Publish("game.loaded", {{"saveName", saveName}});
```

```csharp
var subscription = context.Subscribe<GameLoaded>(
    "game.loaded",
    notification => Console.WriteLine(notification.SaveName));

context.Events.Publish("myplugin.ready", new { name = "My plugin" });
subscription.Dispose();

public sealed record GameLoaded(string SaveName);
```

This example shows publication from a game module: the channel itself does not install game hooks.
Subscriptions belong to the plugin and are removed on shutdown or startup failure. Subscribers
are called sequentially, in registration order, on the publishing thread. There is no history or
redelivery. Subscriber errors are logged without interrupting other subscribers.
New subscriptions do not receive a publication that has already started; subscriptions removed before their turn are skipped.

Messages and events share a serial execution lane that allows
nested calls on the same thread. The registry lock is not held while handlers run.
Unsubscribing prevents further calls and waits for an active handler; unsubscribing from within
the handler itself returns immediately. The handler then finishes its current call.
The host shuts down the entire SDK outside handlers; reloading from a handler is not supported.

</details>

<details>
<summary><strong>Serialization and wire protocol</strong></summary>

`IDataSerializer` in C++ and C# is used for requests, arguments, results, errors,
and events. Both channels on each side use the same serializer instance.
In C#, it is also available through `context.Serializer`; method handlers are typed:

```csharp
context.Messages.Register<RenameRequest, bool>("myplugin.rename", request =>
{
    return Rename(request.Name);
});
```

The transport passes bytes with an explicit length, including null bytes. UTF-8 JSON is the current
default implementation, not a transport requirement. JSON conversion is contained in `json_serializer.cpp`
and `JsonDataSerializer.cs`. Native handlers use `DataValue`, a value tree
based on nlohmann; alternative encodings must support the same values.
Method and event names and the format identifier remain UTF-8 strings.

A new format requires two `IDataSerializer` implementations: C++ with `SerializerRegistration`
and C# with a public parameterless constructor in the SDK assembly. They must encode
the protocol fields `method`, `arguments`, `event`, `data`, `success`, `value`, `error`, `code`,
and `message` identically. Select the format through the `F4FORGE_DATA_FORMAT` environment variable before starting the game
(default: `json`). The SDK automatically discovers the matching implementation;
unknown or mismatched formats are rejected before plugins are loaded.

Serializers must be thread-safe, must not retain input buffers, and must signal
parsing errors by throwing an exception. The format is fixed when the host is created.

</details>

## Documentation

| Guide | Description |
| --- | --- |
| [Async lifecycle](docs/async-lifecycle.md) | Plugin startup, shutdown, notifications, interception and game-thread scheduling |
| [Operations](docs/operations.md) | Typed queries and commands |
| [Foundations](docs/foundations.md) | Game objects, diagnostics and hook validation |
| [Papyrus bridge](docs/papyrus.md) | Dynamic VM calls, methods and properties |
| [UI extensions](docs/ui-extensions.md) | PrismaUI_F4, Scaleform and reusable extensions |
| [Naming conventions](docs/naming.md) | SDK API conventions |
| [Native API reference](docs/api.md) | CommonLibF4 implementation checklist and event catalogs |
| [Repository guidelines](AGENTS.md) | Architecture, extension rules and contribution workflow |

<details>
<summary><strong>Regenerating the native API reference</strong></summary>

[docs/api.md](docs/api.md) lists CommonLibF4 methods and functions by header and
scope. Mark an entry after implementing it in F4Forge; regeneration keeps checked
entries whose signatures are unchanged.

After configuring the build dependencies, regenerate the reference from the repository root:

```powershell
dotnet run --project sdk/dotnet/tools/F4Forge.GeneratorApi -c Release -- .
```

The generator parses the headers using the installed Visual Studio x64 toolset and
Windows SDK. Set `F4FORGE_SPDLOG_INCLUDE` if the spdlog headers are outside the xmake
package cache. The normal F4Forge build does not run the documentation generator.

</details>

## Build and test

Requires MSVC with C++23 support, .NET SDK 10 x64, xmake 3.1+, and the submodule dependencies:

```powershell
git submodule update --init --recursive
xmake f -m releasedbg -y
xmake -j 2
xmake run F4Forge.Channel.Tests
xmake run F4Forge.Regression.Tests
xmake run F4Forge.Events.Tests
xmake run F4Forge.Components.Tests
xmake run F4Forge.Hosting.Tests
dotnet test tests/dotnet/F4Forge.Net.Tests/F4Forge.Net.Tests.csproj -c Release
```

To create the distributable archive, run:

```powershell
.\scripts\build-archive.ps1
```

The archive is created under `build/packages/`.

### Logs

- Native: `F4Forge.log` in the game's F4SE log directory.
- Managed: `Data/F4SE/Plugins/F4Forge/Net.log`.

<details>
<summary><strong>Development tools</strong></summary>

Skills: `.agents/skills/cpp-pro` from `Jeffallan/claude-skills` and
`.agents/skills/dotnet-pinvoke` from the official `dotnet/skills` repository.
Project MCPs in `.codex/config.toml`: Microsoft Learn (MSVC/C++/.NET) and Context7
(library documentation). After installation, restart the MCP connections; skills become available
on the next turn. MCPs are only needed by the development assistant, not by the build or the game.

</details>

## Contributing

F4Forge is open to everyone. I'd really appreciate any feedback, advice, bug reports or contributions. If you're interested in the project or have experience with Fallout 4 modding, I'd love to hear from you.

- Report problems or suggest features in [GitHub Issues](https://github.com/evgeniy-kryazhev/F4Forge/issues).
- Browse the [API implementation checklist](docs/api.md) to find areas that still need work.
- Read [AGENTS.md](AGENTS.md) before contributing, and keep changes focused on reusable framework capabilities.

## License

F4Forge is distributed under the [MIT License](LICENSE).

---

<div align="center">

<strong>Built for the Fallout 4 modding community.</strong>

Thanks for taking an interest in the project!

</div>
