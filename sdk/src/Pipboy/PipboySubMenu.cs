namespace F4Forge.Pipboy;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::PipboySubMenu</c>.</summary>
public sealed class PipboySubMenu : CommonLibObject
{
    internal PipboySubMenu(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static PipboySubMenu? FromHandle(nint address) => address == 0 ? null : new PipboySubMenu(address);

    /// <summary><c>RE::PipboySubMenu::ProcessEvent(const RE::PipboyValueChangedEvent&amp;, RE::BSTEventSource&lt;RE::PipboyValueChangedEvent&gt; *)</c></summary>
    public int ProcessEvent(nint @event, nint source) =>
        Bindings.PipboySubMenu.ProcessEvent(Handle, @event, source);

    /// <summary><c>RE::PipboySubMenu::UpdateData()</c></summary>
    public void UpdateData() =>
        Bindings.PipboySubMenu.UpdateData(Handle);
}
