namespace F4Forge.Pipboy;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::PipboyRadioMenu</c>.</summary>
public sealed class PipboyRadioMenu : CommonLibObject
{
    internal PipboyRadioMenu(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static PipboyRadioMenu? FromHandle(nint address) => address == 0 ? null : new PipboyRadioMenu(address);

    /// <summary>Views the same native address as its primary PipboySubMenu base subobject.</summary>
    public PipboySubMenu AsPipboySubMenu() => ShareLifetime(new PipboySubMenu(Handle));

    /// <summary><c>RE::PipboyRadioMenu::UpdateData()</c></summary>
    public void UpdateData() =>
        Bindings.PipboyRadioMenu.UpdateData(Handle);
}
