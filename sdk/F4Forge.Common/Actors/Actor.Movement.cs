namespace F4Forge.Actors;

using F4Forge.Bridge;
using F4Forge.World;
using System.Numerics;

public sealed partial record Actor
{
    /// <inheritdoc cref="Bindings.Actor.CalculateLOSLocation"/>
    public Vector3 CalculateLOSLocation(SightLocation location) =>
        WorldObject.CopyVector(Bindings.Actor.CalculateLOSLocation(Handle, (int)location));

    /// <inheritdoc cref="Bindings.Actor.CreateActorMover"/>
    public void CreateActorMover() =>
        Bindings.Actor.CreateActorMover(Handle);

    /// <inheritdoc cref="Bindings.Actor.CreateMovementController"/>
    public void CreateMovementController() =>
        Bindings.Actor.CreateMovementController(Handle);

    /// <inheritdoc cref="Bindings.Actor.DestroyActorMover"/>
    public void DestroyActorMover() =>
        Bindings.Actor.DestroyActorMover(Handle);

    /// <inheritdoc cref="Bindings.Actor.GetClosestBone"/>
    public unsafe nint GetClosestBone(Vector3 impactLocation, Vector3 movementDirection) =>
        Bindings.Actor.GetClosestBone(Handle, (nint)(&impactLocation), (nint)(&movementDirection));

    /// <inheritdoc cref="Bindings.Actor.GetCollisionFilter"/>
    /// <returns>An owned native value. Dispose it on the appropriate engine thread.</returns>
    public NativeValue GetCollisionFilter() =>
        Bindings.Actor.GetCollisionFilter(Handle);

    /// <inheritdoc cref="Bindings.Actor.GetCurrentCollisionGroup"/>
    public uint CurrentCollisionGroup =>
        Bindings.Actor.GetCurrentCollisionGroup(Handle);

    /// <inheritdoc cref="Bindings.Actor.GetCurrentEyeLevel"/>
    public float CurrentEyeLevel =>
        Bindings.Actor.GetCurrentEyeLevel(Handle);

    /// <inheritdoc cref="Bindings.Actor.GetDesiredSpeed"/>
    public float DesiredSpeed =>
        Bindings.Actor.GetDesiredSpeed(Handle);

    /// <inheritdoc cref="Bindings.Actor.GetEyeHeading"/>
    public float EyeHeading =>
        Bindings.Actor.GetEyeHeading(Handle);

    /// <inheritdoc cref="Bindings.Actor.GetHeading"/>
    public float Heading =>
        Bindings.Actor.GetHeading(Handle);

    /// <inheritdoc cref="Bindings.Actor.GetMountHandle"/>
    /// <returns>An owned native value. Dispose it on the appropriate engine thread.</returns>
    public NativeValue GetMountHandle() =>
        Bindings.Actor.GetMountHandle(Handle);

    /// <inheritdoc cref="Bindings.Actor.IsAtPoint"/>
    public unsafe bool IsAtPoint(Vector3 point, float radius, bool expandRadius, bool alwaysTestHeight) =>
        Bindings.Actor.IsAtPoint(Handle, (nint)(&point), radius, expandRadius, alwaysTestHeight);

    /// <inheritdoc cref="Bindings.Actor.IsJumping"/>
    public bool IsJumping =>
        Bindings.Actor.IsJumping(Handle);

    /// <inheritdoc cref="Bindings.Actor.IsPathValid"/>
    public bool IsPathValid =>
        Bindings.Actor.IsPathValid(Handle);

    /// <inheritdoc cref="Bindings.Actor.IsPathing"/>
    public bool IsPathing =>
        Bindings.Actor.IsPathing(Handle);

    /// <inheritdoc cref="Bindings.Actor.IsPathingComplete"/>
    public bool IsPathingComplete =>
        Bindings.Actor.IsPathingComplete(Handle);

    /// <inheritdoc cref="Bindings.Actor.IsSneaking"/>
    public bool IsSneaking =>
        Bindings.Actor.IsSneaking(Handle);

    /// <inheritdoc cref="Bindings.Actor.Move"/>
    public unsafe nint Move(float deltaTime, Vector3 deltaPos, bool defer) =>
        Bindings.Actor.Move(Handle, deltaTime, (nint)(&deltaPos), defer);

    /// <inheritdoc cref="Bindings.Actor.PotentiallyFixRagdollState"/>
    public void PotentiallyFixRagdollState() =>
        Bindings.Actor.PotentiallyFixRagdollState(Handle);

