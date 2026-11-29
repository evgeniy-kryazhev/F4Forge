namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::StartMenuBase</c>.</summary>
public sealed class StartMenuBase : CommonLibObject
{
    internal StartMenuBase(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static StartMenuBase? FromHandle(nint address) => address == 0 ? null : new StartMenuBase(address);

    /// <summary>Views the same native address as its primary GameMenuBase base subobject.</summary>
    public GameMenuBase AsGameMenuBase() => ShareLifetime(new GameMenuBase(Handle));

    /// <summary>Views the same native address as its primary IMenu base subobject.</summary>
    public IMenu AsIMenu() => ShareLifetime(new IMenu(Handle));

    /// <summary>Views the same native address as its primary SWFToCodeFunctionHandler base subobject.</summary>
    public SWFToCodeFunctionHandler AsSWFToCodeFunctionHandler() => ShareLifetime(new SWFToCodeFunctionHandler(Handle));

    /// <summary><c>RE::StartMenuBase::DoLoadGame(int)</c></summary>
    public void DoLoadGame(int saveIndex) =>
        Bindings.StartMenuBase.DoLoadGame(Handle, saveIndex);

    /// <summary><c>RE::StartMenuBase::GetIsMenuReady()</c></summary>
    public bool GetIsMenuReady() =>
        Bindings.StartMenuBase.GetIsMenuReady(Handle);

    /// <summary><c>RE::StartMenuBase::GetMenuDifficultyLevel()</c></summary>
    public int GetMenuDifficultyLevel() =>
        Bindings.StartMenuBase.GetMenuDifficultyLevel(Handle);

    /// <summary><c>RE::StartMenuBase::InitMainList()</c></summary>
    public void InitMainList() =>
        Bindings.StartMenuBase.InitMainList(Handle);

    /// <summary><c>RE::StartMenuBase::SaveSettings_Derived()</c></summary>
    public void SaveSettingsDerived() =>
        Bindings.StartMenuBase.SaveSettingsDerived(Handle);

    /// <summary><c>RE::StartMenuBase::SetMenuColor()</c></summary>
    public void SetMenuColor() =>
        Bindings.StartMenuBase.SetMenuColor(Handle);
}
