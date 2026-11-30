namespace F4Forge.Inventory;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BGSMod::Property::Mod::DATATYPE</c>.</summary>
public sealed class BGSModPropertyModDATATYPE : CommonLibObject
{
    internal BGSModPropertyModDATATYPE(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSModPropertyModDATATYPE? FromHandle(nint address) => address == 0 ? null : new BGSModPropertyModDATATYPE(address);

    /// <summary><c>RE::BGSMod::Property::Mod::DATATYPE::DATATYPE()</c></summary>
    public static OwnedValue<BGSModPropertyModDATATYPE> Create()
    {
        var result = Bindings.BGSModPropertyModDATATYPE.Create();
        return OwnedValue<BGSModPropertyModDATATYPE>.Create(result, static address => new BGSModPropertyModDATATYPE(address));
    }
}
