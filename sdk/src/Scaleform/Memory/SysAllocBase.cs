namespace F4Forge.Scaleform.Memory;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>Scaleform::SysAllocBase</c>.</summary>
public sealed class SysAllocBase : CommonLibObject
{
    internal SysAllocBase(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static SysAllocBase? FromHandle(nint address) => address == 0 ? null : new SysAllocBase(address);

    /// <summary><c>Scaleform::SysAllocBase::InitHeapEngine(const void *)</c></summary>
    public bool InitHeapEngine(nint heapDesc) =>
        Bindings.Scaleform.SysAllocBase.InitHeapEngine(Handle, heapDesc);

    /// <summary><c>Scaleform::SysAllocBase::ShutdownHeapEngine()</c></summary>
    public bool ShutdownHeapEngine() =>
        Bindings.Scaleform.SysAllocBase.ShutdownHeapEngine(Handle);
}
