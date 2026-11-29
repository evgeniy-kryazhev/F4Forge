namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::hknpWorld</c>.</summary>
public sealed class HknpWorld : CommonLibObject
{
    internal HknpWorld(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static HknpWorld? FromHandle(nint address) => address == 0 ? null : new HknpWorld(address);

    /// <summary><c>RE::hknpWorld::AddBodies(RE::hknpBodyId*, unsigned int, RE::hknpWorld::AdditionMode, REX::TEnumSet&lt;RE::hkcdRayQueryFlags::Enum, unsigned char&gt;)</c></summary>
    public void AddBodies(nint ids, uint idCount, int additionMode, nint additionFlags) =>
        Bindings.HknpWorld.AddBodies(Handle, ids, idCount, additionMode, additionFlags);

    /// <summary><c>RE::hknpWorld::CreateBody(const RE::hknpBodyCinfo&amp;, RE::hknpWorld::AdditionMode, REX::TEnumSet&lt;RE::hkcdRayQueryFlags::Enum, unsigned char&gt;)</c></summary>
    public nint CreateBody(HknpBodyCinfo cInfo, int additionMode, nint additionFlags)
    {
        ArgumentNullException.ThrowIfNull(cInfo);

        return Bindings.HknpWorld.CreateBody(Handle, cInfo.Handle, additionMode, additionFlags);
    }

    /// <summary><c>RE::hknpWorld::CreateMotion(const RE::hknpMotionCinfo&amp;)</c></summary>
    public nint CreateMotion(HknpMotionCinfo cInfo)
    {
        ArgumentNullException.ThrowIfNull(cInfo);

        return Bindings.HknpWorld.CreateMotion(Handle, cInfo.Handle);
    }

    /// <summary><c>RE::hknpWorld::DisableBodyFlags(RE::hknpBodyId, RE::hknpCollisionFlags, RE::hknpWorld::RebuildCachesMode)</c></summary>
    public void DisableBodyFlags(nint bodyId, nint enabledFlags, int cacheBehavior) =>
        Bindings.HknpWorld.DisableBodyFlags(Handle, bodyId, enabledFlags, cacheBehavior);

    /// <summary><c>RE::hknpWorld::EnableBodyFlags(RE::hknpBodyId, RE::hknpCollisionFlags, RE::hknpWorld::RebuildCachesMode)</c></summary>
    public void EnableBodyFlags(nint bodyId, nint enabledFlags, int cacheBehavior) =>
        Bindings.HknpWorld.EnableBodyFlags(Handle, bodyId, enabledFlags, cacheBehavior);

    /// <summary><c>RE::hknpWorld::GetActionManager()</c></summary>
    public nint GetActionManager() =>
        Bindings.HknpWorld.GetActionManager(Handle);

    /// <summary><c>RE::hknpWorld::SetBodyCollisionFilterInfo(RE::hknpBodyId, unsigned int, RE::hknpWorld::RebuildCachesMode)</c></summary>
    public void SetBodyCollisionFilterInfo(nint bodyId, uint collisionFilterInfo, int cacheBehavior) =>
        Bindings.HknpWorld.SetBodyCollisionFilterInfo(Handle, bodyId, collisionFilterInfo, cacheBehavior);

    /// <summary><c>RE::hknpWorld::SetBodyMotion(RE::hknpBodyId, RE::hknpMotionId, RE::hknpWorld::RebuildCachesMode)</c></summary>
    public void SetBodyMotion(nint bodyId, nint motionId, int cacheBehavior) =>
        Bindings.HknpWorld.SetBodyMotion(Handle, bodyId, motionId, cacheBehavior);
}
