namespace F4Forge.F4SE.Plugins;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>F4SE::PreLoadInterface</c>.</summary>
public sealed class PreLoadInterface : CommonLibObject
{
    internal PreLoadInterface(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static PreLoadInterface? FromHandle(nint address) => address == 0 ? null : new PreLoadInterface(address);

    /// <summary><c>F4SE::PreLoadInterface::QueryInterface(unsigned int) const</c></summary>
    public nint QueryInterface(uint id) =>
        Bindings.F4SE.PreLoadInterface.QueryInterface(Handle, id);
}
