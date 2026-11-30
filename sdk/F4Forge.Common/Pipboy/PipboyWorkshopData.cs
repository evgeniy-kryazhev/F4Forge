namespace F4Forge.Pipboy;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::PipboyWorkshopData</c>.</summary>
public sealed class PipboyWorkshopData : CommonLibObject
{
    internal PipboyWorkshopData(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static PipboyWorkshopData? FromHandle(nint address) => address == 0 ? null : new PipboyWorkshopData(address);

    /// <summary><c>RE::PipboyWorkshopData::DoClearData()</c></summary>
    public void DoClearData() =>
        Bindings.PipboyWorkshopData.DoClearData(Handle);

    /// <summary><c>RE::PipboyWorkshopData::DoClearSink()</c></summary>
    public void DoClearSink() =>
        Bindings.PipboyWorkshopData.DoClearSink(Handle);

    /// <summary><c>RE::PipboyWorkshopData::Populate(bool)</c></summary>
    public void Populate(bool arg1) =>
        Bindings.PipboyWorkshopData.Populate(Handle, arg1);

    /// <summary><c>RE::PipboyWorkshopData::ProcessEvent(const RE::ActorValueEvents::ActorValueChangedEvent &amp;, RE::BSTEventSource&lt;RE::ActorValueEvents::ActorValueChangedEvent&gt; *)</c></summary>
    public int ProcessEventOverload1a13d9bcfa5741ec(nint @event, nint source) =>
        Bindings.PipboyWorkshopData.ProcessEventOverload3438de85850373e2(Handle, @event, source);

    /// <summary><c>RE::PipboyWorkshopData::ProcessEvent(const RE::Workshop::WorkshopModeEvent &amp;, RE::BSTEventSource&lt;RE::Workshop::WorkshopModeEvent&gt; *)</c></summary>
    public int ProcessEventOverload1db22e7bf05b36be(nint @event, nint source) =>
        Bindings.PipboyWorkshopData.ProcessEventOverload6a8c1fcc447629ac(Handle, @event, source);
}
