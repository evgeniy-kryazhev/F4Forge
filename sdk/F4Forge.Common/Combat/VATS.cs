namespace F4Forge.Combat;

using F4Forge.Actors;
using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::VATS</c>.</summary>
public sealed class VATS : CommonLibObject
{
    internal VATS(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static VATS? FromHandle(nint address) => address == 0 ? null : new VATS(address);

    /// <summary><c>RE::VATS::GetSingleton()</c></summary>
    public static VATS? GetSingleton()
    {
        var result = Bindings.VATS.GetSingleton();
        return VATS.FromHandle(result);
    }

    /// <summary><c>RE::VATS::ProcessEvent(const RE::ProjectileBeginUpdateEvent&amp;, RE::BSTEventSource&lt;RE::ProjectileBeginUpdateEvent&gt; *)</c></summary>
    public int ProcessEventOverloadbaeeb8562c500f18(nint @event, nint source) =>
        Bindings.VATS.ProcessEventOverload8f0aa99cc3353ee(Handle, @event, source);

    /// <summary><c>RE::VATS::ProcessEvent(const RE::TESDeathEvent&amp;, RE::BSTEventSource&lt;RE::TESDeathEvent&gt; *)</c></summary>
    public int ProcessEvent(TESDeathEvent @event, nint source)
    {
        ArgumentNullException.ThrowIfNull(@event);

        return Bindings.VATS.ProcessEventOverloadfbef3f0b34fffafa(Handle, @event.Handle, source);
    }

    /// <summary><c>RE::VATS::ProcessEvent(const RE::TESHitEvent&amp;, RE::BSTEventSource&lt;RE::TESHitEvent&gt; *)</c></summary>
    public int ProcessEventOverload48812475fc57b22(TESHitEvent @event, nint source)
    {
        ArgumentNullException.ThrowIfNull(@event);

        return Bindings.VATS.ProcessEventOverload7fb7cf878555d4cc(Handle, @event.Handle, source);
    }

    /// <summary><c>RE::VATS::ProcessEvent(const RE::WeaponFiredEvent&amp;, RE::BSTEventSource&lt;RE::WeaponFiredEvent&gt; *)</c></summary>
    public int ProcessEventOverload90c90d48dcbc79c8(nint @event, nint source) =>
        Bindings.VATS.ProcessEventOverload5d67a2d07f83067e(Handle, @event, source);
}
