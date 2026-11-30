namespace F4Forge.Forms;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.World;

/// <summary>Typed view of <c>RE::TESCondition</c>.</summary>
public sealed class TESCondition : CommonLibObject
{
    internal TESCondition(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TESCondition? FromHandle(nint address) => address == 0 ? null : new TESCondition(address);

    /// <summary><c>RE::TESCondition::ClearAllConditionItems() const</c></summary>
    public void ClearAllConditionItems() =>
        Bindings.TESCondition.ClearAllConditionItems(Handle);

    /// <summary><c>RE::TESCondition::IsTrue(RE::TESObjectREFR*, RE::TESObjectREFR*) const</c></summary>
    public bool IsTrue(TESObjectREFR? actionRef, TESObjectREFR? targetRef) =>
        Bindings.TESCondition.IsTrue(Handle, actionRef?.Handle ?? 0, targetRef?.Handle ?? 0);

    /// <summary><c>RE::TESCondition::IsTrueForAllButFunction(RE::ConditionCheckParams&amp;, RE::SCRIPT_OUTPUT) const</c></summary>
    public bool IsTrueForAllButFunction(nint paramData, int function) =>
        Bindings.TESCondition.IsTrueForAllButFunction(Handle, paramData, function);

    /// <summary><c>RE::TESCondition::operator bool() const</c></summary>
    public bool Convert() =>
        Bindings.TESCondition.Convert(Handle);

    /// <summary><c>RE::TESCondition::operator()(RE::TESObjectREFR*, RE::TESObjectREFR*) const</c></summary>
    public bool OperatorCall(TESObjectREFR? actionRef, TESObjectREFR? targetRef) =>
        Bindings.TESCondition.OperatorCall(Handle, actionRef?.Handle ?? 0, targetRef?.Handle ?? 0);
}
