namespace F4Forge.Threading;

using F4Forge.Bridge;

/// <summary>Operations on <c>RE::BSAutoLockDefaultPolicy&lt;RE::BSSpinLock&gt;</c>.</summary>
public static class BSAutoLockDefaultPolicyOfREBSSpinLock
{
    /// <summary><c>RE::BSAutoLockDefaultPolicy&lt;RE::BSSpinLock&gt;::lock(RE::BSSpinLock&amp;)</c></summary>
    public static void Lock(BSSpinLock mutex)
    {
        ArgumentNullException.ThrowIfNull(mutex);

        Bindings.BSAutoLockDefaultPolicyOfREBSSpinLock.Lock(mutex.Handle);
    }

    /// <summary><c>RE::BSAutoLockDefaultPolicy&lt;RE::BSSpinLock&gt;::unlock(RE::BSSpinLock&amp;)</c></summary>
    public static void Unlock(BSSpinLock mutex)
    {
        ArgumentNullException.ThrowIfNull(mutex);

        Bindings.BSAutoLockDefaultPolicyOfREBSSpinLock.Unlock(mutex.Handle);
    }
}
