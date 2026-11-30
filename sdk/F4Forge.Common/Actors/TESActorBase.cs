namespace F4Forge.Actors;

using F4Forge.Bridge;
using F4Forge.Combat;
using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::TESActorBase</c>.</summary>
public sealed class TESActorBase : CommonLibObject
{
    internal TESActorBase(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TESActorBase? FromHandle(nint address) => address == 0 ? null : new TESActorBase(address);

    /// <summary><c>RE::TESActorBase::GetAsForm()</c></summary>
    public TESForm? GetAsForm()
    {
        var result = Bindings.TESActorBase.GetAsForm(Handle);
        return ShareLifetime(TESForm.FromHandle(result));
    }

    /// <summary><c>RE::TESActorBase::GetCombatStyle()</c></summary>
    public TESCombatStyle? GetCombatStyle()
    {
        var result = Bindings.TESActorBase.GetCombatStyle(Handle);
        return ShareLifetime(TESCombatStyle.FromHandle(result));
    }

    /// <summary><c>RE::TESActorBase::GetHasPLSpecTex() const</c></summary>
    public bool GetHasPLSpecTex() =>
        Bindings.TESActorBase.GetHasPLSpecTex(Handle);

    /// <summary><c>RE::TESActorBase::SetCombatStyle(RE::TESCombatStyle*)</c></summary>
    public void SetCombatStyle(TESCombatStyle? arg0) =>
        Bindings.TESActorBase.SetCombatStyle(Handle, arg0?.Handle ?? 0);
}
