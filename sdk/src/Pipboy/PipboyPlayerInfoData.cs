namespace F4Forge.Pipboy;

using F4Forge.Actors;
using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::PipboyPlayerInfoData</c>.</summary>
public sealed class PipboyPlayerInfoData : CommonLibObject
{
    internal PipboyPlayerInfoData(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static PipboyPlayerInfoData? FromHandle(nint address) => address == 0 ? null : new PipboyPlayerInfoData(address);

    /// <summary>Views the same native address as its primary PipboyDataGroup base subobject.</summary>
    public PipboyDataGroup AsPipboyDataGroup() => ShareLifetime(new PipboyDataGroup(Handle));

    /// <summary><c>RE::PipboyPlayerInfoData::DoClearData()</c></summary>
    public void DoClearData() =>
        Bindings.PipboyPlayerInfoData.DoClearData(Handle);

    /// <summary><c>RE::PipboyPlayerInfoData::DoClearSink()</c></summary>
    public void DoClearSink() =>
        Bindings.PipboyPlayerInfoData.DoClearSink(Handle);

    /// <summary><c>RE::PipboyPlayerInfoData::Populate(bool)</c></summary>
    public void Populate(bool arg1) =>
        Bindings.PipboyPlayerInfoData.Populate(Handle, arg1);

    /// <summary><c>RE::PipboyPlayerInfoData::ProcessEvent(const RE::ActorEquipManagerEvent::Event &amp;, RE::BSTEventSource&lt;RE::ActorEquipManagerEvent::Event&gt; *)</c></summary>
    public int ProcessEventOverload7b442a47d73dbede(nint @event, nint source) =>
        Bindings.PipboyPlayerInfoData.ProcessEventOverload7b442a47d73dbede(Handle, @event, source);

    /// <summary><c>RE::PipboyPlayerInfoData::ProcessEvent(const RE::ActorValueEvents::ActorValueChangedEvent &amp;, RE::BSTEventSource&lt;RE::ActorValueEvents::ActorValueChangedEvent&gt; *)</c></summary>
    public int ProcessEventOverloadbbb0048198300fdc(nint @event, nint source) =>
        Bindings.PipboyPlayerInfoData.ProcessEventOverloadbbb0048198300fdc(Handle, @event, source);

    /// <summary><c>RE::PipboyPlayerInfoData::ProcessEvent(const RE::BGSInventoryItemEvent::Event &amp;, RE::BSTEventSource&lt;RE::BGSInventoryItemEvent::Event&gt; *)</c></summary>
    public int ProcessEventOverloadef26a671b9ffdfe4(nint @event, nint source) =>
        Bindings.PipboyPlayerInfoData.ProcessEventOverloadef26a671b9ffdfe4(Handle, @event, source);

    /// <summary><c>RE::PipboyPlayerInfoData::ProcessEvent(const RE::BGSInventoryListEvent::Event &amp;, RE::BSTEventSource&lt;RE::BGSInventoryListEvent::Event&gt; *)</c></summary>
    public int ProcessEventOverloada777951b72800e76(nint @event, nint source) =>
        Bindings.PipboyPlayerInfoData.ProcessEventOverloada777951b72800e76(Handle, @event, source);

    /// <summary><c>RE::PipboyPlayerInfoData::ProcessEvent(const RE::HourPassed::Event &amp;, RE::BSTEventSource&lt;RE::HourPassed::Event&gt; *)</c></summary>
    public int ProcessEventOverloadb3a5a7ddd69a2a16(nint @event, nint source) =>
        Bindings.PipboyPlayerInfoData.ProcessEventOverloadb3a5a7ddd69a2a16(Handle, @event, source);

    /// <summary><c>RE::PipboyPlayerInfoData::ProcessEvent(const RE::LevelIncrease::Event &amp;, RE::BSTEventSource&lt;RE::LevelIncrease::Event&gt; *)</c></summary>
    public int ProcessEventOverloadc8d2db8a300e7346(nint @event, nint source) =>
        Bindings.PipboyPlayerInfoData.ProcessEventOverloadc8d2db8a300e7346(Handle, @event, source);

    /// <summary><c>RE::PipboyPlayerInfoData::ProcessEvent(const RE::PerkPointIncreaseEvent&amp;, RE::BSTEventSource&lt;RE::PerkPointIncreaseEvent&gt; *)</c></summary>
    public int ProcessEvent(PerkPointIncreaseEvent @event, nint source)
    {
        ArgumentNullException.ThrowIfNull(@event);

        return Bindings.PipboyPlayerInfoData.ProcessEventOverloadff5494c45686ed28(Handle, @event.Handle, source);
    }

    /// <summary><c>RE::PipboyPlayerInfoData::ProcessEvent(const RE::PerkValueEvents::PerkEntryUpdatedEvent &amp;, RE::BSTEventSource&lt;RE::PerkValueEvents::PerkEntryUpdatedEvent&gt; *)</c></summary>
    public int ProcessEventOverload1618da7717f16984(nint @event, nint source) =>
        Bindings.PipboyPlayerInfoData.ProcessEventOverload1618da7717f16984(Handle, @event, source);

    /// <summary><c>RE::PipboyPlayerInfoData::ProcessEvent(const RE::PlayerActiveEffectChanged::Event &amp;, RE::BSTEventSource&lt;RE::PlayerActiveEffectChanged::Event&gt; *)</c></summary>
    public int ProcessEventOverload76d9cf4939a07d5e(nint @event, nint source) =>
        Bindings.PipboyPlayerInfoData.ProcessEventOverload76d9cf4939a07d5e(Handle, @event, source);

    /// <summary><c>RE::PipboyPlayerInfoData::ProcessEvent(const RE::PlayerCharacterQuestEvent::Event &amp;, RE::BSTEventSource&lt;RE::PlayerCharacterQuestEvent::Event&gt; *)</c></summary>
    public int ProcessEventOverloadbe488a56dcfa37f2(nint @event, nint source) =>
        Bindings.PipboyPlayerInfoData.ProcessEventOverloadbe488a56dcfa37f2(Handle, @event, source);

    /// <summary><c>RE::PipboyPlayerInfoData::ProcessEvent(const RE::PlayerDifficultySettingChanged::Event &amp;, RE::BSTEventSource&lt;RE::PlayerDifficultySettingChanged::Event&gt; *)</c></summary>
    public int ProcessEventOverload16ea1fbdc062666e(nint @event, nint source) =>
        Bindings.PipboyPlayerInfoData.ProcessEventOverload16ea1fbdc062666e(Handle, @event, source);

    /// <summary><c>RE::PipboyPlayerInfoData::ProcessEvent(const RE::PlayerUpdateEvent&amp;, RE::BSTEventSource&lt;RE::PlayerUpdateEvent&gt; *)</c></summary>
    public int ProcessEventOverload781f739b02e511c8(nint @event, nint source) =>
        Bindings.PipboyPlayerInfoData.ProcessEventOverload781f739b02e511c8(Handle, @event, source);

    /// <summary><c>RE::PipboyPlayerInfoData::ProcessEvent(const RE::SPECIALMenuEvent::NameChangedEvent &amp;, RE::BSTEventSource&lt;RE::SPECIALMenuEvent::NameChangedEvent&gt; *)</c></summary>
    public int ProcessEventOverloade82ebb06ddc195c(nint @event, nint source) =>
        Bindings.PipboyPlayerInfoData.ProcessEventOverloade82ebb06ddc195c(Handle, @event, source);

    /// <summary><c>RE::PipboyPlayerInfoData::UpdateCarryWeightData()</c></summary>
    public void UpdateCarryWeightData() =>
        Bindings.PipboyPlayerInfoData.UpdateCarryWeightData(Handle);
}
