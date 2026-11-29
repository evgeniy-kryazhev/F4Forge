namespace F4Forge.Input;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::IMovementPlayerControlsFilter</c>.</summary>
public sealed class IMovementPlayerControlsFilter : CommonLibObject
{
    internal IMovementPlayerControlsFilter(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static IMovementPlayerControlsFilter? FromHandle(nint address) => address == 0 ? null : new IMovementPlayerControlsFilter(address);

    /// <summary><c>RE::IMovementPlayerControlsFilter::DampenInput(float &amp;, float &amp;) const</c></summary>
    public unsafe bool DampenInput(ref float acceleration, ref float deceleration)
    {
        fixed (float* accelerationPointer = &acceleration)
        fixed (float* decelerationPointer = &deceleration)
        {
            return Bindings.IMovementPlayerControlsFilter.DampenInput(Handle, (nint)accelerationPointer, (nint)decelerationPointer);
        }
    }

    /// <summary><c>RE::IMovementPlayerControlsFilter::DampenRotationInput() const</c></summary>
    public bool DampenRotationInput() =>
        Bindings.IMovementPlayerControlsFilter.DampenRotationInput(Handle);

    /// <summary><c>RE::IMovementPlayerControlsFilter::FilterControllerOutput(const RE::MovementData&amp;, RE::MovementData&amp;, float) const</c></summary>
    public void FilterControllerOutput(nint previousFrameData, nint inOutData, float timeDelta) =>
        Bindings.IMovementPlayerControlsFilter.FilterControllerOutput(Handle, previousFrameData, inOutData, timeDelta);

    /// <summary><c>RE::IMovementPlayerControlsFilter::FilterDampenedOutput(const RE::MovementData&amp;, RE::MovementData&amp;) const</c></summary>
    public void FilterDampenedOutput(nint arg0, nint inOutData) =>
        Bindings.IMovementPlayerControlsFilter.FilterDampenedOutput(Handle, arg0, inOutData);

    /// <summary><c>RE::IMovementPlayerControlsFilter::ForceWalkBeforeRun() const</c></summary>
    public bool ForceWalkBeforeRun() =>
        Bindings.IMovementPlayerControlsFilter.ForceWalkBeforeRun(Handle);

    /// <summary><c>RE::IMovementPlayerControlsFilter::GetNormalizedAngleAccelerationMultiplier() const</c></summary>
    public float GetNormalizedAngleAccelerationMultiplier() =>
        Bindings.IMovementPlayerControlsFilter.GetNormalizedAngleAccelerationMultiplier(Handle);

    /// <summary><c>RE::IMovementPlayerControlsFilter::IsInCombatStance() const</c></summary>
    public bool IsInCombatStance() =>
        Bindings.IMovementPlayerControlsFilter.IsInCombatStance(Handle);

    /// <summary><c>RE::IMovementPlayerControlsFilter::IsInThirdPerson() const</c></summary>
    public bool IsInThirdPerson() =>
        Bindings.IMovementPlayerControlsFilter.IsInThirdPerson(Handle);

    /// <summary><c>RE::IMovementPlayerControlsFilter::ShouldPlayLargeDeltas() const</c></summary>
    public bool ShouldPlayLargeDeltas() =>
        Bindings.IMovementPlayerControlsFilter.ShouldPlayLargeDeltas(Handle);
}
