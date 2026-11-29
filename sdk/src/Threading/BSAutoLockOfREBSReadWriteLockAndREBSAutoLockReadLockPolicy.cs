namespace F4Forge.Threading;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSAutoLock&lt;RE::BSReadWriteLock, RE::BSAutoLockReadLockPolicy&gt;</c>.</summary>
public sealed class BSAutoLockOfREBSReadWriteLockAndREBSAutoLockReadLockPolicy : CommonLibObject
{
    internal BSAutoLockOfREBSReadWriteLockAndREBSAutoLockReadLockPolicy(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSAutoLockOfREBSReadWriteLockAndREBSAutoLockReadLockPolicy? FromHandle(nint address) => address == 0 ? null : new BSAutoLockOfREBSReadWriteLockAndREBSAutoLockReadLockPolicy(address);

    /// <summary><c>RE::BSAutoLock&lt;RE::BSReadWriteLock, RE::BSAutoLockReadLockPolicy&gt;::BSAutoLock(RE::BSReadWriteLock&amp;)</c></summary>
    public static OwnedValue<BSAutoLockOfREBSReadWriteLockAndREBSAutoLockReadLockPolicy> CreateOverload668937a452933ea0(BSReadWriteLock mutex)
    {
        ArgumentNullException.ThrowIfNull(mutex);

        var result = Bindings.BSAutoLockOfREBSReadWriteLockAndREBSAutoLockReadLockPolicy.CreateOverload668937a452933ea0(mutex.Handle);
        return OwnedValue<BSAutoLockOfREBSReadWriteLockAndREBSAutoLockReadLockPolicy>.Create(result, static address => new BSAutoLockOfREBSReadWriteLockAndREBSAutoLockReadLockPolicy(address));
    }

    /// <summary><c>RE::BSAutoLock&lt;RE::BSReadWriteLock, RE::BSAutoLockReadLockPolicy&gt;::BSAutoLock(RE::BSReadWriteLock*)</c></summary>
    public static OwnedValue<BSAutoLockOfREBSReadWriteLockAndREBSAutoLockReadLockPolicy> CreateOverload66b1bfa452b577cc(BSReadWriteLock? mutex)
    {
        var result = Bindings.BSAutoLockOfREBSReadWriteLockAndREBSAutoLockReadLockPolicy.CreateOverload66b1bfa452b577cc(mutex?.Handle ?? 0);
        return OwnedValue<BSAutoLockOfREBSReadWriteLockAndREBSAutoLockReadLockPolicy>.Create(result, static address => new BSAutoLockOfREBSReadWriteLockAndREBSAutoLockReadLockPolicy(address));
    }

    /// <summary><c>RE::BSAutoLock&lt;RE::BSReadWriteLock, RE::BSAutoLockReadLockPolicy&gt;::BSAutoLock(const RE::BSAutoLock&lt;RE::BSReadWriteLock, RE::BSAutoLockReadLockPolicy&gt; &amp;)</c></summary>
    public static OwnedValue<BSAutoLockOfREBSReadWriteLockAndREBSAutoLockReadLockPolicy> Create(BSAutoLockOfREBSReadWriteLockAndREBSAutoLockReadLockPolicy arg0)
    {
        ArgumentNullException.ThrowIfNull(arg0);

        var result = Bindings.BSAutoLockOfREBSReadWriteLockAndREBSAutoLockReadLockPolicy.CreateOverloadc3075a00cd932474(arg0.Handle);
        return OwnedValue<BSAutoLockOfREBSReadWriteLockAndREBSAutoLockReadLockPolicy>.Create(result, static address => new BSAutoLockOfREBSReadWriteLockAndREBSAutoLockReadLockPolicy(address));
    }
}
