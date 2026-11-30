# F4Forge C# plugin template

Install the .NET 10 x64 SDK. Once the template package is available on NuGet, run these commands in PowerShell to install it and create a plugin.

```powershell
dotnet new install F4Forge.Templates
dotnet new f4forge-plugin -n MyPlugin
```

To install the template from source, run `dotnet new install .\templates\F4Forge.Plugin` from the repository root.

Replace `MyPlugin` with your plugin name. The entry point is in `Plugin.cs`. F4Forge calls `Start` when it starts the plugin. The sample handler logs a message when the game raises `GameEvents.OnGameLoaded`.

Build the plugin with `dotnet build .\MyPlugin -c Release`. If your NuGet sources do not have the required version of `F4Forge`, check out the matching version of the repository and run the following commands from its root. Replace `.\MyPlugin` with the path to your plugin project if it is in a different directory.

```powershell
xmake build F4Forge.SDK
dotnet pack .\sdk\F4Forge.Common\F4Forge.Common.csproj -c Release --no-build -o .\build\packages
dotnet build .\MyPlugin -c Release --source .\build\packages
```

Install the native F4Forge host version that matches the `F4Forge` package in your plugin project. Place the host DLL at `Data/F4SE/Plugins/F4Forge.dll` and copy `MyPlugin/dist/MyPlugin.dll` to `Data/F4Forge/MyPlugin/`.

Launch Fallout 4 through F4SE and open `Data/F4SE/Plugins/F4Forge/Net.log`. Look for `[INFO] [MyPlugin] Plugin started.` at startup and `[INFO] [MyPlugin] Game loaded.` after loading a save.
