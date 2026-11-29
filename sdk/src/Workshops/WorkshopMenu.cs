namespace F4Forge.Workshops;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.UI;

/// <summary>Typed view of <c>RE::WorkshopMenu</c>.</summary>
public sealed class WorkshopMenu : CommonLibObject
{
    internal WorkshopMenu(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static WorkshopMenu? FromHandle(nint address) => address == 0 ? null : new WorkshopMenu(address);

    /// <summary>Views the same native address as its primary GameMenuBase base subobject.</summary>
    public GameMenuBase AsGameMenuBase() => ShareLifetime(new GameMenuBase(Handle));

    /// <summary>Views the same native address as its primary IMenu base subobject.</summary>
    public IMenu AsIMenu() => ShareLifetime(new IMenu(Handle));

    /// <summary>Views the same native address as its primary SWFToCodeFunctionHandler base subobject.</summary>
    public SWFToCodeFunctionHandler AsSWFToCodeFunctionHandler() => ShareLifetime(new SWFToCodeFunctionHandler(Handle));

    /// <summary><c>RE::WorkshopMenu::CheckAndSetItemForPlacement()</c></summary>
    public void CheckAndSetItemForPlacement() =>
        Bindings.WorkshopMenu.CheckAndSetItemForPlacement(Handle);

    /// <summary><c>RE::WorkshopMenu::UpdateButtonText()</c></summary>
    public void UpdateButtonText() =>
        Bindings.WorkshopMenu.UpdateButtonText(Handle);
}
