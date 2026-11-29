namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::hkOArchive</c>.</summary>
public sealed class HkOArchive : CommonLibObject
{
    internal HkOArchive(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static HkOArchive? FromHandle(nint address) => address == 0 ? null : new HkOArchive(address);

    /// <summary><c>RE::hkOArchive::IsOk() const</c></summary>
    public bool IsOk() =>
        Bindings.HkOArchive.IsOk(Handle);
}
