namespace F4Forge.Threading;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSAutoLock&lt;RE::BSReadWriteLock, RE::BSAutoLockWriteLockPolicy&gt;</c>.</summary>
public sealed class BSAutoLockOfREBSReadWriteLockAndREBSAutoLockWriteLockPolicy : CommonLibObject
{
    internal BSAutoLockOfREBSReadWriteLockAndREBSAutoLockWriteLockPolicy(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSAutoLockOfREBSReadWriteLockAndREBSAutoLockWriteLockPolicy? FromHandle(nint address) => address == 0 ? null : new BSAutoLockOfREBSReadWriteLockAndREBSAutoLockWriteLockPolicy(address);

    /// <summary><c>RE::BSAutoLock&lt;RE::BSReadWriteLock, RE::BSAutoLockWriteLockPolicy&gt;::BSAutoLock(RE::BSReadWriteLock&amp;)</c></summary>
    public static OwnedValue<BSAutoLockOfREBSReadWriteLockAndREBSAutoLockWriteLockPolicy> CreateOverloadb306ea1bd2709aa3(BSReadWriteLock mutex)
    {
        ArgumentNullException.ThrowIfNull(mutex);

        var result = Bindings.BSAutoLockOfREBSReadWriteLockAndREBSAutoLockWriteLockPolicy.CreateOverloadb306ea1bd2709aa3(mutex.Handle);
        return OwnedValue<BSAutoLockOfREBSReadWriteLockAndREBSAutoLockWriteLockPolicy>.Create(result, static address => new BSAutoLockOfREBSReadWriteLockAndREBSAutoLockWriteLockPolicy(address));
    }

    /// <summary><c>RE::BSAutoLock&lt;RE::BSReadWriteLock, RE::BSAutoLockWriteLockPolicy&gt;::BSAutoLock(RE::BSReadWriteLock*)</c></summary>
    public static OwnedValue<BSAutoLockOfREBSReadWriteLockAndREBSAutoLockWriteLockPolicy> CreateOverloadb2f9521bd2650dff(BSReadWriteLock? mutex)
    {
        var result = Bindings.BSAutoLockOfREBSReadWriteLockAndREBSAutoLockWriteLockPolicy.CreateOverloadb2f9521bd2650dff(mutex?.Handle ?? 0);
        return OwnedValue<BSAutoLockOfREBSReadWriteLockAndREBSAutoLockWriteLockPolicy>.Create(result, static address => new BSAutoLockOfREBSReadWriteLockAndREBSAutoLockWriteLockPolicy(address));
    }

    /// <summary><c>RE::BSAutoLock&lt;RE::BSReadWriteLock, RE::BSAutoLockWriteLockPolicy&gt;::BSAutoLock(const RE::BSAutoLock&lt;RE::BSReadWriteLock, RE::BSAutoLockWriteLockPolicy&gt; &amp;)</c></summary>
    public static OwnedValue<BSAutoLockOfREBSReadWriteLockAndREBSAutoLockWriteLockPolicy> Create(BSAutoLockOfREBSReadWriteLockAndREBSAutoLockWriteLockPolicy arg0)
    {
        ArgumentNullException.ThrowIfNull(arg0);

        var result = Bindings.BSAutoLockOfREBSReadWriteLockAndREBSAutoLockWriteLockPolicy.CreateOverloadff2ce16e2cbed5b8(arg0.Handle);
        return OwnedValue<BSAutoLockOfREBSReadWriteLockAndREBSAutoLockWriteLockPolicy>.Create(result, static address => new BSAutoLockOfREBSReadWriteLockAndREBSAutoLockWriteLockPolicy(address));
    }
}
