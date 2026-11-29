namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::hknpCollisionQueryCollector</c>.</summary>
public sealed class HknpCollisionQueryCollector : CommonLibObject
{
    internal HknpCollisionQueryCollector(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static HknpCollisionQueryCollector? FromHandle(nint address) => address == 0 ? null : new HknpCollisionQueryCollector(address);

    /// <summary><c>RE::hknpCollisionQueryCollector::AddHit(const RE::hknpCollisionResult&amp;)</c></summary>
    public void AddHit(nint hit) =>
        Bindings.HknpCollisionQueryCollector.AddHit(Handle, hit);

    /// <summary><c>RE::hknpCollisionQueryCollector::GetHits() const</c></summary>
    public nint GetHits() =>
        Bindings.HknpCollisionQueryCollector.GetHits(Handle);

    /// <summary><c>RE::hknpCollisionQueryCollector::GetNumHits() const</c></summary>
    public int GetNumHits() =>
        Bindings.HknpCollisionQueryCollector.GetNumHits(Handle);

    /// <summary><c>RE::hknpCollisionQueryCollector::HasHit() const</c></summary>
    public bool HasHit() =>
        Bindings.HknpCollisionQueryCollector.HasHit(Handle);

    /// <summary><c>RE::hknpCollisionQueryCollector::Reset()</c></summary>
    public void Reset() =>
        Bindings.HknpCollisionQueryCollector.Reset(Handle);
}
