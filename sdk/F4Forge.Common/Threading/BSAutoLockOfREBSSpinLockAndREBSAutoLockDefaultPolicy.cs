namespace F4Forge.Threading;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSAutoLock&lt;RE::BSSpinLock, RE::BSAutoLockDefaultPolicy&gt;</c>.</summary>
public sealed class BSAutoLockOfREBSSpinLockAndREBSAutoLockDefaultPolicy : CommonLibObject
{
    internal BSAutoLockOfREBSSpinLockAndREBSAutoLockDefaultPolicy(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSAutoLockOfREBSSpinLockAndREBSAutoLockDefaultPolicy? FromHandle(nint address) => address == 0 ? null : new BSAutoLockOfREBSSpinLockAndREBSAutoLockDefaultPolicy(address);

    /// <summary><c>RE::BSAutoLock&lt;RE::BSSpinLock, RE::BSAutoLockDefaultPolicy&gt;::BSAutoLock(RE::BSSpinLock&amp;)</c></summary>
    public static OwnedValue<BSAutoLockOfREBSSpinLockAndREBSAutoLockDefaultPolicy> CreateOverloadef50925aa4a3fcca(BSSpinLock mutex)
    {
        ArgumentNullException.ThrowIfNull(mutex);

        var result = Bindings.F4ForgeBSAutoLockOfBSSpinLockAndBSAutoLockDefaultPolicy177.CreateOverloadd02f368186c01500(mutex.Handle);
        return OwnedValue<BSAutoLockOfREBSSpinLockAndREBSAutoLockDefaultPolicy>.Create(result, static address => new BSAutoLockOfREBSSpinLockAndREBSAutoLockDefaultPolicy(address));
    }

    /// <summary><c>RE::BSAutoLock&lt;RE::BSSpinLock, RE::BSAutoLockDefaultPolicy&gt;::BSAutoLock(RE::BSSpinLock*)</c></summary>
    public static OwnedValue<BSAutoLockOfREBSSpinLockAndREBSAutoLockDefaultPolicy> CreateOverloadef280a5aa481c39e(BSSpinLock? mutex)
    {
        var result = Bindings.F4ForgeBSAutoLockOfBSSpinLockAndBSAutoLockDefaultPolicy177.CreateOverloadd0583e8186e327ac(mutex?.Handle ?? 0);
        return OwnedValue<BSAutoLockOfREBSSpinLockAndREBSAutoLockDefaultPolicy>.Create(result, static address => new BSAutoLockOfREBSSpinLockAndREBSAutoLockDefaultPolicy(address));
    }
}
