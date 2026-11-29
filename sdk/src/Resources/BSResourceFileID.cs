namespace F4Forge.Resources;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSResource::FileID</c>.</summary>
public sealed class BSResourceFileID : CommonLibObject
{
    internal BSResourceFileID(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSResourceFileID? FromHandle(nint address) => address == 0 ? null : new BSResourceFileID(address);

    /// <summary><c>RE::BSResource::FileID::operator==(const RE::BSResource::FileID &amp;) const</c></summary>
    public bool OperatorEqual(BSResourceFileID arg0)
    {
        ArgumentNullException.ThrowIfNull(arg0);

        return Bindings.BSResourceFileID.OperatorEqual(Handle, arg0.Handle);
    }
}
