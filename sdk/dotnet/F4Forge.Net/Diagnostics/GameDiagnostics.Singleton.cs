using F4Forge.Net.Plugins;
using F4Forge.Net.Singletons;

namespace F4Forge.Net.Diagnostics;

public sealed partial class GameDiagnostics : IGameSingleton<GameDiagnostics>
{
    static GameDiagnostics IGameSingleton<GameDiagnostics>.Create(PluginContext context)
    {
        return new GameDiagnostics(context.PluginId, context.Messages);
    }
}
