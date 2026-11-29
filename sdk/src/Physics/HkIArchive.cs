namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::hkIArchive</c>.</summary>
public sealed class HkIArchive : CommonLibObject
{
    internal HkIArchive(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static HkIArchive? FromHandle(nint address) => address == 0 ? null : new HkIArchive(address);

    /// <summary><c>RE::hkIArchive::IsOk() const</c></summary>
    public bool IsOk() =>
        Bindings.HkIArchive.IsOk(Handle);
}
