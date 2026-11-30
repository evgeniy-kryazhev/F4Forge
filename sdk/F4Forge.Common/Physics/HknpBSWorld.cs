namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::hknpBSWorld</c>.</summary>
public sealed class HknpBSWorld : CommonLibObject
{
    internal HknpBSWorld(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static HknpBSWorld? FromHandle(nint address) => address == 0 ? null : new HknpBSWorld(address);

    /// <summary><c>RE::hknpBSWorld::AccessMotion(RE::hknpMotionId)</c></summary>
    public nint AccessMotion(nint motionId) =>
        Bindings.HknpBSWorld.AccessMotion(Handle, motionId);

    /// <summary><c>RE::hknpBSWorld::ActivateBody(RE::hknpBodyId)</c></summary>
    public void ActivateBody(nint bodyId) =>
        Bindings.HknpBSWorld.ActivateBody(Handle, bodyId);

    /// <summary><c>RE::hknpBSWorld::SetBodyAngularVelocity(RE::hknpBodyId, const RE::hkVector4f&amp;)</c></summary>
    public void SetBodyAngularVelocity(nint bodyId, HkVector4f angularVelocity)
    {
        ArgumentNullException.ThrowIfNull(angularVelocity);

        Bindings.HknpBSWorld.SetBodyAngularVelocity(Handle, bodyId, angularVelocity.Handle);
    }

    /// <summary><c>RE::hknpBSWorld::SetBodyKeyframed(RE::hknpBodyId, RE::hknpWorld::RebuildCachesMode)</c></summary>
    public void SetBodyKeyframed(nint bodyId, int cacheBehavior) =>
        Bindings.HknpBSWorld.SetBodyKeyframed(Handle, bodyId, cacheBehavior);

    /// <summary><c>RE::hknpBSWorld::SetBodyLinearVelocity(RE::hknpBodyId, const RE::hkVector4f&amp;)</c></summary>
    public void SetBodyLinearVelocity(nint bodyId, HkVector4f linearVelocity)
    {
        ArgumentNullException.ThrowIfNull(linearVelocity);

        Bindings.HknpBSWorld.SetBodyLinearVelocity(Handle, bodyId, linearVelocity.Handle);
    }

    /// <summary><c>RE::hknpBSWorld::SetBodyStatic(RE::hknpBodyId, RE::hknpWorld::RebuildCachesMode)</c></summary>
    public void SetBodyStatic(nint bodyId, int cacheBehavior) =>
        Bindings.HknpBSWorld.SetBodyStatic(Handle, bodyId, cacheBehavior);

    /// <summary><c>RE::hknpBSWorld::SetBodyVelocity(RE::hknpBodyId, const RE::hkVector4f&amp;, const RE::hkVector4f&amp;)</c></summary>
    public void SetBodyVelocity(nint bodyId, HkVector4f linearVelocity, HkVector4f angularVelocity)
    {
        ArgumentNullException.ThrowIfNull(linearVelocity);
        ArgumentNullException.ThrowIfNull(angularVelocity);

        Bindings.HknpBSWorld.SetBodyVelocity(Handle, bodyId, linearVelocity.Handle, angularVelocity.Handle);
    }
}
