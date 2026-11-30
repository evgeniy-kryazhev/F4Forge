namespace F4Forge.Pipboy;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::PipboyPerksMenu</c>.</summary>
public sealed class PipboyPerksMenu : CommonLibObject
{
    internal PipboyPerksMenu(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static PipboyPerksMenu? FromHandle(nint address) => address == 0 ? null : new PipboyPerksMenu(address);

    /// <summary>Views the same native address as its primary PipboySubMenu base subobject.</summary>
    public PipboySubMenu AsPipboySubMenu() => ShareLifetime(new PipboySubMenu(Handle));

    /// <summary><c>RE::PipboyPerksMenu::UpdateData()</c></summary>
    public void UpdateData() =>
        Bindings.PipboyPerksMenu.UpdateData(Handle);
}
