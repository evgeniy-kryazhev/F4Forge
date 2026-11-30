namespace F4Forge.Forms;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.World;

/// <summary>Typed view of <c>RE::TESConditionItem</c>.</summary>
public sealed class TESConditionItem : CommonLibObject
{
    internal TESConditionItem(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TESConditionItem? FromHandle(nint address) => address == 0 ? null : new TESConditionItem(address);

    /// <summary><c>RE::TESConditionItem::GetComparisonValue()</c></summary>
    public float GetComparisonValue() =>
        Bindings.TESConditionItem.GetComparisonValue(Handle);

    /// <summary><c>RE::TESConditionItem::IsTrue(RE::ConditionCheckParams&amp;)</c></summary>
    public bool IsTrue(nint @params) =>
        Bindings.TESConditionItem.IsTrueOverload55229b7bf0f420a3(Handle, @params);

    /// <summary><c>RE::TESConditionItem::IsTrue(RE::TESObjectREFR*, RE::TESObjectREFR*)</c></summary>
    public bool IsTrue(TESObjectREFR? actionRef, TESObjectREFR? targetRef) =>
        Bindings.TESConditionItem.IsTrueOverload3d085a8a71fd3651(Handle, actionRef?.Handle ?? 0, targetRef?.Handle ?? 0);
}
