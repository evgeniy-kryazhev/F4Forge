namespace F4Forge.Actors;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BGSChargenUtils</c>.</summary>
public sealed class BGSChargenUtils : CommonLibObject
{
    internal BGSChargenUtils(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSChargenUtils? FromHandle(nint address) => address == 0 ? null : new BGSChargenUtils(address);

    /// <summary>Enables SDK notifications from this live source. Call on its notifying thread.</summary>
    public void ObserveCharGenCharacterUpdateEvent() =>
        Events.CharGenCharacterUpdateEvent.ObserveBGSChargenUtils(Handle);
}
