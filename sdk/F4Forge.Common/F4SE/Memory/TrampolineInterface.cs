namespace F4Forge.F4SE.Memory;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>F4SE::TrampolineInterface</c>.</summary>
public sealed class TrampolineInterface : CommonLibObject
{
    internal TrampolineInterface(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static TrampolineInterface? FromHandle(nint address) => address == 0 ? null : new TrampolineInterface(address);

    /// <summary><c>F4SE::GetTrampolineInterface()</c></summary>
    public static TrampolineInterface? GetInterface() =>
        TrampolineInterface.FromHandle(Bindings.F4SE.GlobalFunctions.GetTrampolineInterface());

    /// <summary><c>F4SE::TrampolineInterface::AllocateFromBranchPool(unsigned long long) const</c></summary>
    public nint AllocateFromBranchPool(ulong size) =>
        Bindings.F4SE.TrampolineInterface.AllocateFromBranchPool(Handle, size);

    /// <summary><c>F4SE::TrampolineInterface::AllocateFromLocalPool(unsigned long long) const</c></summary>
    public nint AllocateFromLocalPool(ulong size) =>
        Bindings.F4SE.TrampolineInterface.AllocateFromLocalPool(Handle, size);

    /// <summary><c>F4SE::TrampolineInterface::Version() const</c></summary>
    public uint Version() =>
        Bindings.F4SE.TrampolineInterface.Version(Handle);
}
