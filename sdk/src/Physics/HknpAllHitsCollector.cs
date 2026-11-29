namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::hknpAllHitsCollector</c>.</summary>
public sealed class HknpAllHitsCollector : CommonLibObject
{
    internal HknpAllHitsCollector(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static HknpAllHitsCollector? FromHandle(nint address) => address == 0 ? null : new HknpAllHitsCollector(address);

    /// <summary><c>RE::hknpAllHitsCollector::AddHit(const RE::hknpCollisionResult&amp;)</c></summary>
    public void AddHit(nint arg0) =>
        Bindings.HknpAllHitsCollector.AddHit(Handle, arg0);

    /// <summary><c>RE::hknpAllHitsCollector::GetHits() const</c></summary>
    public nint GetHits() =>
        Bindings.HknpAllHitsCollector.GetHits(Handle);

    /// <summary><c>RE::hknpAllHitsCollector::GetNumHits() const</c></summary>
    public int GetNumHits() =>
        Bindings.HknpAllHitsCollector.GetNumHits(Handle);

    /// <summary><c>RE::hknpAllHitsCollector::HasHit() const</c></summary>
    public bool HasHit() =>
        Bindings.HknpAllHitsCollector.HasHit(Handle);

    /// <summary><c>RE::hknpAllHitsCollector::Reset()</c></summary>
    public void Reset() =>
        Bindings.HknpAllHitsCollector.Reset(Handle);

    /// <summary><c>RE::hknpAllHitsCollector::hknpAllHitsCollector()</c></summary>
    public static OwnedValue<HknpAllHitsCollector> Create()
    {
        var result = Bindings.HknpAllHitsCollector.Create();
        return OwnedValue<HknpAllHitsCollector>.Create(result, static address => new HknpAllHitsCollector(address));
    }
}
