namespace F4Forge.World;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BGSPickLockEvent</c>.</summary>
public sealed class BGSPickLockEvent : CommonLibObject
{
    internal BGSPickLockEvent(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSPickLockEvent? FromHandle(nint address) => address == 0 ? null : new BGSPickLockEvent(address);

    /// <summary><c>RE::BGSPickLockEvent::BGSPickLockEvent(RE::TESObjectREFR*, RE::TESObjectREFR*, bool)</c></summary>
    public static OwnedValue<BGSPickLockEvent> Create(TESObjectREFR? actor, TESObjectREFR? lockRef, bool isCrime)
    {
        var result = Bindings.BGSPickLockEvent.Create(actor?.Handle ?? 0, lockRef?.Handle ?? 0, isCrime);
        return OwnedValue<BGSPickLockEvent>.Create(result, static address => new BGSPickLockEvent(address));
    }

    /// <summary><c>RE::BGSPickLockEvent::EVENT_INDEX()</c></summary>
    public static uint EVENTINDEX() =>
        Bindings.BGSPickLockEvent.EVENTINDEX();
}
