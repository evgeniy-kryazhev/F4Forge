namespace F4Forge.Collections;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSCRC32&lt;std::nullptr_t&gt;</c>.</summary>
public sealed class BSCRC32OfStdNullptrT : CommonLibObject
{
    internal BSCRC32OfStdNullptrT(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSCRC32OfStdNullptrT? FromHandle(nint address) => address == 0 ? null : new BSCRC32OfStdNullptrT(address);

    /// <summary><c>RE::BSCRC32&lt;std::nullptr_t&gt;::operator()(std::nullptr_t) const</c></summary>
    public uint OperatorCall(nint arg0) =>
        Bindings.BSCRC32OfStdNullptrT.OperatorCall(Handle, arg0);
}
