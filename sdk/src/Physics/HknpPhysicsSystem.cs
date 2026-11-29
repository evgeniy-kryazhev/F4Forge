namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::hknpPhysicsSystem</c>.</summary>
public sealed class HknpPhysicsSystem : CommonLibObject
{
    internal HknpPhysicsSystem(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static HknpPhysicsSystem? FromHandle(nint address) => address == 0 ? null : new HknpPhysicsSystem(address);

    /// <summary><c>RE::hknpPhysicsSystem::AddToWorld(RE::hknpWorld::AdditionMode, REX::TEnumSet&lt;RE::hkcdRayQueryFlags::Enum, unsigned char&gt;, RE::BGSEntryPoint::ENTRY_POINT)</c></summary>
    public void AddToWorld(int additionMode, nint additionFlags, uint constraintActivationMode) =>
        Bindings.HknpPhysicsSystem.AddToWorld(Handle, additionMode, additionFlags, constraintActivationMode);

    /// <summary><c>RE::hknpPhysicsSystem::RemoveFromWorld()</c></summary>
    public void RemoveFromWorld() =>
        Bindings.HknpPhysicsSystem.RemoveFromWorld(Handle);
}
