# SDK Naming Standard

Names describe a type's domain or responsibility. Apply the rules below to new SDK
APIs and use the facade table as a reference for existing subsystems.

## Handwritten Subsystem Facades

Handwritten facades for game subsystems use `Game<DomainName>`, such as
`GameConsole`, `GamePapyrus`, and `GameThread`. Choose a domain noun that describes
the subsystem. Do not append `Service`, `Client`, or `Manager` to these facade
names. The rule does not require every SDK type to start with `Game`.

## Domain Types and Infrastructure

Game entities and values retain descriptive domain names such as `Actor`, `Form`,
and `PapyrusObject`. They do not receive a `Game` prefix merely because they are
part of the SDK.

Infrastructure types use their concrete responsibility, such as `Channel`,
`Serializer`, `Scheduler`, or `Loader`. Role names are appropriate when they explain
what the type does. In particular, the scheduling implementation must have a name
distinct from the public `GameThread` subsystem facade. The existing
`GameThreadScheduler` is that separate implementation, not a subsystem facade.

## Configuration

Use `Configuration` for the subsystem and for types representing the framework
configuration or its UI, such as `FrameworkConfiguration`, `ConfigurationMenu`,
and `ConfigurationPage`. Use `Config` for established configuration primitives
and their implementations, such as `ConfigStore` and `ConfigEntry`. A setting is
an individual value, as in `SettingChanged`. External route names and menu
labels follow their own contracts.

Place managed configuration code under `sdk/dotnet/src/F4Forge.Net/Configuration/`.
Keep UI adapters in renderer-specific subdirectories such as
`Configuration/DearModdingUi/`. `Hosting/` connects configuration to startup and
plugin lifetimes; the configuration subsystem owns persistence, field mapping,
and applying changes.

## Casing and Files

Every type implementing `IGameEvent` ends with `Event`, for example `SaveLoadedEvent`,
`ActorDiedEvent`, or `KeyDownEvent`. This includes private implementation types,
test fixtures, and custom event contracts in examples. Source files for standalone
event types use the same name, such as `SaveLoadedEvent.cs`. Renaming a managed event
type does not change its stable `EventName` or serialized payload.

- Types and methods use `PascalCase`.
- Interfaces use `I` followed by a descriptive contract name.
- Private fields use `_camelCase`.
- Source files match their type names.

## Subsystem Facade Names

Import the listed namespace and create the facade using its constructor.

| Facade | Namespace |
| --- | --- |
| `GameConsole` | `F4Forge.Net.Console` |
| `GameDiagnostics` | `F4Forge.Net.Diagnostics` |
| `GameObjects` | `F4Forge.Net.Objects` |
| `GameInterception` | `F4Forge.Net.Interception` |
| `GamePapyrus` | `F4Forge.Net.Papyrus` |
| `GameSaveData` | `F4Forge.Net.Saves` |
| `GameThread` | `F4Forge.Net.Threading` |

For example, create the console and Papyrus facades using the plugin context:

```csharp
using F4Forge.Net.Console;
using F4Forge.Net.Papyrus;

var console = new GameConsole(context.Messages);
var papyrus = new GamePapyrus(context);
```

Facade names do not affect native channel routes or runtime lifetime rules.
