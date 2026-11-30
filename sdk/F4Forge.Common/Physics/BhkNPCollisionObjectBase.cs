namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::bhkNPCollisionObjectBase</c>.</summary>
public sealed class BhkNPCollisionObjectBase : CommonLibObject
{
    internal BhkNPCollisionObjectBase(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BhkNPCollisionObjectBase? FromHandle(nint address) => address == 0 ? null : new BhkNPCollisionObjectBase(address);

    /// <summary><c>RE::bhkNPCollisionObjectBase::LockMotionImpl()</c></summary>
    public void LockMotionImpl() =>
        Bindings.BhkNPCollisionObjectBase.LockMotionImpl(Handle);
}
