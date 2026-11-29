namespace F4Forge.F4SE.Tasks;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>F4SE::ITaskDelegate</c>.</summary>
public sealed class ITaskDelegate : CommonLibObject
{
    internal ITaskDelegate(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static ITaskDelegate? FromHandle(nint address) => address == 0 ? null : new ITaskDelegate(address);

    /// <summary><c>F4SE::ITaskDelegate::Run()</c></summary>
    public void Run() =>
        Bindings.F4SE.ITaskDelegate.Run(Handle);
}
