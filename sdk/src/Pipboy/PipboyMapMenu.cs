namespace F4Forge.Pipboy;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::PipboyMapMenu</c>.</summary>
public sealed class PipboyMapMenu : CommonLibObject
{
    internal PipboyMapMenu(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static PipboyMapMenu? FromHandle(nint address) => address == 0 ? null : new PipboyMapMenu(address);

    /// <summary>Views the same native address as its primary PipboySubMenu base subobject.</summary>
    public PipboySubMenu AsPipboySubMenu() => ShareLifetime(new PipboySubMenu(Handle));

    /// <summary><c>RE::PipboyMapMenu::UpdateData()</c></summary>
    public void UpdateData() =>
        Bindings.PipboyMapMenu.UpdateData(Handle);
}
