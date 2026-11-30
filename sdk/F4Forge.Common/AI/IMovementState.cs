namespace F4Forge.AI;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Geometry;

/// <summary>Typed view of <c>RE::IMovementState</c>.</summary>
public sealed class IMovementState : CommonLibObject
{
    internal IMovementState(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static IMovementState? FromHandle(nint address) => address == 0 ? null : new IMovementState(address);

    /// <summary><c>RE::IMovementState::DoCanRotate() const</c></summary>
    public bool DoCanRotate() =>
        Bindings.IMovementState.DoCanRotate(Handle);

    /// <summary><c>RE::IMovementState::DoGetAnimationSpeed() const</c></summary>
    public float DoGetAnimationSpeed() =>
        Bindings.IMovementState.DoGetAnimationSpeed(Handle);

    /// <summary><c>RE::IMovementState::DoGetCharacterState() const</c></summary>
    public int DoGetCharacterState() =>
        Bindings.IMovementState.DoGetCharacterState(Handle);

    /// <summary><c>RE::IMovementState::DoGetCollisionFilter() const</c></summary>
    public uint DoGetCollisionFilter() =>
        Bindings.IMovementState.DoGetCollisionFilter(Handle);

    /// <summary><c>RE::IMovementState::DoGetCurrentMaxSpeeds(RE::Movement::MaxSpeeds &amp;) const</c></summary>
    public bool DoGetCurrentMaxSpeeds(nint retMaxSpeeds) =>
        Bindings.IMovementState.DoGetCurrentMaxSpeeds(Handle, retMaxSpeeds);

    /// <summary><c>RE::IMovementState::DoGetCurrentSpeed() const</c></summary>
    public float DoGetCurrentSpeed() =>
        Bindings.IMovementState.DoGetCurrentSpeed(Handle);

    /// <summary><c>RE::IMovementState::DoGetDefaultMovementParameters() const</c></summary>
    public nint DoGetDefaultMovementParameters() =>
        Bindings.IMovementState.DoGetDefaultMovementParameters(Handle);

    /// <summary><c>RE::IMovementState::DoGetEulerAngles(RE::NiPoint3&amp;) const</c></summary>
    public void DoGetEulerAngles(NiPoint3 retAngles)
    {
        ArgumentNullException.ThrowIfNull(retAngles);

        Bindings.IMovementState.DoGetEulerAngles(Handle, retAngles.Handle);
    }

    /// <summary><c>RE::IMovementState::DoGetFaceTargetAllowRoll() const</c></summary>
    public bool DoGetFaceTargetAllowRoll() =>
        Bindings.IMovementState.DoGetFaceTargetAllowRoll(Handle);

    /// <summary><c>RE::IMovementState::DoGetFaceTargetSource(RE::NiPoint3&amp;, RE::NiPoint3&amp;) const</c></summary>
    public void DoGetFaceTargetSource(NiPoint3 location, NiPoint3 orientation)
    {
        ArgumentNullException.ThrowIfNull(location);
        ArgumentNullException.ThrowIfNull(orientation);

        Bindings.IMovementState.DoGetFaceTargetSource(Handle, location.Handle, orientation.Handle);
    }

    /// <summary><c>RE::IMovementState::DoGetFlightAngleGain() const</c></summary>
    public float DoGetFlightAngleGain() =>
        Bindings.IMovementState.DoGetFlightAngleGain(Handle);

    /// <summary><c>RE::IMovementState::DoGetLocation(RE::NiPoint3&amp;) const</c></summary>
    public void DoGetLocation(NiPoint3 retLocation)
    {
        ArgumentNullException.ThrowIfNull(retLocation);

        Bindings.IMovementState.DoGetLocation(Handle, retLocation.Handle);
    }

    /// <summary><c>RE::IMovementState::DoGetLookingHeight() const</c></summary>
    public float DoGetLookingHeight() =>
        Bindings.IMovementState.DoGetLookingHeight(Handle);

    /// <summary><c>RE::IMovementState::DoGetLookingLocation(RE::NiPoint3&amp;) const</c></summary>
    public void DoGetLookingLocation(NiPoint3 location)
    {
        ArgumentNullException.ThrowIfNull(location);

        Bindings.IMovementState.DoGetLookingLocation(Handle, location.Handle);
    }

    /// <summary><c>RE::IMovementState::DoGetMaxAngles(RE::NiPoint3&amp;) const</c></summary>
    public void DoGetMaxAngles(NiPoint3 maxAngles)
    {
        ArgumentNullException.ThrowIfNull(maxAngles);

        Bindings.IMovementState.DoGetMaxAngles(Handle, maxAngles.Handle);
    }

    /// <summary><c>RE::IMovementState::DoGetMovementHeight() const</c></summary>
    public float DoGetMovementHeight() =>
        Bindings.IMovementState.DoGetMovementHeight(Handle);

    /// <summary><c>RE::IMovementState::DoGetMovementLength() const</c></summary>
    public float DoGetMovementLength() =>
        Bindings.IMovementState.DoGetMovementLength(Handle);

    /// <summary><c>RE::IMovementState::DoGetMovementPitch() const</c></summary>
    public float DoGetMovementPitch() =>
        Bindings.IMovementState.DoGetMovementPitch(Handle);

    /// <summary><c>RE::IMovementState::DoGetMovementRadius() const</c></summary>
    public float DoGetMovementRadius() =>
        Bindings.IMovementState.DoGetMovementRadius(Handle);

    /// <summary><c>RE::IMovementState::DoGetMovementRotation(RE::NiPoint3&amp;) const</c></summary>
    public void DoGetMovementRotation(NiPoint3 retMovementRotation)
    {
        ArgumentNullException.ThrowIfNull(retMovementRotation);

        Bindings.IMovementState.DoGetMovementRotation(Handle, retMovementRotation.Handle);
    }

    /// <summary><c>RE::IMovementState::DoGetMovementSpeed() const</c></summary>
    public float DoGetMovementSpeed() =>
        Bindings.IMovementState.DoGetMovementSpeed(Handle);

    /// <summary><c>RE::IMovementState::DoGetMovementWidth() const</c></summary>
    public float DoGetMovementWidth() =>
        Bindings.IMovementState.DoGetMovementWidth(Handle);

    /// <summary><c>RE::IMovementState::DoGetNumericID() const</c></summary>
    public uint DoGetNumericID() =>
        Bindings.IMovementState.DoGetNumericID(Handle);

    /// <summary><c>RE::IMovementState::DoGetPathingLocation(RE::BSPathingLocation&amp;) const</c></summary>
    public void DoGetPathingLocation(nint retLocation) =>
        Bindings.IMovementState.DoGetPathingLocation(Handle, retLocation);

    /// <summary><c>RE::IMovementState::DoGetPathingRadius() const</c></summary>
    public float DoGetPathingRadius() =>
        Bindings.IMovementState.DoGetPathingRadius(Handle);

    /// <summary><c>RE::IMovementState::DoGetRotationSpeed(RE::NiPoint3&amp;) const</c></summary>
    public void DoGetRotationSpeed(NiPoint3 outRotationSpeed)
    {
        ArgumentNullException.ThrowIfNull(outRotationSpeed);

        Bindings.IMovementState.DoGetRotationSpeed(Handle, outRotationSpeed.Handle);
    }

    /// <summary><c>RE::IMovementState::DoGetSprinting() const</c></summary>
    public bool DoGetSprinting() =>
        Bindings.IMovementState.DoGetSprinting(Handle);

    /// <summary><c>RE::IMovementState::DoGetUseVelocityObstacles() const</c></summary>
    public bool DoGetUseVelocityObstacles() =>
        Bindings.IMovementState.DoGetUseVelocityObstacles(Handle);

    /// <summary><c>RE::IMovementState::DoIsHovering() const</c></summary>
    public bool DoIsHovering() =>
        Bindings.IMovementState.DoIsHovering(Handle);

    /// <summary><c>RE::IMovementState::DoMakeDefaultMovementParameters(RE::BSTSmartPointer&lt;RE::IMovementParameters, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;) const</c></summary>
    public bool DoMakeDefaultMovementParameters(nint parameters) =>
        Bindings.IMovementState.DoMakeDefaultMovementParameters(Handle, parameters);

    /// <summary><c>RE::IMovementState::DoShouldDecelerateToStop(float, float &amp;) const</c></summary>
    public unsafe bool DoShouldDecelerateToStop(float currentSpeed, ref float nonDecelerateStopDistance)
    {
        fixed (float* nonDecelerateStopDistancePointer = &nonDecelerateStopDistance)
        {
            return Bindings.IMovementState.DoShouldDecelerateToStop(Handle, currentSpeed, (nint)nonDecelerateStopDistancePointer);
        }
    }

    /// <summary><c>RE::IMovementState::DoUpdatePathingRequest(const RE::BSTSmartPointer&lt;RE::BSPathingRequest, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;) const</c></summary>
    public bool DoUpdatePathingRequest(nint request) =>
        Bindings.IMovementState.DoUpdatePathingRequest(Handle, request);
}
