using System.Numerics;

namespace F4Forge.World;

using F4Forge.Bridge;
using F4Forge.Forms;

public sealed partial class WorldObject
{
    /// <inheritdoc cref="Bindings.TESObjectREFR.ApplyCurrent"/>
    /// <remarks>Native arguments are linearVelocity (<c>const RE::hkVector4f&amp;</c>), angularVelocity (<c>const RE::hkVector4f&amp;</c>).</remarks>
    public bool ApplyCurrent(float deltaTime, nint linearVelocity, nint angularVelocity) =>
        Bindings.TESObjectREFR.ApplyCurrent(Handle, deltaTime, linearVelocity, angularVelocity);

    /// <inheritdoc cref="Bindings.TESObjectREFR.ApplyMovementDelta"/>
    /// <remarks>Native arguments are delta (<c>const RE::NiPoint3A&amp;</c>).</remarks>
    public unsafe void ApplyMovementDelta(float timeDelta, nint delta, Vector3 angleDelta) =>
        Bindings.TESObjectREFR.ApplyMovementDelta(Handle, timeDelta, delta, (nint)(&angleDelta));

    /// <inheritdoc cref="Bindings.TESObjectREFR.CanBeMoved"/>
    public bool CanBeMoved() =>
        Bindings.TESObjectREFR.CanBeMoved(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.ClampToGround"/>
    public bool ClampToGround() =>
        Bindings.TESObjectREFR.ClampToGround(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.DetachHavok"/>
    /// <remarks>Native arguments are obj3D (<c>RE::NiAVObject*</c>).</remarks>
    public bool DetachHavok(nint obj3D) =>
        Bindings.TESObjectREFR.DetachHavok(Handle, obj3D);

    /// <inheritdoc cref="Bindings.TESObjectREFR.DoMoveToHigh"/>
    public void DoMoveToHigh() =>
        Bindings.TESObjectREFR.DoMoveToHigh(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.DoesFloat"/>
    public bool DoesFloat() =>
        Bindings.TESObjectREFR.DoesFloat(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.ForceEditorLocation"/>
    /// <remarks>Native arguments are location (<c>RE::BGSLocation*</c>).</remarks>
    public void ForceEditorLocation(nint location) =>
        Bindings.TESObjectREFR.ForceEditorLocation(Handle, location);

    /// <inheritdoc cref="Bindings.TESObjectREFR.GetActorHeightOrRefBound"/>
    public float ActorHeightOrRefBound =>
        Bindings.TESObjectREFR.GetActorHeightOrRefBound(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.GetActorWidthOrRefDiameter"/>
    public float ActorWidthOrRefDiameter =>
        Bindings.TESObjectREFR.GetActorWidthOrRefDiameter(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.GetBoundMax"/>
    public Vector3 BoundsMax =>
        CopyVector(Bindings.TESObjectREFR.GetBoundMax(Handle));

    /// <inheritdoc cref="Bindings.TESObjectREFR.GetBoundMin"/>
    public Vector3 BoundsMin =>
        CopyVector(Bindings.TESObjectREFR.GetBoundMin(Handle));

    /// <inheritdoc cref="Bindings.TESObjectREFR.GetCurrentLocation"/>
    public GameForm? CurrentLocation =>
        GameForm.FromHandle(Bindings.TESObjectREFR.GetCurrentLocation(Handle));

    /// <inheritdoc cref="Bindings.TESObjectREFR.GetEditorLocation"/>
    public GameForm? EditorLocation =>
        GameForm.FromHandle(Bindings.TESObjectREFR.GetEditorLocationOverload389edbde93286034(Handle));

    /// <inheritdoc cref="Bindings.TESObjectREFR.GetLookingAtLocation"/>
    public Vector3 LookingAtLocation =>
        CopyVector(Bindings.TESObjectREFR.GetLookingAtLocation(Handle));

    /// <inheritdoc cref="Bindings.TESObjectREFR.GetMapMarkerData"/>
    /// <returns>Borrowed native result (<c>RE::MapMarkerData*</c>).</returns>
    public nint MapMarkerDataAddress =>
        Bindings.TESObjectREFR.GetMapMarkerData(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.GetParentCell"/>
    public GameForm? ParentCell =>
        GameForm.FromHandle(Bindings.TESObjectREFR.GetParentCell(Handle));

    /// <inheritdoc cref="Bindings.TESObjectREFR.GetPhysicsTransform"/>
    /// <remarks>Native arguments are outTransform (<c>RE::NiTransform&amp;</c>).</remarks>
    public void GetPhysicsTransform(nint outTransform) =>
        Bindings.TESObjectREFR.GetPhysicsTransform(Handle, outTransform);

    /// <inheritdoc cref="Bindings.TESObjectREFR.GetPositionX"/>
    public float PositionX =>
        Bindings.TESObjectREFR.GetPositionX(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.GetPositionY"/>
    public float PositionY =>
        Bindings.TESObjectREFR.GetPositionY(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.GetPositionZ"/>
    public float PositionZ =>
        Bindings.TESObjectREFR.GetPositionZ(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.GetRelevantWaterHeight"/>
    public float RelevantWaterHeight =>
        Bindings.TESObjectREFR.GetRelevantWaterHeight(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.GetSaveParentCell"/>
    public GameForm? SaveParentCell =>
        GameForm.FromHandle(Bindings.TESObjectREFR.GetSaveParentCell(Handle));

    /// <inheritdoc cref="Bindings.TESObjectREFR.GetStartingAngle"/>
    public Vector3 StartingAngle =>
        CopyVector(Bindings.TESObjectREFR.GetStartingAngle(Handle));

    /// <inheritdoc cref="Bindings.TESObjectREFR.GetStartingLocation"/>
    public Vector3 StartingLocation =>
        CopyVector(Bindings.TESObjectREFR.GetStartingLocation(Handle));

    /// <inheritdoc cref="Bindings.TESObjectREFR.InitHavok"/>
    public void InitHavok() =>
        Bindings.TESObjectREFR.InitHavok(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.IsInWater"/>
    public bool IsInWater =>
        Bindings.TESObjectREFR.IsInWater(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.IsReadyForAttach"/>
    public unsafe bool IsReadyForAttach(int priority) =>
        Bindings.TESObjectREFR.IsReadyForAttach(Handle, (nint)(&priority));

    /// <inheritdoc cref="Bindings.TESObjectREFR.MoveHavok"/>
    public void MoveHavok(bool forceRec) =>
        Bindings.TESObjectREFR.MoveHavok(Handle, forceRec);

    /// <inheritdoc cref="Bindings.TESObjectREFR.MoveRefToNewSpace"/>
    /// <remarks>Native arguments are interior (<c>RE::TESObjectCELL*</c>), world (<c>RE::TESWorldSpace*</c>).</remarks>
    public void MoveRefToNewSpace(nint interior, nint world) =>
        Bindings.TESObjectREFR.MoveRefToNewSpace(Handle, interior, world);

    /// <inheritdoc cref="Bindings.TESObjectREFR.OnAddCellPerformQueueReference"/>
    /// <remarks>Native arguments are cell (<c>RE::TESObjectCELL&amp;</c>).</remarks>
    public bool OnAddCellPerformQueueReference(nint cell) =>
        Bindings.TESObjectREFR.OnAddCellPerformQueueReference(Handle, cell);

    /// <inheritdoc cref="Bindings.TESObjectREFR.ProcessInWater"/>
    /// <remarks>Native arguments are bodyID (<c>RE::hknpBodyId</c>).</remarks>
    public bool ProcessInWater(nint bodyID, float waterHeight, float deltaTime) =>
        Bindings.TESObjectREFR.ProcessInWater(Handle, bodyID, waterHeight, deltaTime);

    /// <inheritdoc cref="Bindings.TESObjectREFR.SetAngleOnReference"/>
    public unsafe void SetAngleOnReference(Vector3 point) =>
        Bindings.TESObjectREFR.SetAngleOnReference(Handle, (nint)(&point));

    /// <inheritdoc cref="Bindings.TESObjectREFR.SetMovementComplete"/>
    public void SetMovementComplete(bool complete) =>
        Bindings.TESObjectREFR.SetMovementComplete(Handle, complete);

    /// <inheritdoc cref="Bindings.TESObjectREFR.SetParentCell"/>
    /// <remarks>Native arguments are cell (<c>RE::TESObjectCELL*</c>).</remarks>
    public void SetParentCell(nint cell) =>
        Bindings.TESObjectREFR.SetParentCell(Handle, cell);

    /// <inheritdoc cref="Bindings.TESObjectREFR.SetScale"/>
    public void SetScale(float scale) =>
        Bindings.TESObjectREFR.SetScale(Handle, scale);

    /// <inheritdoc cref="Bindings.TESObjectREFR.SetStartingPosition"/>
    public unsafe void SetStartingPosition(Vector3 position) =>
        Bindings.TESObjectREFR.SetStartingPosition(Handle, (nint)(&position));

    /// <inheritdoc cref="Bindings.TESObjectREFR.TryMoveToMiddleLow"/>
    public void TryMoveToMiddleLow() =>
        Bindings.TESObjectREFR.TryMoveToMiddleLow(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.Update3DPosition"/>
    public void Update3DPosition(bool warp) =>
        Bindings.TESObjectREFR.Update3DPosition(Handle, warp);

    /// <inheritdoc cref="Bindings.TESObjectREFR.UpdateDynamicNavmesh"/>
    public void UpdateDynamicNavmesh(bool active) =>
        Bindings.TESObjectREFR.UpdateDynamicNavmesh(Handle, active);
}
