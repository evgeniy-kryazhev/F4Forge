namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::bhkCharacterController</c>.</summary>
public sealed class BhkCharacterController : CommonLibObject
{
    internal BhkCharacterController(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BhkCharacterController? FromHandle(nint address) => address == 0 ? null : new BhkCharacterController(address);

    /// <summary><c>RE::bhkCharacterController::AddPhysicsStepSubscriptionsImpl()</c></summary>
    public bool AddPhysicsStepSubscriptionsImpl() =>
        Bindings.BhkCharacterController.AddPhysicsStepSubscriptionsImpl(Handle);

    /// <summary><c>RE::bhkCharacterController::ApplyMoveImmediately()</c></summary>
    public void ApplyMoveImmediately() =>
        Bindings.BhkCharacterController.ApplyMoveImmediately(Handle);

    /// <summary><c>RE::bhkCharacterController::CheckPenetrationImpl()</c></summary>
    public bool CheckPenetrationImpl() =>
        Bindings.BhkCharacterController.CheckPenetrationImpl(Handle);

    /// <summary><c>RE::bhkCharacterController::CheckSupportImpl()</c></summary>
    public void CheckSupportImpl() =>
        Bindings.BhkCharacterController.CheckSupportImpl(Handle);

    /// <summary><c>RE::bhkCharacterController::ClearCollectorDataImpl()</c></summary>
    public void ClearCollectorDataImpl() =>
        Bindings.BhkCharacterController.ClearCollectorDataImpl(Handle);

    /// <summary><c>RE::bhkCharacterController::ClearPreviousStepCachedDataImpl()</c></summary>
    public void ClearPreviousStepCachedDataImpl() =>
        Bindings.BhkCharacterController.ClearPreviousStepCachedDataImpl(Handle);

    /// <summary><c>RE::bhkCharacterController::FinishMoveImpl(const RE::MoveData&amp;)</c></summary>
    public void FinishMoveImpl(nint moveData) =>
        Bindings.BhkCharacterController.FinishMoveImpl(Handle, moveData);

    /// <summary><c>RE::bhkCharacterController::GetBodyIdImpl() const</c></summary>
    public NativeValue GetBodyIdImpl() =>
        Bindings.BhkCharacterController.GetBodyIdImpl(Handle);

    /// <summary><c>RE::bhkCharacterController::GetBodyImpl() const</c></summary>
    public nint GetBodyImpl() =>
        Bindings.BhkCharacterController.GetBodyImpl(Handle);

    /// <summary><c>RE::bhkCharacterController::GetCurrentCollisionsImpl(RE::BSTArray&lt;const RE::hknpBody *, RE::BSScrapArrayAllocator&gt; &amp;)</c></summary>
    public bool GetCurrentCollisionsImpl(nint cols) =>
        Bindings.BhkCharacterController.GetCurrentCollisionsImpl(Handle, cols);

    /// <summary><c>RE::bhkCharacterController::GetKeepDistanceImpl() const</c></summary>
    public float GetKeepDistanceImpl() =>
        Bindings.BhkCharacterController.GetKeepDistanceImpl(Handle);

    /// <summary><c>RE::bhkCharacterController::GetLinearVelocityImpl(RE::hkVector4f&amp;) const</c></summary>
    public void GetLinearVelocityImpl(HkVector4f linVel)
    {
        ArgumentNullException.ThrowIfNull(linVel);

        Bindings.BhkCharacterController.GetLinearVelocityImpl(Handle, linVel.Handle);
    }

    /// <summary><c>RE::bhkCharacterController::GetPositionImpl(RE::hkVector4f&amp;, bool) const</c></summary>
    public void GetPositionImpl(HkVector4f pos, bool applyCenterOffset)
    {
        ArgumentNullException.ThrowIfNull(pos);

        Bindings.BhkCharacterController.GetPositionImpl(Handle, pos.Handle, applyCenterOffset);
    }

    /// <summary><c>RE::bhkCharacterController::GetPredictedPositionImpl(RE::hkVector4f&amp;, bool) const</c></summary>
    public void GetPredictedPositionImpl(HkVector4f pos, bool applyCenterOffset)
    {
        ArgumentNullException.ThrowIfNull(pos);

        Bindings.BhkCharacterController.GetPredictedPositionImpl(Handle, pos.Handle, applyCenterOffset);
    }

    /// <summary><c>RE::bhkCharacterController::GetTransformImpl(RE::hkTransformf&amp;) const</c></summary>
    public void GetTransformImpl(HkTransformf transform)
    {
        ArgumentNullException.ThrowIfNull(transform);

        Bindings.BhkCharacterController.GetTransformImpl(Handle, transform.Handle);
    }

    /// <summary><c>RE::bhkCharacterController::GetVDBAlpha() const</c></summary>
    public float GetVDBAlpha() =>
        Bindings.BhkCharacterController.GetVDBAlpha(Handle);

    /// <summary><c>RE::bhkCharacterController::GetWorldImpl() const</c></summary>
    public BhkWorld? GetWorldImpl()
    {
        var result = Bindings.BhkCharacterController.GetWorldImpl(Handle);
        return ShareLifetime(BhkWorld.FromHandle(result));
    }

    /// <summary><c>RE::bhkCharacterController::HasPhysicsStepSubscriptionsImpl() const</c></summary>
    public bool HasPhysicsStepSubscriptionsImpl() =>
        Bindings.BhkCharacterController.HasPhysicsStepSubscriptionsImpl(Handle);

    /// <summary><c>RE::bhkCharacterController::InitPhysicsSystemImpl(const RE::bhkCharacterControllerCinfo&amp;)</c></summary>
    public void InitPhysicsSystemImpl(nint info) =>
        Bindings.BhkCharacterController.InitPhysicsSystemImpl(Handle, info);

    /// <summary><c>RE::bhkCharacterController::IntegrateStepImpl(RE::BSTArray&lt;RE::NiPointer&lt;RE::bhkNPCollisionObject&gt;, RE::BSTArrayHeapAllocator&gt; *)</c></summary>
    public bool IntegrateStepImpl(nint deferredReleaseColObjs) =>
        Bindings.BhkCharacterController.IntegrateStepImpl(Handle, deferredReleaseColObjs);

    /// <summary><c>RE::bhkCharacterController::Jump(float)</c></summary>
    public void Jump(float height) =>
        Bindings.BhkCharacterController.Jump(Handle, height);

    /// <summary><c>RE::bhkCharacterController::RemovePhysicsStepSubscriptionsImpl()</c></summary>
    public bool RemovePhysicsStepSubscriptionsImpl() =>
        Bindings.BhkCharacterController.RemovePhysicsStepSubscriptionsImpl(Handle);

    /// <summary><c>RE::bhkCharacterController::RotateImpl(const RE::hkTransformf&amp;, bool)</c></summary>
    public void RotateImpl(HkTransformf transf, bool forceWarp)
    {
        ArgumentNullException.ThrowIfNull(transf);

        Bindings.BhkCharacterController.RotateImpl(Handle, transf.Handle, forceWarp);
    }

    /// <summary><c>RE::bhkCharacterController::SendEventOnNonSupportContactsImpl(RE::BSTEventSink&lt;RE::bhkNonSupportContactEvent&gt; &amp;, bool)</c></summary>
    public void SendEventOnNonSupportContactsImpl(nint sink, bool receiveEvent) =>
        Bindings.BhkCharacterController.SendEventOnNonSupportContactsImpl(Handle, sink, receiveEvent);

    /// <summary><c>RE::bhkCharacterController::SetLinearVelocityImpl(const RE::hkVector4f&amp;)</c></summary>
    public void SetLinearVelocityImpl(HkVector4f linVel)
    {
        ArgumentNullException.ThrowIfNull(linVel);

        Bindings.BhkCharacterController.SetLinearVelocityImpl(Handle, linVel.Handle);
    }

    /// <summary><c>RE::bhkCharacterController::SetPositionImpl(const RE::hkVector4f&amp;, bool, bool)</c></summary>
    public void SetPositionImpl(HkVector4f pos, bool applyCenterOffset, bool forceWarp)
    {
        ArgumentNullException.ThrowIfNull(pos);

        Bindings.BhkCharacterController.SetPositionImpl(Handle, pos.Handle, applyCenterOffset, forceWarp);
    }

    /// <summary><c>RE::bhkCharacterController::SetShapeImpl(RE::hknpShape*, const RE::hkVector4f&amp;)</c></summary>
    public bool SetShapeImpl(HknpShape? shape, HkVector4f arg1)
    {
        ArgumentNullException.ThrowIfNull(arg1);

        return Bindings.BhkCharacterController.SetShapeImpl(Handle, shape?.Handle ?? 0, arg1.Handle);
    }

    /// <summary><c>RE::bhkCharacterController::SetTransformImpl(const RE::hkTransformf&amp;)</c></summary>
    public void SetTransformImpl(HkTransformf transform)
    {
        ArgumentNullException.ThrowIfNull(transform);

        Bindings.BhkCharacterController.SetTransformImpl(Handle, transform.Handle);
    }

    /// <summary><c>RE::bhkCharacterController::SetWorldImpl(RE::bhkWorld*)</c></summary>
    public void SetWorldImpl(BhkWorld? newWorld) =>
        Bindings.BhkCharacterController.SetWorldImpl(Handle, newWorld?.Handle ?? 0);

    /// <summary>Enables SDK notifications from this live source. Call on its notifying thread.</summary>
    public void ObserveBhkCharacterMoveFinishEvent() =>
        Events.BhkCharacterMoveFinishEvent.ObserveBhkCharacterController(Handle);

    /// <summary>Enables SDK notifications from this live source. Call on its notifying thread.</summary>
    public void ObserveBhkCharacterStateChangeEvent() =>
        Events.BhkCharacterStateChangeEvent.ObserveBhkCharacterController(Handle);

    /// <summary>Enables SDK notifications from this live source. Call on its notifying thread.</summary>
    public void ObserveBhkNonSupportContactEvent() =>
        Events.BhkNonSupportContactEvent.ObserveBhkCharacterController(Handle);
}
