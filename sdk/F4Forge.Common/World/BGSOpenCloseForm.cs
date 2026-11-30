namespace F4Forge.World;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::BGSOpenCloseForm</c>.</summary>
public sealed class BGSOpenCloseForm : CommonLibObject
{
    internal BGSOpenCloseForm(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSOpenCloseForm? FromHandle(nint address) => address == 0 ? null : new BGSOpenCloseForm(address);

    /// <summary><c>RE::BGSOpenCloseForm::AutoCloseRef(const RE::TESObjectREFR*)</c></summary>
    public static void AutoCloseRef(TESObjectREFR? @ref) =>
        Bindings.BGSOpenCloseForm.AutoCloseRef(@ref?.Handle ?? 0);

    /// <summary><c>RE::BGSOpenCloseForm::GetOpenState(const RE::TESObjectREFR*)</c></summary>
    public static int GetOpenState(TESObjectREFR? @ref) =>
        Bindings.BGSOpenCloseForm.GetOpenState(@ref?.Handle ?? 0);

    /// <summary><c>RE::BGSOpenCloseForm::HandleCloseFinish(RE::TESObjectREFR*, RE::TESObjectREFR*)</c></summary>
    public void HandleCloseFinish(TESObjectREFR? arg0, TESObjectREFR? arg1) =>
        Bindings.BGSOpenCloseForm.HandleCloseFinish(Handle, arg0?.Handle ?? 0, arg1?.Handle ?? 0);

    /// <summary><c>RE::BGSOpenCloseForm::HandleCloseStart(RE::TESObjectREFR*, RE::TESObjectREFR*, bool)</c></summary>
    public void HandleCloseStart(TESObjectREFR? arg0, TESObjectREFR? arg1, bool arg2) =>
        Bindings.BGSOpenCloseForm.HandleCloseStart(Handle, arg0?.Handle ?? 0, arg1?.Handle ?? 0, arg2);

    /// <summary><c>RE::BGSOpenCloseForm::HandleOpenFinish(RE::TESObjectREFR*, RE::TESObjectREFR*)</c></summary>
    public void HandleOpenFinish(TESObjectREFR? arg0, TESObjectREFR? arg1) =>
        Bindings.BGSOpenCloseForm.HandleOpenFinish(Handle, arg0?.Handle ?? 0, arg1?.Handle ?? 0);

    /// <summary><c>RE::BGSOpenCloseForm::HandleOpenStart(RE::TESObjectREFR*, RE::TESObjectREFR*, bool)</c></summary>
    public void HandleOpenStart(TESObjectREFR? arg0, TESObjectREFR? arg1, bool arg2) =>
        Bindings.BGSOpenCloseForm.HandleOpenStart(Handle, arg0?.Handle ?? 0, arg1?.Handle ?? 0, arg2);

    /// <summary><c>RE::BGSOpenCloseForm::HasOnlyOpenCloseAnims(const RE::TESObjectREFR*)</c></summary>
    public static bool HasOnlyOpenCloseAnims(TESObjectREFR? @ref) =>
        Bindings.BGSOpenCloseForm.HasOnlyOpenCloseAnims(@ref?.Handle ?? 0);

    /// <summary><c>RE::BGSOpenCloseForm::IsAnimating(const RE::TESObjectREFR*)</c></summary>
    public static bool IsAnimating(TESObjectREFR? @ref) =>
        Bindings.BGSOpenCloseForm.IsAnimating(@ref?.Handle ?? 0);

    /// <summary><c>RE::BGSOpenCloseForm::IsOpenCloseEvent(const RE::detail::BSFixedString&lt;char, false&gt; &amp;, const bool &amp;)</c></summary>
    public unsafe static bool IsOpenCloseEvent(DetailBSFixedStringOfCharAndFalse @event, in bool open)
    {
        ArgumentNullException.ThrowIfNull(@event);

        fixed (bool* openPointer = &open)
        {
            return Bindings.BGSOpenCloseForm.IsOpenCloseEvent(@event.Handle, (nint)openPointer);
        }
    }

    /// <summary><c>RE::BGSOpenCloseForm::IsOpenCloseForm(RE::TESForm*)</c></summary>
    public static bool IsOpenCloseForm(TESForm? form) =>
        Bindings.BGSOpenCloseForm.IsOpenCloseForm(form?.Handle ?? 0);

    /// <summary><c>RE::BGSOpenCloseForm::SetOpenState(const RE::TESObjectREFR*, bool, bool)</c></summary>
    public static bool SetOpenState(TESObjectREFR? @ref, bool open, bool snap) =>
        Bindings.BGSOpenCloseForm.SetOpenState(@ref?.Handle ?? 0, open, snap);
}
