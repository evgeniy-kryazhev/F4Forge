namespace F4Forge.Collections;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSCRC32&lt;std::int8_t&gt;</c>.</summary>
public sealed class BSCRC32OfStdInt8T : CommonLibObject
{
    internal BSCRC32OfStdInt8T(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSCRC32OfStdInt8T? FromHandle(nint address) => address == 0 ? null : new BSCRC32OfStdInt8T(address);

    /// <summary><c>RE::BSCRC32&lt;std::int8_t&gt;::operator()(signed char) const</c></summary>
    public uint OperatorCall(sbyte data) =>
        Bindings.BSCRC32OfSignedChar.OperatorCall(Handle, data);
}
