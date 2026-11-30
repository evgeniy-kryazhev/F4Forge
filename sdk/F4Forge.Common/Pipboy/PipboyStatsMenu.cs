namespace F4Forge.Pipboy;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::PipboyStatsMenu</c>.</summary>
public sealed class PipboyStatsMenu : CommonLibObject
{
    internal PipboyStatsMenu(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static PipboyStatsMenu? FromHandle(nint address) => address == 0 ? null : new PipboyStatsMenu(address);

    /// <summary>Views the same native address as its primary PipboySubMenu base subobject.</summary>
    public PipboySubMenu AsPipboySubMenu() => ShareLifetime(new PipboySubMenu(Handle));

    /// <summary><c>RE::PipboyStatsMenu::UpdateData()</c></summary>
    public void UpdateData() =>
        Bindings.PipboyStatsMenu.UpdateData(Handle);
}
