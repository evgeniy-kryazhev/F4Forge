namespace F4Forge.Pipboy;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::PipboyWorkshopMenu</c>.</summary>
public sealed class PipboyWorkshopMenu : CommonLibObject
{
    internal PipboyWorkshopMenu(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static PipboyWorkshopMenu? FromHandle(nint address) => address == 0 ? null : new PipboyWorkshopMenu(address);

    /// <summary>Views the same native address as its primary PipboySubMenu base subobject.</summary>
    public PipboySubMenu AsPipboySubMenu() => ShareLifetime(new PipboySubMenu(Handle));

    /// <summary><c>RE::PipboyWorkshopMenu::UpdateData()</c></summary>
    public void UpdateData() =>
        Bindings.PipboyWorkshopMenu.UpdateData(Handle);
}
