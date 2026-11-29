namespace F4Forge.Pipboy;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::PipboySpecialMenu</c>.</summary>
public sealed class PipboySpecialMenu : CommonLibObject
{
    internal PipboySpecialMenu(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static PipboySpecialMenu? FromHandle(nint address) => address == 0 ? null : new PipboySpecialMenu(address);

    /// <summary>Views the same native address as its primary PipboySubMenu base subobject.</summary>
    public PipboySubMenu AsPipboySubMenu() => ShareLifetime(new PipboySubMenu(Handle));

    /// <summary><c>RE::PipboySpecialMenu::UpdateData()</c></summary>
    public void UpdateData() =>
        Bindings.PipboySpecialMenu.UpdateData(Handle);
}
