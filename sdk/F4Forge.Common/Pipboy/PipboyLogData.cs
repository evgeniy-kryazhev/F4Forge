namespace F4Forge.Pipboy;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::PipboyLogData</c>.</summary>
public sealed class PipboyLogData : CommonLibObject
{
    internal PipboyLogData(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static PipboyLogData? FromHandle(nint address) => address == 0 ? null : new PipboyLogData(address);

    /// <summary>Views the same native address as its primary PipboyDataGroup base subobject.</summary>
    public PipboyDataGroup AsPipboyDataGroup() => ShareLifetime(new PipboyDataGroup(Handle));

    /// <summary><c>RE::PipboyLogData::DoClearData()</c></summary>
    public void DoClearData() =>
        Bindings.PipboyLogData.DoClearData(Handle);

    /// <summary><c>RE::PipboyLogData::DoClearSink()</c></summary>
    public void DoClearSink() =>
        Bindings.PipboyLogData.DoClearSink(Handle);

    /// <summary><c>RE::PipboyLogData::Populate(bool)</c></summary>
    public void Populate(bool arg1) =>
        Bindings.PipboyLogData.Populate(Handle, arg1);

    /// <summary><c>RE::PipboyLogData::ProcessEvent(const RE::TESTrackedStatsEvent&amp;, RE::BSTEventSource&lt;RE::TESTrackedStatsEvent&gt; *)</c></summary>
    public int ProcessEvent(nint @event, nint source) =>
        Bindings.PipboyLogData.ProcessEvent(Handle, @event, source);
}
