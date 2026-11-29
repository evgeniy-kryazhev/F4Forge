namespace F4Forge.Pipboy;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::PipboyPlayerInfoMenu</c>.</summary>
public sealed class PipboyPlayerInfoMenu : CommonLibObject
{
    internal PipboyPlayerInfoMenu(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static PipboyPlayerInfoMenu? FromHandle(nint address) => address == 0 ? null : new PipboyPlayerInfoMenu(address);

    /// <summary>Views the same native address as its primary PipboySubMenu base subobject.</summary>
    public PipboySubMenu AsPipboySubMenu() => ShareLifetime(new PipboySubMenu(Handle));

    /// <summary><c>RE::PipboyPlayerInfoMenu::UpdateData()</c></summary>
    public void UpdateData() =>
        Bindings.PipboyPlayerInfoMenu.UpdateData(Handle);
}