    /// <inheritdoc cref="Bindings.Actor.PutActorInChairBedQuick"/>
    /// <remarks>Native arguments: furniture — RE::TESObjectREFR*. Addresses are borrowed for the call.</remarks>
    public bool PutActorInChairBedQuick(nint furniture, uint index) =>
        Bindings.Actor.PutActorInChairBedQuick(Handle, furniture, index);

    /// <inheritdoc cref="Bindings.Actor.PutActorOnMountQuick"/>
    public bool PutActorOnMountQuick() =>
        Bindings.Actor.PutActorOnMountQuick(Handle);

    /// <inheritdoc cref="Bindings.Actor.QLastRiddenMount"/>
    /// <returns>An owned native value. Dispose it on the appropriate engine thread.</returns>
    public NativeValue GetLastRiddenMount() =>
        Bindings.Actor.QLastRiddenMount(Handle);

    /// <inheritdoc cref="Bindings.Actor.ResetHavokPhysics"/>
    public void ResetHavokPhysics() =>
        Bindings.Actor.ResetHavokPhysics(Handle);

    /// <inheritdoc cref="Bindings.Actor.SetActorStartingPosition"/>
    public void SetActorStartingPosition() =>
        Bindings.Actor.SetActorStartingPosition(Handle);

    /// <inheritdoc cref="Bindings.Actor.SetAvoidanceDisabled"/>
    public void SetAvoidanceDisabled(bool disabled) =>
        Bindings.Actor.SetAvoidanceDisabled(Handle, disabled);

    /// <inheritdoc cref="Bindings.Actor.SetHeading"/>
    public void SetHeading(float angle) =>
        Bindings.Actor.SetHeading(Handle, angle);

    /// <inheritdoc cref="Bindings.Actor.SetLastRiddenMount"/>
    /// <remarks>Native arguments: mount — RE::BSPointerHandle&lt;RE::Actor, RE::BSUntypedPointerHandle&lt;&gt;&gt;. Addresses are borrowed for the call.</remarks>
    public void SetLastRiddenMount(nint mount) =>
        Bindings.Actor.SetLastRiddenMount(Handle, mount);

    /// <inheritdoc cref="Bindings.Actor.SetPosition"/>
    public unsafe void SetPosition(Vector3 pos, bool updateCharController) =>
        Bindings.Actor.SetPosition(Handle, (nint)(&pos), updateCharController);

    /// <inheritdoc cref="Bindings.Actor.SetSneaking"/>
    public bool SetSneaking(bool sneaking) =>
        Bindings.Actor.SetSneaking(Handle, sneaking);

    /// <inheritdoc cref="Bindings.Actor.ShouldRespondToActorCollision"/>
    /// <remarks>Native arguments: collision — const RE::MovementMessageActorCollision&amp;; otherActor — const RE::BSPointerHandleSmartPointer&lt;RE::BSPointerHandleManagerInterface&lt;RE::Actor, RE::HandleManager&gt;&gt; &amp;. Addresses are borrowed for the call.</remarks>
    public bool ShouldRespondToActorCollision(nint collision, nint otherActor) =>
        Bindings.Actor.ShouldRespondToActorCollision(Handle, collision, otherActor);

    /// <inheritdoc cref="Bindings.Actor.UpdateActor3DPosition"/>
    public void UpdateActor3DPosition() =>
        Bindings.Actor.UpdateActor3DPosition(Handle);

    /// <inheritdoc cref="Bindings.Actor.UpdateCharacterControllerSimulationSettings"/>
    /// <remarks>Native arguments: charController — RE::bhkCharacterController&amp;. Addresses are borrowed for the call.</remarks>
    public void UpdateCharacterControllerSimulationSettings(nint charController) =>
        Bindings.Actor.UpdateCharacterControllerSimulationSettings(Handle, charController);

    /// <inheritdoc cref="Bindings.Actor.UpdateMotionDrivenState"/>
    public void UpdateMotionDrivenState() =>
        Bindings.Actor.UpdateMotionDrivenState(Handle);

    /// <inheritdoc cref="Bindings.Actor.UpdateSprinting"/>
    public void UpdateSprinting() =>
        Bindings.Actor.UpdateSprinting(Handle);

    /// <inheritdoc cref="Bindings.Actor.ValidateNewPath"/>
    /// <remarks>Native arguments: newPathMessage — const RE::MovementMessageNewPath&amp;. Addresses are borrowed for the call.</remarks>
    public void ValidateNewPath(nint newPathMessage) =>
        Bindings.Actor.ValidateNewPath(Handle, newPathMessage);
}
