namespace F4Forge.Pipboy;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::PipboyQuestMenu</c>.</summary>
public sealed class PipboyQuestMenu : CommonLibObject
{
    internal PipboyQuestMenu(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static PipboyQuestMenu? FromHandle(nint address) => address == 0 ? null : new PipboyQuestMenu(address);

    /// <summary>Views the same native address as its primary PipboySubMenu base subobject.</summary>
    public PipboySubMenu AsPipboySubMenu() => ShareLifetime(new PipboySubMenu(Handle));

    /// <summary><c>RE::PipboyQuestMenu::UpdateData()</c></summary>
    public void UpdateData() =>
        Bindings.PipboyQuestMenu.UpdateData(Handle);
}
