namespace F4Forge.Actors;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::PerkPointIncreaseEvent</c>.</summary>
public sealed class PerkPointIncreaseEvent : CommonLibObject
{
    internal PerkPointIncreaseEvent(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static PerkPointIncreaseEvent? FromHandle(nint address) => address == 0 ? null : new PerkPointIncreaseEvent(address);

    /// <summary><c>RE::PerkPointIncreaseEvent::GetEventSource()</c></summary>
    public static nint GetEventSource() =>
        Bindings.PerkPointIncreaseEvent.GetEventSource();

    /// <summary><c>RE::PerkPointIncreaseEvent::PerkPointIncreaseEvent(unsigned char)</c></summary>
    public static OwnedValue<PerkPointIncreaseEvent> Create(byte perkCount)
    {
        var result = Bindings.PerkPointIncreaseEvent.CreateOverloadeb0740492ce95cb8(perkCount);
        return OwnedValue<PerkPointIncreaseEvent>.Create(result, static address => new PerkPointIncreaseEvent(address));
    }
}
