namespace F4Forge.Pipboy;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::PipboyStatusData</c>.</summary>
public sealed class PipboyStatusData : CommonLibObject
{
    internal PipboyStatusData(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static PipboyStatusData? FromHandle(nint address) => address == 0 ? null : new PipboyStatusData(address);

    /// <summary>Views the same native address as its primary PipboyDataGroup base subobject.</summary>
    public PipboyDataGroup AsPipboyDataGroup() => ShareLifetime(new PipboyDataGroup(Handle));

    /// <summary><c>RE::PipboyStatusData::DoClearData()</c></summary>
    public void DoClearData() =>
        Bindings.PipboyStatusData.DoClearData(Handle);

    /// <summary><c>RE::PipboyStatusData::DoClearSink()</c></summary>
    public void DoClearSink() =>
        Bindings.PipboyStatusData.DoClearSink(Handle);

    /// <summary><c>RE::PipboyStatusData::Populate(bool)</c></summary>
    public void Populate(bool arg1) =>
        Bindings.PipboyStatusData.Populate(Handle, arg1);

    /// <summary><c>RE::PipboyStatusData::ProcessEvent(const RE::BGSInventoryListEvent::Event &amp;, RE::BSTEventSource&lt;RE::BGSInventoryListEvent::Event&gt; *)</c></summary>
    public int ProcessEventOverload5e54a64d3420b61(nint @event, nint source) =>
        Bindings.PipboyStatusData.ProcessEventOverload5e54a64d3420b61(Handle, @event, source);

    /// <summary><c>RE::PipboyStatusData::ProcessEvent(const RE::LoadingStatusChanged::Event &amp;, RE::BSTEventSource&lt;RE::LoadingStatusChanged::Event&gt; *)</c></summary>
    public int ProcessEventOverload5827841755daabd9(nint @event, nint source) =>
        Bindings.PipboyStatusData.ProcessEventOverload5827841755daabd9(Handle, @event, source);

    /// <summary><c>RE::PipboyStatusData::ProcessEvent(const RE::MenuOpenCloseEvent&amp;, RE::BSTEventSource&lt;RE::MenuOpenCloseEvent&gt; *)</c></summary>
    public int ProcessEventOverload4b95c8ac7b04d741(nint @event, nint source) =>
        Bindings.PipboyStatusData.ProcessEventOverload4b95c8ac7b04d741(Handle, @event, source);

    /// <summary><c>RE::PipboyStatusData::ProcessEvent(const RE::PlayerInDialogueChanged::Event &amp;, RE::BSTEventSource&lt;RE::PlayerInDialogueChanged::Event&gt; *)</c></summary>
    public int ProcessEventOverload94832a09029747d1(nint @event, nint source) =>
        Bindings.PipboyStatusData.ProcessEventOverload94832a09029747d1(Handle, @event, source);

    /// <summary><c>RE::PipboyStatusData::ProcessEvent(const RE::PlayerLifeStateChanged::Event &amp;, RE::BSTEventSource&lt;RE::PlayerLifeStateChanged::Event&gt; *)</c></summary>
    public int ProcessEventOverloadcae971627c41b801(nint @event, nint source) =>
        Bindings.PipboyStatusData.ProcessEventOverloadcae971627c41b801(Handle, @event, source);

    /// <summary><c>RE::PipboyStatusData::ProcessEvent(const RE::UserEventEnabledEvent&amp;, RE::BSTEventSource&lt;RE::UserEventEnabledEvent&gt; *)</c></summary>
    public int ProcessEventOverload22244867e7b94e1d(nint @event, nint source) =>
        Bindings.PipboyStatusData.ProcessEventOverload22244867e7b94e1d(Handle, @event, source);

    /// <summary><c>RE::PipboyStatusData::ProcessEvent(const RE::VATSEvents::ModeChange &amp;, RE::BSTEventSource&lt;RE::VATSEvents::ModeChange&gt; *)</c></summary>
    public int ProcessEventOverload778683db832e099(nint @event, nint source) =>
        Bindings.PipboyStatusData.ProcessEventOverload778683db832e099(Handle, @event, source);
}
