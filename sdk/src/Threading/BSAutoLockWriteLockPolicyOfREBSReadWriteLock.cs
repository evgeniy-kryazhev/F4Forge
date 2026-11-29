namespace F4Forge.Threading;

using F4Forge.Bridge;

/// <summary>Operations on <c>RE::BSAutoLockWriteLockPolicy&lt;RE::BSReadWriteLock&gt;</c>.</summary>
public static class BSAutoLockWriteLockPolicyOfREBSReadWriteLock
{
    /// <summary><c>RE::BSAutoLockWriteLockPolicy&lt;RE::BSReadWriteLock&gt;::lock(RE::BSReadWriteLock&amp;)</c></summary>
    public static void Lock(BSReadWriteLock mutex)
    {
        ArgumentNullException.ThrowIfNull(mutex);

        Bindings.BSAutoLockWriteLockPolicyOfREBSReadWriteLock.Lock(mutex.Handle);
    }

    /// <summary><c>RE::BSAutoLockWriteLockPolicy&lt;RE::BSReadWriteLock&gt;::unlock(RE::BSReadWriteLock&amp;)</c></summary>
    public static void Unlock(BSReadWriteLock mutex)
    {
        ArgumentNullException.ThrowIfNull(mutex);

        Bindings.BSAutoLockWriteLockPolicyOfREBSReadWriteLock.Unlock(mutex.Handle);
    }
}
