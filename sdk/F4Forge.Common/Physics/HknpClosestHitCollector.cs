namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::hknpClosestHitCollector</c>.</summary>
public sealed class HknpClosestHitCollector : CommonLibObject
{
    internal HknpClosestHitCollector(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static HknpClosestHitCollector? FromHandle(nint address) => address == 0 ? null : new HknpClosestHitCollector(address);

    /// <summary><c>RE::hknpClosestHitCollector::AddHit(const RE::hknpCollisionResult&amp;)</c></summary>
    public void AddHit(nint arg0) =>
        Bindings.HknpClosestHitCollector.AddHit(Handle, arg0);

    /// <summary><c>RE::hknpClosestHitCollector::GetHits() const</c></summary>
    public nint GetHits() =>
        Bindings.HknpClosestHitCollector.GetHits(Handle);

    /// <summary><c>RE::hknpClosestHitCollector::GetNumHits() const</c></summary>
    public int GetNumHits() =>
        Bindings.HknpClosestHitCollector.GetNumHits(Handle);

    /// <summary><c>RE::hknpClosestHitCollector::HasHit() const</c></summary>
    public bool HasHit() =>
        Bindings.HknpClosestHitCollector.HasHit(Handle);

    /// <summary><c>RE::hknpClosestHitCollector::Reset()</c></summary>
    public void Reset() =>
        Bindings.HknpClosestHitCollector.Reset(Handle);
}
