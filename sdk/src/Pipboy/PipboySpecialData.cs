namespace F4Forge.Pipboy;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::PipboySpecialData</c>.</summary>
public sealed class PipboySpecialData : CommonLibObject
{
    internal PipboySpecialData(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static PipboySpecialData? FromHandle(nint address) => address == 0 ? null : new PipboySpecialData(address);

    /// <summary>Views the same native address as its primary PipboyDataGroup base subobject.</summary>
    public PipboyDataGroup AsPipboyDataGroup() => ShareLifetime(new PipboyDataGroup(Handle));

    /// <summary><c>RE::PipboySpecialData::DoClearData()</c></summary>
    public void DoClearData() =>
        Bindings.PipboySpecialData.DoClearData(Handle);

    /// <summary><c>RE::PipboySpecialData::DoClearSink()</c></summary>
    public void DoClearSink() =>
        Bindings.PipboySpecialData.DoClearSink(Handle);

    /// <summary><c>RE::PipboySpecialData::Populate(bool)</c></summary>
    public void Populate(bool arg1) =>
        Bindings.PipboySpecialData.Populate(Handle, arg1);

    /// <summary><c>RE::PipboySpecialData::ProcessEvent(const RE::ActorValueEvents::ActorValueChangedEvent &amp;, RE::BSTEventSource&lt;RE::ActorValueEvents::ActorValueChangedEvent&gt; *)</c></summary>
    public int ProcessEvent(nint @event, nint source) =>
        Bindings.PipboySpecialData.ProcessEvent(Handle, @event, source);
}
