namespace F4Forge.Runtime;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSTGlobalEvent::KillSDMEventSource</c>.</summary>
public sealed class BSTGlobalEventKillSDMEventSource : CommonLibObject
{
    internal BSTGlobalEventKillSDMEventSource(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSTGlobalEventKillSDMEventSource? FromHandle(nint address) => address == 0 ? null : new BSTGlobalEventKillSDMEventSource(address);

    /// <summary>Enables SDK notifications from this live source. Call on its notifying thread.</summary>
    public void ObserveBSTGlobalEventKillSDMEvent() =>
        Events.BSTGlobalEventKillSDMEvent.ObserveBSTGlobalEventKillSDMEventSource(Handle);
}
