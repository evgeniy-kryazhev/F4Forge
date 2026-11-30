namespace F4Forge.Collections;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSCRC32&lt;std::uint16_t&gt;</c>.</summary>
public sealed class BSCRC32OfStdUint16T : CommonLibObject
{
    internal BSCRC32OfStdUint16T(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSCRC32OfStdUint16T? FromHandle(nint address) => address == 0 ? null : new BSCRC32OfStdUint16T(address);

    /// <summary><c>RE::BSCRC32&lt;std::uint16_t&gt;::operator()(unsigned short) const</c></summary>
    public uint OperatorCall(ushort data) =>
        Bindings.BSCRC32OfUnsignedShort.OperatorCall(Handle, data);
}
