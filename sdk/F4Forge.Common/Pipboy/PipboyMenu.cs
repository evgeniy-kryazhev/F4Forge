namespace F4Forge.Pipboy;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.UI;

/// <summary>Typed view of <c>RE::PipboyMenu</c>.</summary>
public sealed class PipboyMenu : CommonLibObject
{
    internal PipboyMenu(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static PipboyMenu? FromHandle(nint address) => address == 0 ? null : new PipboyMenu(address);

    /// <summary>Views the same native address as its primary GameMenuBase base subobject.</summary>
    public GameMenuBase AsGameMenuBase() => ShareLifetime(new GameMenuBase(Handle));

    /// <summary>Views the same native address as its primary IMenu base subobject.</summary>
    public IMenu AsIMenu() => ShareLifetime(new IMenu(Handle));

    /// <summary>Views the same native address as its primary SWFToCodeFunctionHandler base subobject.</summary>
    public SWFToCodeFunctionHandler AsSWFToCodeFunctionHandler() => ShareLifetime(new SWFToCodeFunctionHandler(Handle));

    /// <summary><c>RE::PipboyMenu::RefreshMapMarkers(unsigned int)</c></summary>
    public void RefreshMapMarkers(uint markerID) =>
        Bindings.PipboyMenu.RefreshMapMarkers(Handle, markerID);
}
