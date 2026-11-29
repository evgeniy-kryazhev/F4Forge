namespace F4Forge.Threading;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSSpinLock</c>.</summary>
public sealed class BSSpinLock : CommonLibObject
{
    internal BSSpinLock(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSSpinLock? FromHandle(nint address) => address == 0 ? null : new BSSpinLock(address);

    /// <summary><c>RE::BSSpinLock::lock(const char *)</c></summary>
    public void Lock(nint id) =>
        Bindings.BSSpinLock.Lock(Handle, id);

    /// <summary><c>RE::BSSpinLock::try_lock()</c></summary>
    public bool TryLock() =>
        Bindings.BSSpinLock.TryLock(Handle);

    /// <summary><c>RE::BSSpinLock::unlock()</c></summary>
    public void Unlock() =>
        Bindings.BSSpinLock.Unlock(Handle);
}
