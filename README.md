# F4Forge

F4Forge lets you write Fallout 4 plugins in C# on Windows x64. The Fallout 4 Script Extender (F4SE) loads the native host, and the .NET 10 SDK exposes game objects and events through CommonLibF4.

## Architecture

Dependencies run in one direction: `SDK → bridge → CommonLibF4`. The bridge is an independent, low-level API for invoking native operations and receiving events and callbacks. Its contract is defined by the native APIs it exposes and is independent of the SDK.

The C# SDK builds on that contract to provide game objects, descriptive method names, and typed event helpers. For example, the SDK can rename a method or add a convenience overload while continuing to use the same bridge route.

## Create a plugin

With the .NET 10 SDK installed, run:

```powershell
dotnet new install F4Forge.Templates
dotnet new f4forge-plugin -n MyPlugin
dotnet build MyPlugin -c Release
```

Add your code to `MyPlugin/Plugin.cs`. The template logs a message at startup and another when a saved game loads. See the [template guide](templates/README.md) for setup details.

The SDK includes [PrismaUI F4 views and JavaScript actions](sdk/F4Forge.Common/Integrations/PrismaUI/README.md) for hosts that register the PrismaUI bridge routes.

## Run it in Fallout 4

1. Install the native host that matches your SDK version at `Data/F4SE/Plugins/F4Forge.dll`. To build it from this repository, run `xmake build F4Forge` and use `build/dist/F4Forge.dll`.
2. Copy `MyPlugin/dist/MyPlugin.dll` to `Data/F4Forge/MyPlugin/`.
3. Launch Fallout 4 through F4SE. Check `Data/F4SE/Plugins/F4Forge/Net.log` for your plugin's startup message.
