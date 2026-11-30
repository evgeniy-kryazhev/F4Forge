namespace F4Forge.Workshops;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Input;
using F4Forge.Strings;
using F4Forge.UI;

/// <summary>Typed view of <c>RE::WorkbenchMenuBase</c>.</summary>
public sealed class WorkbenchMenuBase : CommonLibObject
{
    internal WorkbenchMenuBase(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static WorkbenchMenuBase? FromHandle(nint address) => address == 0 ? null : new WorkbenchMenuBase(address);

    /// <summary>Views the same native address as its primary GameMenuBase base subobject.</summary>
    public GameMenuBase AsGameMenuBase() => ShareLifetime(new GameMenuBase(Handle));

    /// <summary>Views the same native address as its primary IMenu base subobject.</summary>
    public IMenu AsIMenu() => ShareLifetime(new IMenu(Handle));

    /// <summary>Views the same native address as its primary SWFToCodeFunctionHandler base subobject.</summary>
    public SWFToCodeFunctionHandler AsSWFToCodeFunctionHandler() => ShareLifetime(new SWFToCodeFunctionHandler(Handle));

    /// <summary><c>RE::WorkbenchMenuBase::BuildCanceled()</c></summary>
    public void BuildCanceled() =>
        Bindings.WorkbenchMenuBase.BuildCanceled(Handle);

    /// <summary><c>RE::WorkbenchMenuBase::BuildConfirmed(bool)</c></summary>
    public void BuildConfirmed(bool ownerIsWorkbench) =>
        Bindings.WorkbenchMenuBase.BuildConfirmed(Handle, ownerIsWorkbench);

    /// <summary><c>RE::WorkbenchMenuBase::Call(const Scaleform::GFx::FunctionHandler::Params &amp;)</c></summary>
    public void Call(nint arg0) =>
        Bindings.WorkbenchMenuBase.Call(Handle, arg0);

    /// <summary><c>RE::WorkbenchMenuBase::GetWorkbenchHasInventory()</c></summary>
    public bool GetWorkbenchHasInventory() =>
        Bindings.WorkbenchMenuBase.GetWorkbenchHasInventory(Handle);

    /// <summary><c>RE::WorkbenchMenuBase::MapCodeObjectFunctions()</c></summary>
    public void MapCodeObjectFunctions() =>
        Bindings.WorkbenchMenuBase.MapCodeObjectFunctions(Handle);

    /// <summary><c>RE::WorkbenchMenuBase::OnButtonEvent(const RE::ButtonEvent*)</c></summary>
    public void OnButtonEvent(ButtonEvent? arg0) =>
        Bindings.WorkbenchMenuBase.OnButtonEvent(Handle, arg0?.Handle ?? 0);

    /// <summary><c>RE::WorkbenchMenuBase::OnCursorMoveEvent(const RE::CursorMoveEvent*)</c></summary>
    public void OnCursorMoveEvent(nint arg0) =>
        Bindings.WorkbenchMenuBase.OnCursorMoveEvent(Handle, arg0);

    /// <summary><c>RE::WorkbenchMenuBase::OnHideMenu()</c></summary>
    public void OnHideMenu() =>
        Bindings.WorkbenchMenuBase.OnHideMenu(Handle);

    /// <summary><c>RE::WorkbenchMenuBase::OnMenuStackChanged(const RE::detail::BSFixedString&lt;char, false&gt; &amp;, bool)</c></summary>
    public void OnMenuStackChanged(DetailBSFixedStringOfCharAndFalse topMenuName, bool passesTopMenuTest)
    {
        ArgumentNullException.ThrowIfNull(topMenuName);

        Bindings.WorkbenchMenuBase.OnMenuStackChanged(Handle, topMenuName.Handle, passesTopMenuTest);
    }

    /// <summary><c>RE::WorkbenchMenuBase::OnThumbstickEvent(const RE::ThumbstickEvent*)</c></summary>
    public void OnThumbstickEvent(nint arg0) =>
        Bindings.WorkbenchMenuBase.OnThumbstickEvent(Handle, arg0);

    /// <summary><c>RE::WorkbenchMenuBase::PreDisplay()</c></summary>
    public void PreDisplay() =>
        Bindings.WorkbenchMenuBase.PreDisplay(Handle);

    /// <summary><c>RE::WorkbenchMenuBase::QCurrentModChoiceData()</c></summary>
    public nint QCurrentModChoiceData() =>
        Bindings.WorkbenchMenuBase.QCurrentModChoiceData(Handle);

    /// <summary><c>RE::WorkbenchMenuBase::ShouldHandleEvent(const RE::InputEvent*)</c></summary>
    public bool ShouldHandleEvent(InputEvent? arg0) =>
        Bindings.WorkbenchMenuBase.ShouldHandleEvent(Handle, arg0?.Handle ?? 0);

    /// <summary><c>RE::WorkbenchMenuBase::ShowBuildFailureMessage()</c></summary>
    public void ShowBuildFailureMessage() =>
        Bindings.WorkbenchMenuBase.ShowBuildFailureMessage(Handle);

    /// <summary><c>RE::WorkbenchMenuBase::TryCreate()</c></summary>
    public bool TryCreate() =>
        Bindings.WorkbenchMenuBase.TryCreate(Handle);

    /// <summary><c>RE::WorkbenchMenuBase::UpdateMenu()</c></summary>
    public void UpdateMenu() =>
        Bindings.WorkbenchMenuBase.UpdateMenu(Handle);

    /// <summary><c>RE::WorkbenchMenuBase::UpdateOptimizedAutoBuildInv()</c></summary>
    public void UpdateOptimizedAutoBuildInv() =>
        Bindings.WorkbenchMenuBase.UpdateOptimizedAutoBuildInv(Handle);
}
