namespace F4Forge.Threading;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSReadWriteLock</c>.</summary>
public sealed class BSReadWriteLock : CommonLibObject
{
    internal BSReadWriteLock(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSReadWriteLock? FromHandle(nint address) => address == 0 ? null : new BSReadWriteLock(address);

    /// <summary><c>RE::BSReadWriteLock::lock_read()</c></summary>
    public void LockRead() =>
        Bindings.BSReadWriteLock.LockRead(Handle);

    /// <summary><c>RE::BSReadWriteLock::lock_write()</c></summary>
    public void LockWrite() =>
        Bindings.BSReadWriteLock.LockWrite(Handle);

    /// <summary><c>RE::BSReadWriteLock::try_lock_read()</c></summary>
    public bool TryLockRead() =>
        Bindings.BSReadWriteLock.TryLockRead(Handle);

    /// <summary><c>RE::BSReadWriteLock::try_lock_write()</c></summary>
    public bool TryLockWrite() =>
        Bindings.BSReadWriteLock.TryLockWrite(Handle);

    /// <summary><c>RE::BSReadWriteLock::unlock_read()</c></summary>
    public void UnlockRead() =>
        Bindings.BSReadWriteLock.UnlockRead(Handle);

    /// <summary><c>RE::BSReadWriteLock::unlock_write()</c></summary>
    public void UnlockWrite() =>
        Bindings.BSReadWriteLock.UnlockWrite(Handle);
}
