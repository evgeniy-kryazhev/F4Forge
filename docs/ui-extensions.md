# Reusable UI and Papyrus extensions

These capabilities belong to F4Forge and contain no MCM-specific script names, setting formats, or UI assets.
Engine operations use the existing scheduler, serializer, channels, and plugin lifetime.
No new interop exports or central dispatch table entries are required.

## PrismaUI_F4 views

```csharp
using F4Forge.Net.UI;

var ui = new GamePrismaUi(context);
if (!await ui.IsAvailableAsync(cancellationToken))
{
    throw new InvalidOperationException("PrismaUI_F4 API v2 is required.");
}

var view = await ui.CreateAsync("MyMod/index.html", message =>
{
    context.Events.Publish("myplugin.ui.message", message);
}, cancellationToken);
await view.WaitUntilReadyAsync(cancellationToken);
await view.SendAsync("application-defined text");
await view.ShowAsync();
```

JavaScript sends text with `window.f4forge(text)` and receives text in
`window.f4forgeReceive = function (text) { ... }`. Application serialization is chosen by the plugin.
Renderer callbacks copy borrowed data and queue publication on the game thread.
Readiness is subscribed before native creation, so immediate completion is supported.
Dispose detaches callbacks synchronously and schedules unfocus/destruction without retaining managed callback state.
Destruction uses the shared game-thread dispatcher and can finish after the event
runtime stops; it retains only the process-lifetime renderer API and its retired
view identity.

The Prisma JS listener ABI supplies only the message text. PrismaUI_F4 can queue callbacks
on F4SE before destroying a view and gives F4Forge no way to drain those callbacks.
F4Forge therefore retires the callback identity assigned to each nonzero view handle,
even after destruction or failed initialization. Creation that returns no handle does
not consume a slot. The limit is 256 such assignments per process; keep a view and use
show/hide when reopening the same UI. Core must remain loaded while Prisma callbacks can execute.
If the renderer returns a handle that is still active or awaiting destruction,
F4Forge revokes the affected callbacks and leaves the ambiguous handle to the renderer.

A future renderer API could remove this limit by passing a unique registration token
to both the JS listener and the DOM-ready callback, or by explicitly guaranteeing that
unregistration drains callbacks already queued on both the renderer and F4SE.

The copied upstream header explicitly permits use in mods. It comes from
`NomadsReach/framework-F4-Conversion` commit `d71e84f9b872cd30aebe848b1ef266173157db9c`.
F4Forge does not redistribute the renderer or modify PrismaUI_F4.

## Native Papyrus callbacks and external events

`GamePapyrusFunctions.RegisterAsync` binds a static native function declared in a separately compiled Papyrus script.
Signatures support `none`, `bool`, `int`, `float`, and `string`; parameters cannot be `none`.
Handlers are synchronous and must never wait on asynchronous work that needs the shared channel or game thread.

```csharp
using F4Forge.Net.Papyrus;

var functions = new GamePapyrusFunctions(context);
var registration = await functions.RegisterAsync(
    "MyNativeApi", "Count", "int", ["int"],
    arguments => arguments[0].GetInt32() + 1,
    cancellationToken);

var events = new GamePapyrusEvents(context);
await events.SendExternalAsync(
    "MyModChanged", ["SettingName", 42], cancellationToken);
```

Papyrus event receivers can forward their arguments to such registered native functions, giving C# an owned callback.
Receiver scripts and their `RegisterForExternalEvent` / unregistration policy belong to the consuming mod;
the SDK does not automatically attach scripts or invent a receiver quest.
`SendExternalAsync` enumerates F4SE registrations and dispatches their callbacks with copied primitive arguments.

The VM owns registered function objects permanently. Disposing a registration revokes its managed callback;
the remaining VM stub safely fails subsequent calls. Registration names cannot currently be reused in the same process.
Shutdown disables bindings before the channel is released, including partial startup rollback.

## Pause menu and Scaleform

`GamePauseMenu.Register(label, Func<Task>)` adds an independent entry to the standard pause menu.
Multiple plugins can register entries. Selection callbacks use the plugin's tracked asynchronous event lifetime.
Disposal removes the entry and its callback; no replacement `MainMenu.swf` is distributed.
The native pause-menu movie-advance hook reconciles owned entries after the engine updates the list,
including later `InitList` rebuilds. It preserves other entries and inserts registered items near the top.
The dynamic timeline root retains the selection callback; the sealed `MainMenu` instance is not extended.
Startup, registration, menu opening, and list synchronization are logged as `Pause extensions`.

The standalone regression executable checks delayed population, full list replacement, multiple consumers,
duplicate repair, Unicode labels, and final cleanup without loading the game. From an x64 Visual Studio
Developer Command Prompt at the repository root:

```bat
cl /nologo /std:c++latest /EHsc /W4 /WX /utf-8 /Fe:build\tests\F4Forge.PauseMenu.Tests.exe /Fo:build\tests\pause_menu_tests.obj native\src\tests\pause_menu_tests.cpp
build\tests\F4Forge.PauseMenu.Tests.exe
```
The adapter relies on the standard Fallout 4 menu list path and must be verified against custom menu replacements.

`GameScaleform` provides copied primitive/array reads, writes, and function calls on open movies.
The non-generic `InvokeAsync` overload discards arbitrary return values, which is useful for external plugin callbacks.
No Scaleform objects or pointers cross the SDK boundary.

Reads and writes support a nesting depth of 32 (root depth zero) and up to 65,536
elements per array. Each operation also has a cumulative budget of 65,537 visited
values, 512 KiB of copied string bytes, and 1 MiB of estimated output (12 bytes per
value plus raw string bytes). Invocation shares that budget across all arguments and
any converted result. Argument conversion can fail before the function is called;
result conversion can fail after the function has executed. Repeated references are
charged on every visit; cycles terminate at a conversion limit. Limit errors use the
standard Channel error protocol, and the transport still applies its encoded size limit.

## Supporting game data

- `GameGlobals`: read/write TESGlobal values by plugin-local ID, including light plugins; an empty plugin uses a runtime ID.
- `GamePluginFiles`: check whether an ESP/ESM/ESL is active.
- `GameNativePlugins`: inspect loaded native DLL dependencies without loading them.
- `GameFormText`: localized form descriptions.
- `GameResources`: text reads through engine resources, including BA2 archives, with a 128 KiB limit.
- `GameInput`: copied pause/modifier state and XInput controller state without consuming engine input.
- `ExecuteConsoleCommandAsync`: engine console execution preserving the existing command hooks.

Managed transport tests cover scope isolation, late messages, immediate readiness, nested calls, failed creation,
owned cleanup, and an alternate serializer. Real VM, focus, resource archives, controller routing, and pause-menu
integration still require game acceptance on the target runtime.
