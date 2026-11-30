namespace F4Forge.Pipboy;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::PipboyPerksData</c>.</summary>
public sealed class PipboyPerksData : CommonLibObject
{
    internal PipboyPerksData(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static PipboyPerksData? FromHandle(nint address) => address == 0 ? null : new PipboyPerksData(address);

    /// <summary>Views the same native address as its primary PipboyDataGroup base subobject.</summary>
    public PipboyDataGroup AsPipboyDataGroup() => ShareLifetime(new PipboyDataGroup(Handle));

    /// <summary><c>RE::PipboyPerksData::DoClearData()</c></summary>
    public void DoClearData() =>
        Bindings.PipboyPerksData.DoClearData(Handle);

    /// <summary><c>RE::PipboyPerksData::DoClearSink()</c></summary>
    public void DoClearSink() =>
        Bindings.PipboyPerksData.DoClearSink(Handle);

    /// <summary><c>RE::PipboyPerksData::Populate(bool)</c></summary>
    public void Populate(bool arg1) =>
        Bindings.PipboyPerksData.Populate(Handle, arg1);

    /// <summary><c>RE::PipboyPerksData::ProcessEvent(const RE::PerkValueEvents::PerkValueChangedEvent &amp;, RE::BSTEventSource&lt;RE::PerkValueEvents::PerkValueChangedEvent&gt; *)</c></summary>
    public int ProcessEvent(nint @event, nint source) =>
        Bindings.PipboyPerksData.ProcessEvent(Handle, @event, source);
}
