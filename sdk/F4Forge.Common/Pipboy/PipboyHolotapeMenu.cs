namespace F4Forge.Pipboy;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.UI;

/// <summary>Typed view of <c>RE::PipboyHolotapeMenu</c>.</summary>
public sealed class PipboyHolotapeMenu : CommonLibObject
{
    internal PipboyHolotapeMenu(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static PipboyHolotapeMenu? FromHandle(nint address) => address == 0 ? null : new PipboyHolotapeMenu(address);

    /// <summary>Views the same native address as its primary HolotapeMenu base subobject.</summary>
    public HolotapeMenu AsHolotapeMenu() => ShareLifetime(new HolotapeMenu(Handle));

    /// <summary>Views the same native address as its primary GameMenuBase base subobject.</summary>
    public GameMenuBase AsGameMenuBase() => ShareLifetime(new GameMenuBase(Handle));

    /// <summary>Views the same native address as its primary IMenu base subobject.</summary>
    public IMenu AsIMenu() => ShareLifetime(new IMenu(Handle));

    /// <summary>Views the same native address as its primary SWFToCodeFunctionHandler base subobject.</summary>
    public SWFToCodeFunctionHandler AsSWFToCodeFunctionHandler() => ShareLifetime(new SWFToCodeFunctionHandler(Handle));

    /// <summary><c>RE::PipboyHolotapeMenu::ProcessCancel()</c></summary>
    public void ProcessCancel() =>
        Bindings.PipboyHolotapeMenu.ProcessCancel(Handle);
}
