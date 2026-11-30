namespace F4Forge.Collections;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSCRC32&lt;std::uint64_t&gt;</c>.</summary>
public sealed class BSCRC32OfStdUint64T : CommonLibObject
{
    internal BSCRC32OfStdUint64T(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSCRC32OfStdUint64T? FromHandle(nint address) => address == 0 ? null : new BSCRC32OfStdUint64T(address);

    /// <summary><c>RE::BSCRC32&lt;std::uint64_t&gt;::operator()(unsigned long long) const</c></summary>
    public uint OperatorCall(ulong data) =>
        Bindings.BSCRC32OfUnsignedLongLong.OperatorCall(Handle, data);
}
