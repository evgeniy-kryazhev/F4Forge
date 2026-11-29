namespace F4Forge.Inventory;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::BGSObjectInstance</c>.</summary>
public sealed class BGSObjectInstance : CommonLibObject
{
    internal BGSObjectInstance(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSObjectInstance? FromHandle(nint address) => address == 0 ? null : new BGSObjectInstance(address);

    /// <summary><c>RE::BGSObjectInstance::BGSObjectInstance(RE::TESForm*, RE::TBO_InstanceData*)</c></summary>
    public static OwnedValue<BGSObjectInstance> Create(TESForm? @object, TBOInstanceData? instanceData)
    {
        var result = Bindings.BGSObjectInstance.Create(@object?.Handle ?? 0, instanceData?.Handle ?? 0);
        return OwnedValue<BGSObjectInstance>.Create(result, static address => new BGSObjectInstance(address));
    }
}
