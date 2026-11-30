namespace F4Forge.Actors;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::MiddleHighProcessData</c>.</summary>
public sealed class MiddleHighProcessData : CommonLibObject
{
    internal MiddleHighProcessData(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static MiddleHighProcessData? FromHandle(nint address) => address == 0 ? null : new MiddleHighProcessData(address);

    /// <summary>Enables SDK notifications from this live source. Call on its notifying thread.</summary>
    public void ObserveActorInventoryEvent() =>
        Events.ActorInventoryEvent.ObserveMiddleHighProcessDataInventoryEventSource(Handle);
}
