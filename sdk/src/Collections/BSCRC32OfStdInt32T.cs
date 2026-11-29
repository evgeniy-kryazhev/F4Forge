namespace F4Forge.Collections;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSCRC32&lt;std::int32_t&gt;</c>.</summary>
public sealed class BSCRC32OfStdInt32T : CommonLibObject
{
    internal BSCRC32OfStdInt32T(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSCRC32OfStdInt32T? FromHandle(nint address) => address == 0 ? null : new BSCRC32OfStdInt32T(address);

    /// <summary><c>RE::BSCRC32&lt;std::int32_t&gt;::operator()(int) const</c></summary>
    public uint OperatorCall(int data) =>
        Bindings.BSCRC32OfStdInt32T.OperatorCall(Handle, data);
}
