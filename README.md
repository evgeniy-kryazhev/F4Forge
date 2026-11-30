# F4Forge

F4Forge lets you write Fallout 4 plugins in C# on Windows x64. The Fallout 4 Script Extender (F4SE) loads the native host, and the .NET 10 SDK exposes game objects and events through CommonLibF4.

## Create a plugin

With the .NET 10 SDK installed, run:

```powershell
dotnet new install F4Forge.Templates
dotnet new f4forge-plugin -n MyPlugin
dotnet build MyPlugin -c Release
```

Add your code to `MyPlugin/Plugin.cs`. The template logs a message at startup and another when a saved game loads. See the [template guide](templates/README.md) for setup details.

## Run it in Fallout 4

1. Install the native host that matches your SDK version at `Data/F4SE/Plugins/F4Forge.dll`. To build it from this repository, run `xmake build F4Forge` and use `build/dist/F4Forge.dll`.
2. Copy `MyPlugin/dist/MyPlugin.dll` to `Data/F4Forge/MyPlugin/`.
3. Launch Fallout 4 through F4SE. Check `Data/F4SE/Plugins/F4Forge/Net.log` for your plugin's startup message.
