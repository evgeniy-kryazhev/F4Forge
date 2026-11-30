namespace F4Forge.Collections;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSCRC32&lt;std::uint8_t&gt;</c>.</summary>
public sealed class BSCRC32OfStdUint8T : CommonLibObject
{
    internal BSCRC32OfStdUint8T(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSCRC32OfStdUint8T? FromHandle(nint address) => address == 0 ? null : new BSCRC32OfStdUint8T(address);

    /// <summary><c>RE::BSCRC32&lt;std::uint8_t&gt;::operator()(unsigned char) const</c></summary>
    public uint OperatorCall(byte data) =>
        Bindings.BSCRC32OfUnsignedChar.OperatorCall(Handle, data);
}
