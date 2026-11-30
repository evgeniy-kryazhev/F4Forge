namespace F4Forge.Threading;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSNonReentrantSpinLock</c>.</summary>
public sealed class BSNonReentrantSpinLock : CommonLibObject
{
    internal BSNonReentrantSpinLock(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSNonReentrantSpinLock? FromHandle(nint address) => address == 0 ? null : new BSNonReentrantSpinLock(address);

    /// <summary><c>RE::BSNonReentrantSpinLock::BSNonReentrantSpinLock()</c></summary>
    public static OwnedValue<BSNonReentrantSpinLock> Create()
    {
        var result = Bindings.BSNonReentrantSpinLock.CreateOverload75443aaef33f10a3();
        return OwnedValue<BSNonReentrantSpinLock>.Create(result, static address => new BSNonReentrantSpinLock(address));
    }
}
