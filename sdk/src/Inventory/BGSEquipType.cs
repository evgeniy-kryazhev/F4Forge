namespace F4Forge.Inventory;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::BGSEquipType</c>.</summary>
public sealed class BGSEquipType : CommonLibObject
{
    internal BGSEquipType(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSEquipType? FromHandle(nint address) => address == 0 ? null : new BGSEquipType(address);

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary><c>RE::BGSEquipType::GetEquipSlot(const RE::TBO_InstanceData*) const</c></summary>
    public BGSEquipSlot? GetEquipSlot(TBOInstanceData? data)
    {
        var result = Bindings.BGSEquipType.GetEquipSlot(Handle, data?.Handle ?? 0);
        return ShareLifetime(BGSEquipSlot.FromHandle(result));
    }

    /// <summary><c>RE::BGSEquipType::SetEquipSlot(RE::BGSEquipSlot*)</c></summary>
    public void SetEquipSlot(BGSEquipSlot? slot) =>
        Bindings.BGSEquipType.SetEquipSlot(Handle, slot?.Handle ?? 0);
}
