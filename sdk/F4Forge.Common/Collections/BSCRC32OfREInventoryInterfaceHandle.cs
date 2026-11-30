namespace F4Forge.Collections;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSCRC32&lt;RE::InventoryInterface::Handle&gt;</c>.</summary>
public sealed class BSCRC32OfREInventoryInterfaceHandle : CommonLibObject
{
    internal BSCRC32OfREInventoryInterfaceHandle(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSCRC32OfREInventoryInterfaceHandle? FromHandle(nint address) => address == 0 ? null : new BSCRC32OfREInventoryInterfaceHandle(address);

    /// <summary><c>RE::BSCRC32&lt;RE::InventoryInterface::Handle&gt;::operator()(RE::InventoryInterface::Handle) const</c></summary>
    public uint OperatorCall(nint data) =>
        Bindings.BSCRC32OfREInventoryInterfaceHandle.OperatorCall(Handle, data);
}
