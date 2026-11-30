namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Runtime;

/// <summary>Typed view of <c>RE::bhkNPCollisionObject</c>.</summary>
public sealed class BhkNPCollisionObject : CommonLibObject
{
    internal BhkNPCollisionObject(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BhkNPCollisionObject? FromHandle(nint address) => address == 0 ? null : new BhkNPCollisionObject(address);

    /// <summary><c>RE::bhkNPCollisionObject::AddToWorld(RE::bhkWorld*)</c></summary>
    public void AddToWorld(BhkWorld? world) =>
        Bindings.BhkNPCollisionObject.AddToWorld(Handle, world?.Handle ?? 0);

    /// <summary><c>RE::bhkNPCollisionObject::CopyMembers(RE::bhkNPCollisionObject*, RE::NiCloningProcess&amp;)</c></summary>
    public void CopyMembers(BhkNPCollisionObject? dest, nint cloningProcess) =>
        Bindings.BhkNPCollisionObject.CopyMembers(Handle, dest?.Handle ?? 0, cloningProcess);

    /// <summary><c>RE::bhkNPCollisionObject::CreateInstance(RE::bhkWorld*)</c></summary>
    public void CreateInstance(BhkWorld? world) =>
        Bindings.BhkNPCollisionObject.CreateInstance(Handle, world?.Handle ?? 0);

    /// <summary><c>RE::bhkNPCollisionObject::CreateObject()</c></summary>
    public static BhkNPCollisionObject? CreateObject()
    {
        var result = Bindings.BhkNPCollisionObject.CreateObject();
        return BhkNPCollisionObject.FromHandle(result);
    }

    /// <summary><c>RE::bhkNPCollisionObject::GetBody()</c></summary>
    public nint GetBody() =>
        Bindings.BhkNPCollisionObject.GetBody(Handle);

    /// <summary><c>RE::bhkNPCollisionObject::GetBodyId(RE::hknpBodyId&amp;)</c></summary>
    public nint GetBodyId(nint bodyId) =>
        Bindings.BhkNPCollisionObject.GetBodyId(Handle, bodyId);

    /// <summary><c>RE::bhkNPCollisionObject::GetPhysicsSystem() const</c></summary>
    public NativeValue GetPhysicsSystem() =>
        Bindings.BhkNPCollisionObject.GetPhysicsSystem(Handle);

    /// <summary><c>RE::bhkNPCollisionObject::GetShape()</c></summary>
    public HknpShape? GetShape()
    {
        var result = Bindings.BhkNPCollisionObject.GetShape(Handle);
        return ShareLifetime(HknpShape.FromHandle(result));
    }

    /// <summary><c>RE::bhkNPCollisionObject::GetTransform(RE::hkTransformf&amp;)</c></summary>
    public bool GetTransform(HkTransformf transform)
    {
        ArgumentNullException.ThrowIfNull(transform);

        return Bindings.BhkNPCollisionObject.GetTransform(Handle, transform.Handle);
    }

    /// <summary><c>RE::bhkNPCollisionObject::Getbhk(RE::bhkWorld*, RE::hknpBodyId&amp;)</c></summary>
    public static BhkNPCollisionObject? Getbhk(BhkWorld? world, nint bodyId)
    {
        var result = Bindings.BhkNPCollisionObject.Getbhk(world?.Handle ?? 0, bodyId);
        return BhkNPCollisionObject.FromHandle(result);
    }

    /// <summary><c>RE::bhkNPCollisionObject::RemoveFromWorld()</c></summary>
    public void RemoveFromWorld() =>
        Bindings.BhkNPCollisionObject.RemoveFromWorld(Handle);

    /// <summary><c>RE::bhkNPCollisionObject::SetCollisionFilterInfo(RE::CFilter)</c></summary>
    public bool SetCollisionFilterInfo(CFilter filterInfo)
    {
        ArgumentNullException.ThrowIfNull(filterInfo);

        return Bindings.BhkNPCollisionObject.SetCollisionFilterInfo(Handle, filterInfo.Handle);
    }

    /// <summary><c>RE::bhkNPCollisionObject::SetMotionType(RE::hknpMotionPropertiesId::Preset)</c></summary>
    public void SetMotionType(uint type) =>
        Bindings.BhkNPCollisionObject.SetMotionType(Handle, type);

    /// <summary><c>RE::bhkNPCollisionObject::SetPhysicsSystem(RE::NiPointer&lt;RE::bhkPhysicsSystem&gt;)</c></summary>
    public void SetPhysicsSystem(nint system) =>
        Bindings.BhkNPCollisionObject.SetPhysicsSystem(Handle, system);

    /// <summary><c>RE::bhkNPCollisionObject::SetTransform(RE::hkTransformf&amp;)</c></summary>
    public bool SetTransform(HkTransformf transform)
    {
        ArgumentNullException.ThrowIfNull(transform);

        return Bindings.BhkNPCollisionObject.SetTransform(Handle, transform.Handle);
    }
}
