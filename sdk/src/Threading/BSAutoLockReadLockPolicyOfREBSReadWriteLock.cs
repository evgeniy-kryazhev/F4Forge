namespace F4Forge.Threading;

using F4Forge.Bridge;

/// <summary>Operations on <c>RE::BSAutoLockReadLockPolicy&lt;RE::BSReadWriteLock&gt;</c>.</summary>
public static class BSAutoLockReadLockPolicyOfREBSReadWriteLock
{
    /// <summary><c>RE::BSAutoLockReadLockPolicy&lt;RE::BSReadWriteLock&gt;::lock(RE::BSReadWriteLock&amp;)</c></summary>
    public static void Lock(BSReadWriteLock mutex)
    {
        ArgumentNullException.ThrowIfNull(mutex);

        Bindings.BSAutoLockReadLockPolicyOfREBSReadWriteLock.Lock(mutex.Handle);
    }

    /// <summary><c>RE::BSAutoLockReadLockPolicy&lt;RE::BSReadWriteLock&gt;::unlock(RE::BSReadWriteLock&amp;)</c></summary>
    public static void Unlock(BSReadWriteLock mutex)
    {
        ArgumentNullException.ThrowIfNull(mutex);

        Bindings.BSAutoLockReadLockPolicyOfREBSReadWriteLock.Unlock(mutex.Handle);
    }
}
