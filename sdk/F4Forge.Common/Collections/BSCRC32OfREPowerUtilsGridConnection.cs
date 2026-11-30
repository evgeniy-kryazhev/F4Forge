namespace F4Forge.Collections;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSCRC32&lt;RE::PowerUtils::GridConnection&gt;</c>.</summary>
public sealed class BSCRC32OfREPowerUtilsGridConnection : CommonLibObject
{
    internal BSCRC32OfREPowerUtilsGridConnection(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSCRC32OfREPowerUtilsGridConnection? FromHandle(nint address) => address == 0 ? null : new BSCRC32OfREPowerUtilsGridConnection(address);

    /// <summary><c>RE::BSCRC32&lt;RE::PowerUtils::GridConnection&gt;::operator()(const RE::PowerUtils::GridConnection &amp;) const</c></summary>
    public uint OperatorCall(nint connection) =>
        Bindings.BSCRC32OfREPowerUtilsGridConnection.OperatorCall(Handle, connection);
}
