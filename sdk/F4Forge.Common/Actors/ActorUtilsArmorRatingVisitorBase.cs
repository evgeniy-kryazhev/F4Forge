namespace F4Forge.Actors;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;
using F4Forge.Inventory;

/// <summary>Typed view of <c>RE::ActorUtils::ArmorRatingVisitorBase</c>.</summary>
public sealed class ActorUtilsArmorRatingVisitorBase : CommonLibObject
{
    internal ActorUtilsArmorRatingVisitorBase(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ActorUtilsArmorRatingVisitorBase? FromHandle(nint address) => address == 0 ? null : new ActorUtilsArmorRatingVisitorBase(address);

    /// <summary><c>RE::ActorUtils::ArmorRatingVisitorBase::ArmorRatingVisitorBase()</c></summary>
    public static OwnedValue<ActorUtilsArmorRatingVisitorBase> Create()
    {
        var result = Bindings.ActorUtilsArmorRatingVisitorBase.CreateOverload7882ccfcb86d9281();
        return OwnedValue<ActorUtilsArmorRatingVisitorBase>.Create(result, static address => new ActorUtilsArmorRatingVisitorBase(address));
    }

    /// <summary><c>RE::ActorUtils::ArmorRatingVisitorBase::ArmorRatingVisitorBase(const RE::Actor*, bool)</c></summary>
    public static OwnedValue<ActorUtilsArmorRatingVisitorBase> Create(Actor? actor, bool checkEquipped)
    {
        var result = Bindings.ActorUtilsArmorRatingVisitorBase.CreateOverload83ca81b30ddbda4a(actor?.Handle ?? 0, checkEquipped);
        return OwnedValue<ActorUtilsArmorRatingVisitorBase>.Create(result, static address => new ActorUtilsArmorRatingVisitorBase(address));
    }

    /// <summary><c>RE::ActorUtils::ArmorRatingVisitorBase::PostProcess(RE::TESBoundObject*)</c></summary>
    public void PostProcess(TESBoundObject? arg0) =>
        Bindings.ActorUtilsArmorRatingVisitorBase.PostProcess(Handle, arg0?.Handle ?? 0);

    /// <summary><c>RE::ActorUtils::ArmorRatingVisitorBase::ShouldProcess(RE::TESBoundObject*)</c></summary>
    public bool ShouldProcess(TESBoundObject? arg0) =>
        Bindings.ActorUtilsArmorRatingVisitorBase.ShouldProcess(Handle, arg0?.Handle ?? 0);

    /// <summary><c>RE::ActorUtils::ArmorRatingVisitorBase::operator()(const RE::BGSInventoryItem*, unsigned int)</c></summary>
    public long OperatorCall(BGSInventoryItem? item, uint stackID) =>
        Bindings.ActorUtilsArmorRatingVisitorBase.OperatorCall(Handle, item?.Handle ?? 0, stackID);
}
