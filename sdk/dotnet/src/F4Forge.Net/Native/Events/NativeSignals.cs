using F4Forge.Net.Plugins;

namespace F4Forge.Net.Native.Events;

/// <summary>Opt-in activation of automatically discovered native signal sources.</summary>
public static class NativeSignals
{
    /// <summary>Attaches a native source on the game thread. Subscribe through the normal plugin context.</summary>
    /// <typeparam name="TEvent">The generated native signal contract.</typeparam>
    /// <param name="context">The owning plugin context.</param>
    /// <returns>Whether the source was attached.</returns>
    public static bool Enable<TEvent>(PluginContext context) where TEvent : INativeSignalEvent
    {
        ArgumentNullException.ThrowIfNull(context);
        return context.Messages.Call<bool>(TEvent.ActivationMethod, null);
    }
}
