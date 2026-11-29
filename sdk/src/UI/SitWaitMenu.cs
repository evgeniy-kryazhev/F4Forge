namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Handles;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::SitWaitMenu</c>.</summary>
public sealed class SitWaitMenu : CommonLibObject
{
    internal SitWaitMenu(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static SitWaitMenu? FromHandle(nint address) => address == 0 ? null : new SitWaitMenu(address);

    /// <summary>Views the same native address as its primary GameMenuBase base subobject.</summary>
    public GameMenuBase AsGameMenuBase() => ShareLifetime(new GameMenuBase(Handle));

    /// <summary>Views the same native address as its primary IMenu base subobject.</summary>
    public IMenu AsIMenu() => ShareLifetime(new IMenu(Handle));

    /// <summary>Views the same native address as its primary SWFToCodeFunctionHandler base subobject.</summary>
    public SWFToCodeFunctionHandler AsSWFToCodeFunctionHandler() => ShareLifetime(new SWFToCodeFunctionHandler(Handle));

    /// <summary><c>RE::SitWaitMenu::Call(const Scaleform::GFx::FunctionHandler::Params &amp;)</c></summary>
    public void Call(nint arg0) =>
        Bindings.SitWaitMenu.Call(Handle, arg0);

    /// <summary><c>RE::SitWaitMenu::MapCodeObjectFunctions()</c></summary>
    public void MapCodeObjectFunctions() =>
        Bindings.SitWaitMenu.MapCodeObjectFunctions(Handle);

    /// <summary><c>RE::SitWaitMenu::OnEnterFurniture(RE::BSPointerHandle&lt;RE::TESObjectREFR, RE::BSUntypedPointerHandle&lt;&gt;&gt;)</c></summary>
    public static void OnEnterFurniture(WorldReferenceHandle handle)
    {
        ArgumentNullException.ThrowIfNull(handle);

        Bindings.SitWaitMenu.OnEnterFurniture(handle.Handle);
    }

    /// <summary><c>RE::SitWaitMenu::OnExitFurniture()</c></summary>
    public static void OnExitFurniture() =>
        Bindings.SitWaitMenu.OnExitFurniture();

    /// <summary><c>RE::SitWaitMenu::OnMenuStackChanged(const RE::detail::BSFixedString&lt;char, false&gt; &amp;, bool)</c></summary>
    public void OnMenuStackChanged(DetailBSFixedStringOfCharAndFalse topMenuName, bool passesTopMenuTest)
    {
        ArgumentNullException.ThrowIfNull(topMenuName);

        Bindings.SitWaitMenu.OnMenuStackChanged(Handle, topMenuName.Handle, passesTopMenuTest);
    }

    /// <summary><c>RE::SitWaitMenu::ProcessMessage(RE::UIMessage&amp;)</c></summary>
    public int ProcessMessage(UIMessage message)
    {
        ArgumentNullException.ThrowIfNull(message);

        return Bindings.SitWaitMenu.ProcessMessage(Handle, message.Handle);
    }
}
