namespace F4Forge.Collections;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSCRC32&lt;std::uint32_t&gt;</c>.</summary>
public sealed class BSCRC32OfStdUint32T : CommonLibObject
{
    internal BSCRC32OfStdUint32T(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSCRC32OfStdUint32T? FromHandle(nint address) => address == 0 ? null : new BSCRC32OfStdUint32T(address);

    /// <summary><c>RE::BSCRC32&lt;std::uint32_t&gt;::operator()(unsigned int) const</c></summary>
    public uint OperatorCall(uint data) =>
        Bindings.BSCRC32OfUnsignedInt.OperatorCall(Handle, data);
}
