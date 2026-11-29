namespace F4Forge.Pipboy;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::PipboyLogMenu</c>.</summary>
public sealed class PipboyLogMenu : CommonLibObject
{
    internal PipboyLogMenu(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static PipboyLogMenu? FromHandle(nint address) => address == 0 ? null : new PipboyLogMenu(address);

    /// <summary>Views the same native address as its primary PipboySubMenu base subobject.</summary>
    public PipboySubMenu AsPipboySubMenu() => ShareLifetime(new PipboySubMenu(Handle));

    /// <summary><c>RE::PipboyLogMenu::UpdateData()</c></summary>
    public void UpdateData() =>
        Bindings.PipboyLogMenu.UpdateData(Handle);
}
