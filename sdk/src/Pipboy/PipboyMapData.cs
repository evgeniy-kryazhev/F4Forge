namespace F4Forge.Pipboy;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Handles;
using F4Forge.World;

/// <summary>Typed view of <c>RE::PipboyMapData</c>.</summary>
public sealed class PipboyMapData : CommonLibObject
{
    internal PipboyMapData(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static PipboyMapData? FromHandle(nint address) => address == 0 ? null : new PipboyMapData(address);

    /// <summary>Views the same native address as its primary PipboyDataGroup base subobject.</summary>
    public PipboyDataGroup AsPipboyDataGroup() => ShareLifetime(new PipboyDataGroup(Handle));

    /// <summary><c>RE::PipboyMapData::DoClearData()</c></summary>
    public void DoClearData() =>
        Bindings.PipboyMapData.DoClearData(Handle);

    /// <summary><c>RE::PipboyMapData::DoClearSink()</c></summary>
    public void DoClearSink() =>
        Bindings.PipboyMapData.DoClearSink(Handle);

    /// <summary><c>RE::PipboyMapData::GetTravelLocationRefr(RE::BSPointerHandle&lt;RE::TESObjectREFR, RE::BSUntypedPointerHandle&lt;&gt;&gt; *, unsigned int)</c></summary>
    public OwnedValue<WorldReferenceHandle> GetTravelLocationRefr(
        WorldReferenceHandle? result,
        uint markerId)
    {
        var nativeResult = Bindings.PipboyMapData.GetTravelLocationRefr(Handle, result?.Handle ?? 0, markerId);
        return OwnedValue<WorldReferenceHandle>.Create(nativeResult, static address => new WorldReferenceHandle(address));
    }

    /// <summary><c>RE::PipboyMapData::Populate(bool)</c></summary>
    public void Populate(bool arg1) =>
        Bindings.PipboyMapData.Populate(Handle, arg1);

    /// <summary><c>RE::PipboyMapData::ProcessEvent(const RE::ActorValueEvents::ActorValueChangedEvent &amp;, RE::BSTEventSource&lt;RE::ActorValueEvents::ActorValueChangedEvent&gt; *)</c></summary>
    public int ProcessEventOverload5b523775468eff9d(nint @event, nint source) =>
        Bindings.PipboyMapData.ProcessEventOverload5b523775468eff9d(Handle, @event, source);

    /// <summary><c>RE::PipboyMapData::ProcessEvent(const RE::BGSActorCellEvent&amp;, RE::BSTEventSource&lt;RE::BGSActorCellEvent&gt; *)</c></summary>
    public int ProcessEventOverload245a45a49c80f791(nint @event, nint source) =>
        Bindings.PipboyMapData.ProcessEventOverload245a45a49c80f791(Handle, @event, source);

    /// <summary><c>RE::PipboyMapData::ProcessEvent(const RE::CustomMarkerUpdate::Event &amp;, RE::BSTEventSource&lt;RE::CustomMarkerUpdate::Event&gt; *)</c></summary>
    public int ProcessEventOverload488ccaed416eeaf(nint @event, nint source) =>
        Bindings.PipboyMapData.ProcessEventOverload488ccaed416eeaf(Handle, @event, source);

    /// <summary><c>RE::PipboyMapData::ProcessEvent(const RE::LocalMapCameraUpdate::Event &amp;, RE::BSTEventSource&lt;RE::LocalMapCameraUpdate::Event&gt; *)</c></summary>
    public int ProcessEventOverload7d00b7110fb0a62f(nint @event, nint source) =>
        Bindings.PipboyMapData.ProcessEventOverload7d00b7110fb0a62f(Handle, @event, source);

    /// <summary><c>RE::PipboyMapData::ProcessEvent(const RE::LocationMarkerArrayUpdate::Event &amp;, RE::BSTEventSource&lt;RE::LocationMarkerArrayUpdate::Event&gt; *)</c></summary>
    public int ProcessEventOverload2644e03e4a9e1fed(nint @event, nint source) =>
        Bindings.PipboyMapData.ProcessEventOverload2644e03e4a9e1fed(Handle, @event, source);

    /// <summary><c>RE::PipboyMapData::ProcessEvent(const RE::PlayerCharacterQuestEvent::Event &amp;, RE::BSTEventSource&lt;RE::PlayerCharacterQuestEvent::Event&gt; *)</c></summary>
    public int ProcessEventOverload5a2e13e3436f180f(nint @event, nint source) =>
        Bindings.PipboyMapData.ProcessEventOverload5a2e13e3436f180f(Handle, @event, source);

    /// <summary><c>RE::PipboyMapData::ProcessEvent(const RE::PlayerUpdateEvent&amp;, RE::BSTEventSource&lt;RE::PlayerUpdateEvent&gt; *)</c></summary>
    public int ProcessEventOverloadf88c754f54c98187(nint @event, nint source) =>
        Bindings.PipboyMapData.ProcessEventOverloadf88c754f54c98187(Handle, @event, source);

    /// <summary><c>RE::PipboyMapData::ProcessEvent(const RE::TESLocationClearedEvent&amp;, RE::BSTEventSource&lt;RE::TESLocationClearedEvent&gt; *)</c></summary>
    public int ProcessEvent(TESLocationClearedEvent @event, nint source)
    {
        ArgumentNullException.ThrowIfNull(@event);

        return Bindings.PipboyMapData.ProcessEventOverloadf5d211a82e1217e9(Handle, @event.Handle, source);
    }

    /// <summary><c>RE::PipboyMapData::ProcessEvent(const RE::TESQuestEvent::Event &amp;, RE::BSTEventSource&lt;RE::TESQuestEvent::Event&gt; *)</c></summary>
    public int ProcessEventOverload39fe72ece21c1def(nint @event, nint source) =>
        Bindings.PipboyMapData.ProcessEventOverload39fe72ece21c1def(Handle, @event, source);

    /// <summary><c>RE::PipboyMapData::ProcessEvent(const RE::TravelMarkerStateChange::Event &amp;, RE::BSTEventSource&lt;RE::TravelMarkerStateChange::Event&gt; *)</c></summary>
    public int ProcessEventOverload61327f04e49f9069(nint @event, nint source) =>
        Bindings.PipboyMapData.ProcessEventOverload61327f04e49f9069(Handle, @event, source);
}
