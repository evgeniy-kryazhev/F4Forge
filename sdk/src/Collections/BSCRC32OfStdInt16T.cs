namespace F4Forge.Collections;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSCRC32&lt;std::int16_t&gt;</c>.</summary>
public sealed class BSCRC32OfStdInt16T : CommonLibObject
{
    internal BSCRC32OfStdInt16T(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSCRC32OfStdInt16T? FromHandle(nint address) => address == 0 ? null : new BSCRC32OfStdInt16T(address);

    /// <summary><c>RE::BSCRC32&lt;std::int16_t&gt;::operator()(short) const</c></summary>
    public uint OperatorCall(short data) =>
        Bindings.BSCRC32OfStdInt16T.OperatorCall(Handle, data);
}
