namespace F4Forge.Pipboy;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::PipboyRadioData</c>.</summary>
public sealed class PipboyRadioData : CommonLibObject
{
    internal PipboyRadioData(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static PipboyRadioData? FromHandle(nint address) => address == 0 ? null : new PipboyRadioData(address);

    /// <summary>Views the same native address as its primary PipboyDataGroup base subobject.</summary>
    public PipboyDataGroup AsPipboyDataGroup() => ShareLifetime(new PipboyDataGroup(Handle));

    /// <summary><c>RE::PipboyRadioData::DoClearData()</c></summary>
    public void DoClearData() =>
        Bindings.PipboyRadioData.DoClearData(Handle);

    /// <summary><c>RE::PipboyRadioData::DoClearSink()</c></summary>
    public void DoClearSink() =>
        Bindings.PipboyRadioData.DoClearSink(Handle);

    /// <summary><c>RE::PipboyRadioData::Populate(bool)</c></summary>
    public void Populate(bool arg1) =>
        Bindings.PipboyRadioData.Populate(Handle, arg1);

    /// <summary><c>RE::PipboyRadioData::ProcessEvent(const RE::RadioManager::PipboyFrequencyDetectionEvent &amp;, RE::BSTEventSource&lt;RE::RadioManager::PipboyFrequencyDetectionEvent&gt; *)</c></summary>
    public int ProcessEventOverloadd52873eaf64845a6(nint @event, nint source) =>
        Bindings.PipboyRadioData.ProcessEventOverloadc786158933a417f2(Handle, @event, source);

    /// <summary><c>RE::PipboyRadioData::ProcessEvent(const RE::RadioManager::PipboyRadioTuningEvent &amp;, RE::BSTEventSource&lt;RE::RadioManager::PipboyRadioTuningEvent&gt; *)</c></summary>
    public int ProcessEventOverload205be5f515117eac(nint @event, nint source) =>
        Bindings.PipboyRadioData.ProcessEventOverloade8f68b4b5312a6d2(Handle, @event, source);
}
