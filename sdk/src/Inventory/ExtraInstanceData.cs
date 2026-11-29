namespace F4Forge.Inventory;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::ExtraInstanceData</c>.</summary>
public sealed class ExtraInstanceData : CommonLibObject
{
    internal ExtraInstanceData(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ExtraInstanceData? FromHandle(nint address) => address == 0 ? null : new ExtraInstanceData(address);

    /// <summary>Views the same native address as its primary BSExtraData base subobject.</summary>
    public BSExtraData AsBSExtraData() => ShareLifetime(new BSExtraData(Handle));

    /// <summary><c>RE::ExtraInstanceData::ExtraInstanceData()</c></summary>
    public static OwnedValue<ExtraInstanceData> CreateOverload4d16f29905c1849()
    {
        var result = Bindings.ExtraInstanceData.CreateOverload4d16f29905c1849();
        return OwnedValue<ExtraInstanceData>.Create(result, static address => new ExtraInstanceData(address));
    }

    /// <summary><c>RE::ExtraInstanceData::ExtraInstanceData(const RE::TESBoundObject*, RE::BSTSmartPointer&lt;RE::TBO_InstanceData, RE::BSTSmartPointerIntrusiveRefCount&gt;)</c></summary>
    public static OwnedValue<ExtraInstanceData> Create(TESBoundObject? @base, nint data)
    {
        var result = Bindings.ExtraInstanceData.CreateOverload2b120b668bb3b897(@base?.Handle ?? 0, data);
        return OwnedValue<ExtraInstanceData>.Create(result, static address => new ExtraInstanceData(address));
    }
}
