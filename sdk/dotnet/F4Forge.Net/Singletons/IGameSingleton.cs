using F4Forge.Net.Plugins;

namespace F4Forge.Net.Singletons;

/// <summary>A subsystem facade owned by a plugin context.</summary>
/// <typeparam name="TSelf">The facade type.</typeparam>
public interface IGameSingleton<out TSelf> where TSelf : class, IGameSingleton<TSelf>
{
    /// <summary>Creates a facade for the owning plugin context.</summary>
    /// <param name="context">The owning plugin context.</param>
    /// <returns>The context-owned facade.</returns>
    static abstract TSelf Create(PluginContext context);
}
