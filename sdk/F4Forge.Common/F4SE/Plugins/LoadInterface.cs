namespace F4Forge.F4SE.Plugins;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>F4SE::LoadInterface</c>.</summary>
public sealed class LoadInterface : CommonLibObject
{
    internal LoadInterface(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static LoadInterface? FromHandle(nint address) => address == 0 ? null : new LoadInterface(address);

    /// <summary><c>F4SE::LoadInterface::QueryInterface(unsigned int) const</c></summary>
    public nint QueryInterface(uint id) =>
        Bindings.F4SE.LoadInterface.QueryInterface(Handle, id);
}
