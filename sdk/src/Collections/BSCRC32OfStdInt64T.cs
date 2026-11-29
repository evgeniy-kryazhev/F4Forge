namespace F4Forge.Collections;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSCRC32&lt;std::int64_t&gt;</c>.</summary>
public sealed class BSCRC32OfStdInt64T : CommonLibObject
{
    internal BSCRC32OfStdInt64T(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSCRC32OfStdInt64T? FromHandle(nint address) => address == 0 ? null : new BSCRC32OfStdInt64T(address);

    /// <summary><c>RE::BSCRC32&lt;std::int64_t&gt;::operator()(long long) const</c></summary>
    public uint OperatorCall(long data) =>
        Bindings.BSCRC32OfStdInt64T.OperatorCall(Handle, data);
}
