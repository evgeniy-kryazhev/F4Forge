# Repository Guidelines

## Project Language

Use English throughout the project, including documentation, code identifiers,
comments, log and error messages, commit messages, and pull request descriptions.

## Structure and Architecture

F4Forge targets Windows x64, C++23, .NET 10, and F4SE.

- `native/src/main.cpp` is the F4SE entry point. `native/src/core/` owns the shared
  message and event channels, serializers, and component registry.
- `native/src/modules/` contains game features. Native modules register themselves
  with `ComponentRegistration` and start before the SDK loaders in `native/src/loaders/`.
- `native/lib/commonlibf4/` is an external submodule.
- `sdk/<language>/` owns each SDK and its plugin-loading policy. `sdk/dotnet/F4Forge.slnx`
  contains the managed SDK and API generator. `sdk/dotnet/src/F4Forge.Net/` implements the
  managed API and plugin loader. The build embeds `F4Forge.Net.dll` in `F4Forge.dll`;
  `build/bin/F4Forge.Net.dll` is also available for plugin projects to reference.
- Managed extensions implement `IPlugin` and receive `PluginContext` from
  `F4Forge.Net.Plugins`.
- Keep managed configuration code under `sdk/dotnet/src/F4Forge.Net/Configuration/`.
  Name the subsystem `Configuration` and place its UI adapters in renderer-specific
  subdirectories, such as `Configuration/DearModdingUi/`. `Hosting/` wires
  configuration into startup and plugin lifetimes. Follow the
  [SDK naming standard](docs/naming.md#configuration).
- Native tests live in `native/src/tests/`; managed tests and fixtures live in
  `tests/dotnet/`. Build artifacts belong in ignored `build/`, `bin/`, and `obj/` directories.

## Game-Thread Dispatch — Required

`native/src/modules/threading/` owns game-thread identification and dispatch for
the entire framework. Native modules must use `threading::IsGameThread()` or
`extensions::RequireGameThread()` to check the calling thread, and `threading::Queue()`
or `extensions::Queue()` to defer work to the game thread. Managed plugins must use
`GameThread.RunAsync` for game-thread work unless the SDK operation already
dispatches internally. Pass a synchronous delegate to `GameThread.RunAsync`.

Do not use F4SE `AddTask`, `AddUITask`, or module-local queues as substitutes for
the shared dispatcher. A callback's source does not prove thread affinity.
The dispatcher must verify that the target window belongs to the current
process and the engine's game thread before posting, and verify the receiving
thread before executing work.

Cancel ordinary queued work that has not started at shutdown. Tasks from an
earlier framework generation must never start in a later one. Use
`threading::QueueCleanup()` only for cleanup that can outlive the framework
and retains no channel, SDK, plugin, or managed callback state.

## Extension Rule — User Approval Required

Add new methods and features through new files, self-registering components, and SDK
extension classes. Do not edit completed code merely to add a feature. If existing code
must change because the feature cannot work otherwise, explain exactly why, identify
the affected files, and obtain explicit user approval before editing them. Do not treat
inconvenience as necessity. An explicit user request to rewrite particular code authorizes
that rewrite. This repository is an MVP; backward version compatibility is not a goal.

Never add per-feature interop exports or central method switches. SDK-specific build
rules belong in the root `xmake.lua`; source discovery must remain automatic.

## Plugin Requests and Missing SDK Capabilities

When asked to write a plugin, first check which of its requirements the current
framework already supports. If a required capability is missing, present an
implementation plan before making framework changes. For each gap, identify the
reusable API contract, the owning native and SDK subsystems, the existing mechanisms
to reuse, and how to verify the behavior.

Design each addition as a general-purpose framework capability that other plugins can
use independently. Keep plugin-specific workflows, names, and configuration in the
plugin. Follow the current architecture, naming standards, and query, command, and event
conventions. Apply the extension rule above, including approval for any required edits
to existing code.

## .NET Queries and Commands

Keep read-only `IQuery<TResult>` types in the owning subsystem's `Queries/` directory
and side-effecting `ICommand<TResult>` types in its `Commands/` directory. Keep shared
contracts, execution, and abstract bases in `sdk/dotnet/src/F4Forge.Net/Operations/`.
Follow the [queries and commands guide](docs/operations.md) when adding SDK operations.

Give channel methods stable route names and define typed notification names
through `IGameEvent.EventName`.
Create subsystem facades explicitly with constructors. Use the owning plugin's
scoped channels or `PluginContext` so callbacks and queued work are cleaned up on shutdown.

## Build and Test

Use MSVC with C++23 support, the .NET 10 x64 SDK, and xmake 3.1 or newer.
Run from the repository root:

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

The hosting test starts the real CLR, loads the embedded SDK, and starts a fixture plugin
without a standalone SDK DLL. Managed tests use xUnit and a native transport fixture.
Test Unicode, error boundaries, registration lifetime, startup rollback, nested calls,
event subscription races, and alternate serialization. No numeric coverage threshold
is imposed.

## Installation and Logs

Run `.\scripts\build-archive.ps1` to produce `build/packages/F4Forge-<version>.zip`.
The archive contains only `F4SE/Plugins/F4Forge.dll`. Players need F4SE and the
.NET 10 x64 Runtime. Put managed plugins and their dependencies under `Data/F4ForgeNet/`.

The native `F4Forge.log` is in the game's F4SE log directory. The managed log at
`Data/F4SE/Plugins/F4Forge/Net.log` lists the registered channel methods and public
SDK events by name before plugin discovery.

## Native API Reference

`sdk/dotnet/src/F4Forge.GeneratorApi/` produces the [CommonLibF4 API checklist](docs/api.md)
for manual implementation. It generates Markdown only and runs separately from the
normal build. Mark entries after implementing them; regeneration preserves checked
entries with unchanged signatures.

After configuring the build dependencies, run:

```powershell
dotnet run --project sdk/dotnet/src/F4Forge.GeneratorApi -c Release -- .
dotnet run --project sdk/dotnet/src/F4Forge.GeneratorApi -c Release -- . --self-test
```

## Readability and Ownership

Follow the [SDK naming standard](docs/naming.md) for subsystem facades, domain types,
and infrastructure roles.

Follow `.editorconfig`; use four-space C++/C# indentation, descriptive names, explicit
control flow, and concise comments for invariants. C# types/methods use PascalCase;
private fields use `_camelCase`. Keep warnings as errors. Never let exceptions cross
unmanaged callbacks. Handlers are synchronous: do not block on another thread that
needs the channel. Dispose registrations before releasing callback state.
Use `IDataSerializer` for all wire data, including errors. Keep format-specific parsing
inside serializer implementations. Messages and events share one serializer and dispatch
lane per host; never invoke handlers while holding a registry lock.

## Contributions and Tools

Never create a Git commit without separate, explicit user approval to commit the current
changes. A commit mentioned in a task prompt, plan, checklist, or PR request does not
count as approval. Ask for approval and leave the changes uncommitted until it is granted.

### Git Naming

- Name work branches `<type>/<short-kebab-case-description>`, for example
  `feature/game-settings`, `fix/save-load-race`, or `docs/git-naming`. Use a short
  description in lowercase English with hyphens between words. If an issue number
  helps identify the work, put it before the description: `feature/123-game-settings`.
- Use `feature/` for new functionality and `feature:` for its commits. Spell out
  `feature`; do not use `feat`. Choose other types by intent: `fix`, `docs`,
  `refactor`, `perf`, `test`, `build`, `ci`, or `chore` for general maintenance.
- When approved, make focused commits with a short imperative subject in the form
  `<type>: <summary>`, for example `feature: expose native game settings`. Use an
  optional subsystem scope when it adds context: `fix(settings): validate float ranges`.
  Omit a trailing period. Add a body when the reason or tradeoff is not clear from
  the subject.
- Name release tags `v<version>`, for example `v0.4.2`. The tag must match the .NET
  SDK package version at the tagged commit, and the commit must be on `main`, as
  checked by [CI](.github/workflows/build.yml).

F4Forge uses its own commit type names. The similar
[Conventional Commits](https://www.conventionalcommits.org/en/v1.0.0/) format requires
`feat` for new features, so configure any future commit or changelog tooling to
recognize this repository's `feature` type.

### Pull Requests and Tools

PRs explain behavior, linked issues, tests, and unverified game integration.
Use project skills `cpp-pro` and `dotnet-pinvoke`; consult configured Microsoft Learn
and Context7 MCPs for current C++/.NET documentation. Keep credentials out of the repository.
