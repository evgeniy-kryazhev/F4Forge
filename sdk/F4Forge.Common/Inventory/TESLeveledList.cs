namespace F4Forge.Inventory;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;
using F4Forge.World;

/// <summary>Typed view of <c>RE::TESLeveledList</c>.</summary>
public sealed class TESLeveledList : CommonLibObject
{
    internal TESLeveledList(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TESLeveledList? FromHandle(nint address) => address == 0 ? null : new TESLeveledList(address);

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary><c>RE::TESLeveledList::AddLeveledObject(unsigned short, unsigned short, signed char, RE::TESForm*, RE::ContainerItemExtra*)</c></summary>
    public nint AddLeveledObject(ushort level, ushort count, sbyte chanceNone, TESForm? item, ContainerItemExtra? itemExtra) =>
        Bindings.TESLeveledList.AddLeveledObject(Handle, level, count, chanceNone, item?.Handle ?? 0, itemExtra?.Handle ?? 0);

    /// <summary><c>RE::TESLeveledList::CalculateCurrentFormList(unsigned short, unsigned short, RE::BSTArray&lt;RE::CALCED_OBJECT, RE::BSScrapArrayAllocator&gt; &amp;, RE::TESLeveledList::LeveledListAllBelowForce, bool, RE::INSTANCE_FILTER*, const char *)</c></summary>
    public void CalculateCurrentFormList(
        ushort level,
        ushort count,
        nint outCont,
        int allBelowForce,
        bool clampToPlayer,
        nint instanceFilter,
        nint overrideName) =>
        Bindings.TESLeveledList.CalculateCurrentFormList(
            Handle,
            level,
            count,
            outCont,
            allBelowForce,
            clampToPlayer,
            instanceFilter,
            overrideName);

    /// <summary><c>RE::TESLeveledList::CalculateCurrentFormListForRef(RE::TESObjectREFR*, RE::BSTArray&lt;RE::CALCED_OBJECT, RE::BSScrapArrayAllocator&gt; &amp;, bool)</c></summary>
    public void CalculateCurrentFormListForRef(TESObjectREFR? @ref, nint outCont, bool legendary) =>
        Bindings.TESLeveledList.CalculateCurrentFormListForRef(Handle, @ref?.Handle ?? 0, outCont, legendary);

    /// <summary><c>RE::TESLeveledList::GetCanContainFormsOfType(RE::ENUM_FORM_ID) const</c></summary>
    public bool GetCanContainFormsOfType(int type) =>
        Bindings.TESLeveledList.GetCanContainFormsOfType(Handle, type);

    /// <summary><c>RE::TESLeveledList::GetChanceNone()</c></summary>
    public sbyte GetChanceNone() =>
        Bindings.TESLeveledList.GetChanceNone(Handle);

    /// <summary><c>RE::TESLeveledList::GetMaxLevelDifference()</c></summary>
    public int GetMaxLevelDifference() =>
        Bindings.TESLeveledList.GetMaxLevelDifference(Handle);

    /// <summary><c>RE::TESLeveledList::GetMultCalc()</c></summary>
    public bool GetMultCalc() =>
        Bindings.TESLeveledList.GetMultCalc(Handle);

    /// <summary><c>RE::TESLeveledList::GetOverrideName()</c></summary>
    public nint GetOverrideName() =>
        Bindings.TESLeveledList.GetOverrideName(Handle);

    /// <summary><c>RE::TESLeveledList::GetUseAll()</c></summary>
    public bool GetUseAll() =>
        Bindings.TESLeveledList.GetUseAll(Handle);
}
