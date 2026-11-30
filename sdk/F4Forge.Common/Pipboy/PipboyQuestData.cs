namespace F4Forge.Pipboy;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::PipboyQuestData</c>.</summary>
public sealed class PipboyQuestData : CommonLibObject
{
    internal PipboyQuestData(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static PipboyQuestData? FromHandle(nint address) => address == 0 ? null : new PipboyQuestData(address);

    /// <summary>Views the same native address as its primary PipboyDataGroup base subobject.</summary>
    public PipboyDataGroup AsPipboyDataGroup() => ShareLifetime(new PipboyDataGroup(Handle));

    /// <summary><c>RE::PipboyQuestData::DoClearData()</c></summary>
    public void DoClearData() =>
        Bindings.PipboyQuestData.DoClearData(Handle);

    /// <summary><c>RE::PipboyQuestData::DoClearSink()</c></summary>
    public void DoClearSink() =>
        Bindings.PipboyQuestData.DoClearSink(Handle);

    /// <summary><c>RE::PipboyQuestData::Populate(bool)</c></summary>
    public void Populate(bool arg1) =>
        Bindings.PipboyQuestData.Populate(Handle, arg1);

    /// <summary><c>RE::PipboyQuestData::ProcessEvent(const RE::PlayerCharacterQuestEvent::Event &amp;, RE::BSTEventSource&lt;RE::PlayerCharacterQuestEvent::Event&gt; *)</c></summary>
    public int ProcessEventOverload5cbfdfd80add379b(nint @event, nint source) =>
        Bindings.PipboyQuestData.ProcessEventOverload356e1580267649b7(Handle, @event, source);

    /// <summary><c>RE::PipboyQuestData::ProcessEvent(const RE::TESQuestEvent::Event &amp;, RE::BSTEventSource&lt;RE::TESQuestEvent::Event&gt; *)</c></summary>
    public int ProcessEventOverload8de9e3397b7cb7bb(nint @event, nint source) =>
        Bindings.PipboyQuestData.ProcessEventOverload61c71bb07a4c4677(Handle, @event, source);
}
