<p align="center">
<picture>
    <source media="(prefers-color-scheme: dark)" srcset="assets/f4forge-logo.svg">
    <source media="(prefers-color-scheme: light)" srcset="assets/f4forge-logo-light.svg">
    <img src="assets/f4forge-logo-light.svg" alt="F4Forge" width="300">
  </picture>
</p>

<h3 align="center">C# modding framework for Fallout 4</h3>

<p align="center">
    <a href="https://dotnet.microsoft.com/"><img src="https://img.shields.io/badge/.NET-10-512BD4?style=flat-square&logo=dotnet" alt=".NET 10"></a>
    <img src="https://img.shields.io/badge/platform-Windows%20x64-444444?style=flat-square" alt="Windows x64">
    <a href="LICENSE"><img src="https://img.shields.io/badge/license-MIT-FF9800?style=flat-square" alt="MIT License"></a>
    <img src="https://img.shields.io/badge/status-experimental-FF9800?style=flat-square" alt="Experimental">
  </p>

<p align="center">
    <a href="https://www.nexusmods.com/fallout4/mods/110330"><b>Nexus Mods</b></a> ·
    <a href="https://github.com/evgeniy-kryazhev/F4Forge/releases"><b>Releases</b></a> ·
    <a href="#documentation"><b>Documentation</b></a> ·
    <a href="https://github.com/evgeniy-kryazhev/F4Forge/issues"><b>Issues</b></a>
  </p>

---

F4Forge is an open-source framework built on F4SE that lets developers create Fallout 4 plugins in C# without writing native C++ code for every plugin.

> [!IMPORTANT]
> F4Forge is in early development. The API is experimental, game API coverage is incomplete, and breaking changes are expected.

## Features

- Managed plugin loading, lifecycle and opt-in [hot reload](docs/hot-reload.md)
- Typed game objects, queries, commands and events
- Dynamic Papyrus bridge and native callback registration
- Console interception, input, Scaleform and optional PrismaUI_F4 integration
- Game-thread scheduling, shared messaging and diagnostics

## Getting started

Install [F4SE](https://f4se.silverlock.org/) and the [.NET 10 x64 Runtime](https://dotnet.microsoft.com/download/dotnet/10.0). Download F4Forge from [Nexus Mods](https://www.nexusmods.com/fallout4/mods/110330) or build it from source.

Place `F4Forge.dll` in `Data/F4SE/Plugins/` and managed plugins in `Data/F4ForgeNet/`. Only install plugins you trust.

To create a plugin, reference `F4Forge.Net.dll`, target .NET 10 and implement `IPlugin`:

```csharp
using F4Forge.Net.Plugins;

public sealed class MyPlugin : IPlugin
{
    public Task StartAsync(PluginContext context, CancellationToken cancellationToken)
    {
        context.Messages.Register<object?, string>("myplugin.title", _ => "My plugin");
        return Task.CompletedTask;
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;
}
```

See the [host and development guide](docs/host.md) for plugin discovery, upgrades, builds and tests.

## Configuration

Every managed plugin gets a `ConfigStore` through `context.Config`. Bind typed settings in `StartAsync`:

```csharp
using F4Forge.Configuration;

var config = context.Config;
var enabled = config.Bind("General", "Enabled", true, "Enable the plugin");
var damage = config.Bind("Gameplay", "DamageMultiplier", 1.5f,
    new ConfigDescription("Player damage multiplier", new AcceptableValueRange<float>(0.1f, 10f)));

damage.Value = 2f; // Saves by default. Set SaveOnConfigSet to false to use config.Save() explicitly.
```

Editable UTF-8 files live in `Data/F4ForgeNet/Config/`. The filename reflects the original DLL's path
relative to `Data/F4ForgeNet/`, so it is stable across DLL reloads and shadow copies. Keep the DLL
in the same location to retain its settings.

CFG edits reload automatically, even when DLL hot reload is off. Invalid edits leave the last valid
settings in effect; details go to `Net.log`. `SettingChanged` runs on the caller's thread or the
reload worker. Use `GameThread.RunAsync` for game operations from a handler.

## Documentation

| Guide | Topics |
| :--- | :--- |
| [Host & development](docs/host.md) | Architecture, build, testing and transport |
| [SDK operations](docs/operations.md) · [Foundations](docs/foundations.md) | Queries, commands, game objects and diagnostics |
| [Async lifecycle](docs/async-lifecycle.md) | Events, threading and cleanup |
| [Papyrus](docs/papyrus.md) · [UI extensions](docs/ui-extensions.md) | Script calls and user interfaces |
| [API reference](docs/api.md) | CommonLibF4 implementation checklist |

## Contributing

I hope to bring F4Forge to a stable release and make it a useful tool for the Fallout 4 modding community. Any advice, feedback or contributions are welcome.

See [AGENTS.md](AGENTS.md) and the [SDK naming conventions](docs/naming.md) before contributing.

F4Forge is licensed under the [MIT License](LICENSE).
