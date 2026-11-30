namespace F4Forge.Pipboy;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::PipboyStatsData</c>.</summary>
public sealed class PipboyStatsData : CommonLibObject
{
    internal PipboyStatsData(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static PipboyStatsData? FromHandle(nint address) => address == 0 ? null : new PipboyStatsData(address);

    /// <summary>Views the same native address as its primary PipboyDataGroup base subobject.</summary>
    public PipboyDataGroup AsPipboyDataGroup() => ShareLifetime(new PipboyDataGroup(Handle));

    /// <summary><c>RE::PipboyStatsData::DoClearData()</c></summary>
    public void DoClearData() =>
        Bindings.PipboyStatsData.DoClearData(Handle);

    /// <summary><c>RE::PipboyStatsData::DoClearSink()</c></summary>
    public void DoClearSink() =>
        Bindings.PipboyStatsData.DoClearSink(Handle);

    /// <summary><c>RE::PipboyStatsData::Populate(bool)</c></summary>
    public void Populate(bool arg1) =>
        Bindings.PipboyStatsData.Populate(Handle, arg1);

    /// <summary><c>RE::PipboyStatsData::ProcessEvent(const RE::ActorItemEquipped::Event &amp;, RE::BSTEventSource&lt;RE::ActorItemEquipped::Event&gt; *)</c></summary>
    public int ProcessEventOverload21c8da364300f834(nint @event, nint source) =>
        Bindings.PipboyStatsData.ProcessEventOverload6f553fbde5989f82(Handle, @event, source);

    /// <summary><c>RE::PipboyStatsData::ProcessEvent(const RE::ActorValueEvents::ActorValueChangedEvent &amp;, RE::BSTEventSource&lt;RE::ActorValueEvents::ActorValueChangedEvent&gt; *)</c></summary>
    public int ProcessEventOverload7c67db7979c62dec(nint @event, nint source) =>
        Bindings.PipboyStatsData.ProcessEventOverloade296740505a47fe2(Handle, @event, source);

    /// <summary><c>RE::PipboyStatsData::ProcessEvent(const RE::BGSInventoryItemEvent::Event &amp;, RE::BSTEventSource&lt;RE::BGSInventoryItemEvent::Event&gt; *)</c></summary>
    public int ProcessEventOverload9846d400022e74b4(nint @event, nint source) =>
        Bindings.PipboyStatsData.ProcessEventOverload2103198e5a821a06(Handle, @event, source);

    /// <summary><c>RE::PipboyStatsData::ProcessEvent(const RE::BGSInventoryListEvent::Event &amp;, RE::BSTEventSource&lt;RE::BGSInventoryListEvent::Event&gt; *)</c></summary>
    public int ProcessEventOverloadd49614c363cf33c6(nint @event, nint source) =>
        Bindings.PipboyStatsData.ProcessEventOverload209d1932a6302bf2(Handle, @event, source);

    /// <summary><c>RE::PipboyStatsData::ProcessEvent(const RE::ConditionBoyEvent&amp;, RE::BSTEventSource&lt;RE::ConditionBoyEvent&gt; *)</c></summary>
    public int ProcessEventOverloadfa355e3ad9ae07b2(nint @event, nint source) =>
        Bindings.PipboyStatsData.ProcessEventOverload29d1e5f4f4412dfc(Handle, @event, source);

    /// <summary><c>RE::PipboyStatsData::ProcessEvent(const RE::PlayerActiveEffectChanged::Event &amp;, RE::BSTEventSource&lt;RE::PlayerActiveEffectChanged::Event&gt; *)</c></summary>
    public int ProcessEventOverload76054c7fa9a306ae(nint @event, nint source) =>
        Bindings.PipboyStatsData.ProcessEventOverloadb8a8430c5dc9da66(Handle, @event, source);
}
