# PrismaUI F4 in F4Forge.Common

Use `PrismaView` from the F4Forge SDK to show a local HTML page, send it text or JSON, and handle named JavaScript actions on the game thread. Install the page under `Data/PrismaUI_F4/views/MyPlugin/index.html`.

The game needs PrismaUI F4 and an F4Forge host with the matching CppAst routes registered. The current stock host lacks those routes. `TryOpen` returns false when the host lacks PrismaUI support or the provider is unavailable.

```csharp
using F4Forge.Game;
using F4Forge.Integrations.PrismaUI;
using F4Forge.Plugins;

public sealed class Plugin : IPlugin
{
    private PrismaView? _panel;

    public void Start(PluginContext context)
    {
        GameEvents.OnGameLoaded += (_, _) =>
        {
            _panel?.Dispose();
            PrismaView.TryOpen("MyPlugin/index.html", out _panel, panel =>
            {
                panel.Call("setStatus", "Connected");
                if (panel.BindAction("closePanel", panel.Hide))
                {
                    panel.Focus();
                }
            });
        };
    }

    public void Stop()
    {
        _panel?.Dispose();
        _panel = null;
    }
}
```

```html
<p id="status">Loading…</p>
<button id="close">Close</button>
<script>
    window.setStatus = text => { document.getElementById("status").textContent = text; };
    document.getElementById("close").onclick = () => window.closePanel();
</script>
```

`BindAction` delivers a notification without a payload. The generated event exposes the JavaScript argument as a borrowed native address. The managed SDK needs a bridge event carrying copied text to support incoming string or JSON payloads. `Call` accepts a string in the opposite direction.

## Build

Build from the repository root with the Visual Studio C++ tools and Windows SDK installed.

```powershell
dotnet build sdk/F4Forge.Common -c Release
```

The first build downloads the pinned PrismaUI 2.1.0 API header into `obj`, checks its SHA-256, and generates C# bindings with the existing CppAst CLI. To use a previously generated `model.cs` from that header, pass its absolute path.

```powershell
dotnet build sdk/F4Forge.Common -c Release "-p:PrismaBindingsFile=$PWD/build/prisma-probe/field-calls/model.cs"
```
