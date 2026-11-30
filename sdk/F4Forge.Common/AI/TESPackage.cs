namespace F4Forge.AI;

using F4Forge.Actors;
using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::TESPackage</c>.</summary>
public sealed class TESPackage : CommonLibObject, IGameForm<TESPackage>
{
    internal TESPackage(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TESPackage? FromHandle(nint address) => address == 0 ? null : new TESPackage(address);

    /// <summary>Views the same native address as its primary TESForm base subobject.</summary>
    public TESForm AsTESForm() => ShareLifetime(new TESForm(Handle));

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary>The native form record type used for typed game and mod lookup.</summary>
    public static int FormTypeId => 0x52;

    /// <summary><c>RE::TESPackage::IsActorAtLocation(RE::Actor*, bool, float, bool)</c></summary>
    public bool IsActorAtLocation(Actor? ctor, bool ignoredistance, float extraRadius, bool infurniture) =>
        Bindings.TESPackage.IsActorAtLocation(Handle, ctor?.Handle ?? 0, ignoredistance, extraRadius, infurniture);

    /// <summary><c>RE::TESPackage::IsActorAtRefTarget(RE::Actor*, int)</c></summary>
    public bool IsActorAtRefTarget(Actor? mobileObject, int extraRadius) =>
        Bindings.TESPackage.IsActorAtRefTarget(Handle, mobileObject?.Handle ?? 0, extraRadius);

    /// <summary><c>RE::TESPackage::IsActorAtSecondLocation(RE::Actor*, RE::Actor*, bool, float, bool)</c></summary>
    public bool IsActorAtSecondLocation(
        Actor? mobileObject,
        Actor? packageowner,
        bool ignoredistance,
        float otherRadius,
        bool bInfurniture) =>
        Bindings.TESPackage.IsActorAtSecondLocation(
            Handle,
            mobileObject?.Handle ?? 0,
            packageowner?.Handle ?? 0,
            ignoredistance,
            otherRadius,
            bInfurniture);

    /// <summary><c>RE::TESPackage::IsPackageOwner(RE::Actor*)</c></summary>
    public bool IsPackageOwner(Actor? arg0) =>
        Bindings.TESPackage.IsPackageOwner(Handle, arg0?.Handle ?? 0);

    /// <summary><c>RE::TESPackage::IsTargetAtLocation(RE::Actor*, int)</c></summary>
    public bool IsTargetAtLocation(Actor? actor, int extraRadius) =>
        Bindings.TESPackage.IsTargetAtLocation(Handle, actor?.Handle ?? 0, extraRadius);
}
