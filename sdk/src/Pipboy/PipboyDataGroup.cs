namespace F4Forge.Pipboy;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::PipboyDataGroup</c>.</summary>
public sealed class PipboyDataGroup : CommonLibObject
{
    internal PipboyDataGroup(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static PipboyDataGroup? FromHandle(nint address) => address == 0 ? null : new PipboyDataGroup(address);

    /// <summary><c>RE::PipboyDataGroup::DoClearData()</c></summary>
    public void DoClearData() =>
        Bindings.PipboyDataGroup.DoClearData(Handle);

    /// <summary><c>RE::PipboyDataGroup::DoClearSink()</c></summary>
    public void DoClearSink() =>
        Bindings.PipboyDataGroup.DoClearSink(Handle);

    /// <summary><c>RE::PipboyDataGroup::LockDataGroup()</c></summary>
    public void LockDataGroup() =>
        Bindings.PipboyDataGroup.LockDataGroup(Handle);

    /// <summary><c>RE::PipboyDataGroup::Populate(bool)</c></summary>
    public void Populate(bool arg1) =>
        Bindings.PipboyDataGroup.Populate(Handle, arg1);

    /// <summary><c>RE::PipboyDataGroup::ProcessEvent(const RE::PipboyValueChangedEvent&amp;, RE::BSTEventSource&lt;RE::PipboyValueChangedEvent&gt; *)</c></summary>
    public int ProcessEvent(nint @event, nint source) =>
        Bindings.PipboyDataGroup.ProcessEvent(Handle, @event, source);

    /// <summary><c>RE::PipboyDataGroup::UnlockDataGroup()</c></summary>
    public void UnlockDataGroup() =>
        Bindings.PipboyDataGroup.UnlockDataGroup(Handle);

    /// <summary>Enables SDK notifications from this live source. Call on its notifying thread.</summary>
    public void ObservePipboyValueChangedEvent() =>
        Events.PipboyValueChangedEvent.ObservePipboyDataGroup(Handle);
}
