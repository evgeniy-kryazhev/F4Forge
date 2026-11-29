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

        var result = Bindings.BSAutoLockOfREBSSpinLockAndREBSAutoLockDefaultPolicy.CreateOverloadef50925aa4a3fcca(mutex.Handle);
        return OwnedValue<BSAutoLockOfREBSSpinLockAndREBSAutoLockDefaultPolicy>.Create(result, static address => new BSAutoLockOfREBSSpinLockAndREBSAutoLockDefaultPolicy(address));
    }

    /// <summary><c>RE::BSAutoLock&lt;RE::BSSpinLock, RE::BSAutoLockDefaultPolicy&gt;::BSAutoLock(RE::BSSpinLock*)</c></summary>
    public static OwnedValue<BSAutoLockOfREBSSpinLockAndREBSAutoLockDefaultPolicy> CreateOverloadef280a5aa481c39e(BSSpinLock? mutex)
    {
        var result = Bindings.BSAutoLockOfREBSSpinLockAndREBSAutoLockDefaultPolicy.CreateOverloadef280a5aa481c39e(mutex?.Handle ?? 0);
        return OwnedValue<BSAutoLockOfREBSSpinLockAndREBSAutoLockDefaultPolicy>.Create(result, static address => new BSAutoLockOfREBSSpinLockAndREBSAutoLockDefaultPolicy(address));
    }

    /// <summary><c>RE::BSAutoLock&lt;RE::BSSpinLock, RE::BSAutoLockDefaultPolicy&gt;::BSAutoLock(const RE::BSAutoLock&lt;RE::BSSpinLock, RE::BSAutoLockDefaultPolicy&gt; &amp;)</c></summary>
    public static OwnedValue<BSAutoLockOfREBSSpinLockAndREBSAutoLockDefaultPolicy> Create(BSAutoLockOfREBSSpinLockAndREBSAutoLockDefaultPolicy arg0)
    {
        ArgumentNullException.ThrowIfNull(arg0);

        var result = Bindings.BSAutoLockOfREBSSpinLockAndREBSAutoLockDefaultPolicy.CreateOverloade6306ff54ee4c5fc(arg0.Handle);
        return OwnedValue<BSAutoLockOfREBSSpinLockAndREBSAutoLockDefaultPolicy>.Create(result, static address => new BSAutoLockOfREBSSpinLockAndREBSAutoLockDefaultPolicy(address));
    }
}
