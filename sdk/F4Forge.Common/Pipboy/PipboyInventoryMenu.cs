namespace F4Forge.Pipboy;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::PipboyInventoryMenu</c>.</summary>
public sealed class PipboyInventoryMenu : CommonLibObject
{
    internal PipboyInventoryMenu(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static PipboyInventoryMenu? FromHandle(nint address) => address == 0 ? null : new PipboyInventoryMenu(address);

    /// <summary>Views the same native address as its primary PipboySubMenu base subobject.</summary>
    public PipboySubMenu AsPipboySubMenu() => ShareLifetime(new PipboySubMenu(Handle));

    /// <summary><c>RE::PipboyInventoryMenu::SetQuickkey(int, int)</c></summary>
    public void SetQuickkey(int selectedIndex, int quickkeyIndex) =>
        Bindings.PipboyInventoryMenu.SetQuickkey(Handle, selectedIndex, quickkeyIndex);

    /// <summary><c>RE::PipboyInventoryMenu::UpdateData()</c></summary>
    public void UpdateData() =>
        Bindings.PipboyInventoryMenu.UpdateData(Handle);
}
