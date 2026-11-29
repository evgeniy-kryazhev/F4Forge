namespace F4Forge.Scaleform.Threading;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>Scaleform::AcquireInterface</c>.</summary>
public sealed class AcquireInterface : CommonLibObject
{
    internal AcquireInterface(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static AcquireInterface? FromHandle(nint address) => address == 0 ? null : new AcquireInterface(address);

    /// <summary><c>Scaleform::AcquireInterface::CanAcquire()</c></summary>
    public bool CanAcquire() =>
        Bindings.Scaleform.AcquireInterface.CanAcquire(Handle);

    /// <summary><c>Scaleform::AcquireInterface::TryAcquire()</c></summary>
    public bool TryAcquire() =>
        Bindings.Scaleform.AcquireInterface.TryAcquire(Handle);

    /// <summary><c>Scaleform::AcquireInterface::TryAcquireCancel()</c></summary>
    public bool TryAcquireCancel() =>
        Bindings.Scaleform.AcquireInterface.TryAcquireCancel(Handle);

    /// <summary><c>Scaleform::AcquireInterface::TryAcquireCommit()</c></summary>
    public bool TryAcquireCommit() =>
        Bindings.Scaleform.AcquireInterface.TryAcquireCommit(Handle);
}
