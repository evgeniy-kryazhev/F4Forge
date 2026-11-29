namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Rendering;

/// <summary>Typed view of <c>RE::bhkWorld</c>.</summary>
public sealed class BhkWorld : CommonLibObject
{
    internal BhkWorld(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BhkWorld? FromHandle(nint address) => address == 0 ? null : new BhkWorld(address);

    /// <summary><c>RE::bhkWorld::Activate(RE::NiAVObject*, bool, bool, bool)</c></summary>
    public static bool Activate(NiAVObject? @object, bool activate, bool recurse, bool force) =>
        Bindings.BhkWorld.Activate(@object?.Handle ?? 0, activate, recurse, force);

    /// <summary><c>RE::bhkWorld::AddObjects(RE::NiAVObject*, bool, bool, unsigned int, bool, const RE::bhkIAddToWorld*)</c></summary>
    public bool AddObjects(NiAVObject? @object, bool recurse, bool notify, uint group, bool force, nint addToWorld) =>
        Bindings.BhkWorld.AddObjects(Handle, @object?.Handle ?? 0, recurse, notify, group, force, addToWorld);

    /// <summary><c>RE::bhkWorld::AddPhysicsSystem(RE::hknpPhysicsSystem*, bool)</c></summary>
    public void AddPhysicsSystem(HknpPhysicsSystem? physicsSystem, bool startActive) =>
        Bindings.BhkWorld.AddPhysicsSystem(Handle, physicsSystem?.Handle ?? 0, startActive);

    /// <summary><c>RE::bhkWorld::Enable(RE::NiAVObject*, bool, bool, bool)</c></summary>
    public static bool Enable(NiAVObject? @object, bool enable, bool recurse, bool force) =>
        Bindings.BhkWorld.Enable(@object?.Handle ?? 0, enable, recurse, force);

    /// <summary><c>RE::bhkWorld::EnableCollision(RE::NiAVObject*, bool, bool, bool)</c></summary>
    public static bool EnableCollision(NiAVObject? @object, bool enable, bool recurse, bool force) =>
        Bindings.BhkWorld.EnableCollision(@object?.Handle ?? 0, enable, recurse, force);

    /// <summary><c>RE::bhkWorld::Init(const RE::hknpWorldCinfo&amp;)</c></summary>
    public void Init(nint info) =>
        Bindings.BhkWorld.Init(Handle, info);

    /// <summary><c>RE::bhkWorld::IsActive(RE::NiAVObject*, bool, bool)</c></summary>
    public static bool IsActive(NiAVObject? @object, bool recurse, bool force) =>
        Bindings.BhkWorld.IsActive(@object?.Handle ?? 0, recurse, force);

    /// <summary><c>RE::bhkWorld::IsBodyAdded(RE::hknpBodyId)</c></summary>
    public bool IsBodyAdded(nint bodyId) =>
        Bindings.BhkWorld.IsBodyAdded(Handle, bodyId);

    /// <summary><c>RE::bhkWorld::RemoveObjects(RE::NiAVObject*, bool, bool)</c></summary>
    public static bool RemoveObjects(NiAVObject? @object, bool recurse, bool force) =>
        Bindings.BhkWorld.RemoveObjects(@object?.Handle ?? 0, recurse, force);

    /// <summary><c>RE::bhkWorld::RemovePhysicsSystem(RE::hknpPhysicsSystem*)</c></summary>
    public void RemovePhysicsSystem(HknpPhysicsSystem? physicsSystem) =>
        Bindings.BhkWorld.RemovePhysicsSystem(Handle, physicsSystem?.Handle ?? 0);

    /// <summary><c>RE::bhkWorld::SetCollisionGroup(RE::NiAVObject*, unsigned int, bool, bool)</c></summary>
    public static bool SetCollisionGroup(NiAVObject? @object, uint group, bool recurse, bool force) =>
        Bindings.BhkWorld.SetCollisionGroup(@object?.Handle ?? 0, group, recurse, force);

    /// <summary><c>RE::bhkWorld::SetDismemberedLimb(RE::NiAVObject*, bool, bool)</c></summary>
    public static bool SetDismemberedLimb(NiAVObject? @object, bool tf, bool recurse) =>
        Bindings.BhkWorld.SetDismemberedLimb(@object?.Handle ?? 0, tf, recurse);

    /// <summary><c>RE::bhkWorld::SetMotion(RE::NiAVObject*, unsigned int, bool, bool, bool)</c></summary>
    public static bool SetMotion(NiAVObject? @object, uint type, bool recurse, bool force, bool allowActivate) =>
        Bindings.BhkWorld.SetMotion(@object?.Handle ?? 0, type, recurse, force, allowActivate);

    /// <summary><c>RE::bhkWorld::Update(unsigned int)</c></summary>
    public bool Update(uint updateFlags) =>
        Bindings.BhkWorld.Update(Handle, updateFlags);
}
