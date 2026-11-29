namespace F4Forge.AI;

using F4Forge.Actors;
using F4Forge.Animation;
using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Dialogue;
using F4Forge.Geometry;
using F4Forge.Handles;
using F4Forge.Inventory;
using F4Forge.World;

/// <summary>Typed view of <c>RE::AIProcess</c>.</summary>
public sealed class AIProcess : CommonLibObject
{
    internal AIProcess(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static AIProcess? FromHandle(nint address) => address == 0 ? null : new AIProcess(address);

    /// <summary><c>RE::AIProcess::AddToProcedureIndexRunning(RE::Actor*, int)</c></summary>
    public void AddToProcedureIndexRunning(Actor? actor, int number) =>
        Bindings.AIProcess.AddToProcedureIndexRunning(Handle, actor?.Handle ?? 0, number);

    /// <summary><c>RE::AIProcess::ComputeLastTimeProcessed()</c></summary>
    public void ComputeLastTimeProcessed() =>
        Bindings.AIProcess.ComputeLastTimeProcessed(Handle);

    /// <summary><c>RE::AIProcess::GetActorLightLevel()</c></summary>
    public float GetActorLightLevel() =>
        Bindings.AIProcess.GetActorLightLevel(Handle);

    /// <summary><c>RE::AIProcess::GetCommandType()</c></summary>
    public int GetCommandType() =>
        Bindings.AIProcess.GetCommandType(Handle);

    /// <summary><c>RE::AIProcess::GetCurrentAmmo(RE::BGSEquipIndex) const</c></summary>
    public TESAmmo? GetCurrentAmmo(nint equipIndex)
    {
        var result = Bindings.AIProcess.GetCurrentAmmo(Handle, equipIndex);
        return ShareLifetime(TESAmmo.FromHandle(result));
    }

    /// <summary><c>RE::AIProcess::GetOccupiedFurniture()</c></summary>
    public OwnedValue<WorldReferenceHandle> GetOccupiedFurniture()
    {
        var result = Bindings.AIProcess.GetOccupiedFurniture(Handle);
        return OwnedValue<WorldReferenceHandle>.Create(result, static address => new WorldReferenceHandle(address));
    }

    /// <summary><c>RE::AIProcess::IsWeaponSubgraphFinishedLoading(const RE::Actor&amp;)</c></summary>
    public bool IsWeaponSubgraphFinishedLoading(Actor actor)
    {
        ArgumentNullException.ThrowIfNull(actor);

        return Bindings.AIProcess.IsWeaponSubgraphFinishedLoading(Handle, actor.Handle);
    }

    /// <summary><c>RE::AIProcess::KnockExplosion(RE::Actor*, const RE::NiPoint3&amp;, float)</c></summary>
    public void KnockExplosion(Actor? actor, NiPoint3 location, float magnitude)
    {
        ArgumentNullException.ThrowIfNull(location);

        Bindings.AIProcess.KnockExplosion(Handle, actor?.Handle ?? 0, location.Handle, magnitude);
    }

    /// <summary><c>RE::AIProcess::PlayIdle(RE::Actor&amp;, RE::TESIdleForm*, RE::TESObjectREFR*)</c></summary>
    public bool PlayIdle(Actor actor, TESIdleForm? idle, TESObjectREFR? target)
    {
        ArgumentNullException.ThrowIfNull(actor);

        return Bindings.AIProcess.PlayIdle(Handle, actor.Handle, idle?.Handle ?? 0, target?.Handle ?? 0);
    }

    /// <summary><c>RE::AIProcess::ProcessGreet(RE::Actor*, RE::DIALOGUE_TYPE, RE::DIALOGUE_SUBTYPE, RE::TESObjectREFR*, RE::BGSDialogueBranch*, bool, bool, bool, bool)</c></summary>
    public bool ProcessGreet(
        Actor? actor,
        int type,
        int subType,
        TESObjectREFR? target,
        BGSDialogueBranch? branch,
        bool forceSub,
        bool stop,
        bool que,
        bool sayCallback) =>
        Bindings.AIProcess.ProcessGreet(
            Handle,
            actor?.Handle ?? 0,
            type,
            subType,
            target?.Handle ?? 0,
            branch?.Handle ?? 0,
            forceSub,
            stop,
            que,
            sayCallback);

    /// <summary><c>RE::AIProcess::RequestLoadAnimationsForWeaponChange(RE::Actor&amp;)</c></summary>
    public bool RequestLoadAnimationsForWeaponChange(Actor actor)
    {
        ArgumentNullException.ThrowIfNull(actor);

        return Bindings.AIProcess.RequestLoadAnimationsForWeaponChange(Handle, actor.Handle);
    }

    /// <summary><c>RE::AIProcess::SetActorsDetectionEvent(RE::Actor*, const RE::NiPoint3&amp;, int, RE::TESObjectREFR*)</c></summary>
    public void SetActorsDetectionEvent(Actor? actor, NiPoint3 location, int soundLevel, TESObjectREFR? refr)
    {
        ArgumentNullException.ThrowIfNull(location);

        Bindings.AIProcess.SetActorsDetectionEvent(Handle, actor?.Handle ?? 0, location.Handle, soundLevel, refr?.Handle ?? 0);
    }

    /// <summary><c>RE::AIProcess::SetCommandType(RE::COMMAND_TYPE)</c></summary>
    public void SetCommandType(int type) =>
        Bindings.AIProcess.SetCommandType(Handle, type);

    /// <summary><c>RE::AIProcess::SetCurrentAmmo(RE::BGSEquipIndex, RE::TESAmmo*)</c></summary>
    public void SetCurrentAmmo(nint equipIndex, TESAmmo? ammo) =>
        Bindings.AIProcess.SetCurrentAmmo(Handle, equipIndex, ammo?.Handle ?? 0);

    /// <summary><c>RE::AIProcess::SetEquippedItem(RE::Actor*, const RE::BGSObjectInstance&amp;, const RE::BGSEquipSlot*)</c></summary>
    public void SetEquippedItem(Actor? actor, BGSObjectInstance instance, BGSEquipSlot? slot)
    {
        ArgumentNullException.ThrowIfNull(instance);

        Bindings.AIProcess.SetEquippedItem(Handle, actor?.Handle ?? 0, instance.Handle, slot?.Handle ?? 0);
    }

    /// <summary><c>RE::AIProcess::SetRunOncePackage(RE::TESPackage*, RE::Actor*)</c></summary>
    public void SetRunOncePackage(TESPackage? package, Actor? actor) =>
        Bindings.AIProcess.SetRunOncePackage(Handle, package?.Handle ?? 0, actor?.Handle ?? 0);

    /// <summary><c>RE::AIProcess::SetWeaponBonesCulled(const RE::Actor&amp;, bool, RE::WEAPON_CULL_TYPE)</c></summary>
    public bool SetWeaponBonesCulled(Actor actor, bool stateToSet, int weaponCullType)
    {
        ArgumentNullException.ThrowIfNull(actor);

        return Bindings.AIProcess.SetWeaponBonesCulled(Handle, actor.Handle, stateToSet, weaponCullType);
    }

    /// <summary><c>RE::AIProcess::SetupSpecialIdle(RE::Actor&amp;, RE::DEFAULT_OBJECT, RE::TESIdleForm*, bool, RE::TESObjectREFR*)</c></summary>
    public bool SetupSpecialIdle(
        Actor actor,
        int defaultObject,
        TESIdleForm? idle,
        bool testConditions,
        TESObjectREFR? targetOverride)
    {
        ArgumentNullException.ThrowIfNull(actor);

        return Bindings.AIProcess.SetupSpecialIdle(
            Handle,
            actor.Handle,
            defaultObject,
            idle?.Handle ?? 0,
            testConditions,
            targetOverride?.Handle ?? 0);
    }

    /// <summary><c>RE::AIProcess::StopCurrentIdle(RE::Actor*, bool, bool)</c></summary>
    public void StopCurrentIdle(Actor? actor, bool instant, bool killFlavor) =>
        Bindings.AIProcess.StopCurrentIdle(Handle, actor?.Handle ?? 0, instant, killFlavor);
}
