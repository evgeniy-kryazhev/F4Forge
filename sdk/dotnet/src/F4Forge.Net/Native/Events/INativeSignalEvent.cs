using F4Forge.Net.Events;

namespace F4Forge.Net.Native.Events;

/// <summary>A generated native signal that must be activated on the game thread before delivery.</summary>
public interface INativeSignalEvent : IGameEvent
{
    /// <summary>The existing message-channel route that activates the native source.</summary>
    static abstract string ActivationMethod { get; }
}
