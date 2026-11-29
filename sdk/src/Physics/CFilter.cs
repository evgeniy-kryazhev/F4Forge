namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::CFilter</c>.</summary>
public sealed class CFilter : CommonLibObject
{
    internal CFilter(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static CFilter? FromHandle(nint address) => address == 0 ? null : new CFilter(address);

    /// <summary><c>RE::CFilter::GetBipedPart() const</c></summary>
    public int GetBipedPart() =>
        Bindings.CFilter.GetBipedPart(Handle);

    /// <summary><c>RE::CFilter::GetCollisionLayer() const</c></summary>
    public int GetCollisionLayer() =>
        Bindings.CFilter.GetCollisionLayer(Handle);

    /// <summary><c>RE::CFilter::GetSystemGroup() const</c></summary>
    public uint GetSystemGroup() =>
        Bindings.CFilter.GetSystemGroup(Handle);

    /// <summary><c>RE::CFilter::QLinkedGroup() const</c></summary>
    public bool QLinkedGroup() =>
        Bindings.CFilter.QLinkedGroup(Handle);

    /// <summary><c>RE::CFilter::QNoCollision() const</c></summary>
    public bool QNoCollision() =>
        Bindings.CFilter.QNoCollision(Handle);

    /// <summary><c>RE::CFilter::SetBipedPart(RE::BIPED_PART)</c></summary>
    public void SetBipedPart(int part) =>
        Bindings.CFilter.SetBipedPart(Handle, part);

    /// <summary><c>RE::CFilter::SetCollisionLayer(RE::COL_LAYER)</c></summary>
    public void SetCollisionLayer(int layer) =>
        Bindings.CFilter.SetCollisionLayer(Handle, layer);

    /// <summary><c>RE::CFilter::SetLinkedGroup(bool)</c></summary>
    public void SetLinkedGroup(bool set) =>
        Bindings.CFilter.SetLinkedGroup(Handle, set);

    /// <summary><c>RE::CFilter::SetNoCollision(bool)</c></summary>
    public void SetNoCollision(bool set) =>
        Bindings.CFilter.SetNoCollision(Handle, set);

    /// <summary><c>RE::CFilter::SetSystemGroup(unsigned int)</c></summary>
    public void SetSystemGroup(uint group) =>
        Bindings.CFilter.SetSystemGroup(Handle, group);
}
