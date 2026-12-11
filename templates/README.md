# F4Forge C# plugin template

Install the .NET 10 x64 SDK, then run in PowerShell:

```powershell
dotnet new install F4Forge.Templates
dotnet new f4forge-plugin -n MyPlugin
Set-Location MyPlugin
.\build-archive.ps1
```

If you already installed the template, run `dotnet new update` to update it.
This does not modify existing generated projects. Add your plugin code to `Plugin.cs`.
The generated project references the SDK for the release that published the template.
Use `--sdkVersion` with `dotnet new f4forge-plugin` to target a different compatible SDK.

The script writes `dist/MyPlugin-1.0.0.zip`. Install it with a mod manager or
extract it into Fallout 4's `Data` directory. The ZIP contains only
`F4ForgeNet/MyPlugin/MyPlugin.dll`. The game still needs F4SE, the matching
F4Forge host, and the .NET 10 x64 Runtime.

The archive script is for a single managed plugin DLL. The host provides
`F4Forge.Net.dll`; it must not be copied into the archive. If you add dependencies
that require separate runtime files, the script stops rather than shipping a broken ZIP.
