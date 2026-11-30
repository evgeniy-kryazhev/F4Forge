namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::hkCriticalSectionLock</c>.</summary>
public sealed class HkCriticalSectionLock : CommonLibObject
{
    internal HkCriticalSectionLock(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static HkCriticalSectionLock? FromHandle(nint address) => address == 0 ? null : new HkCriticalSectionLock(address);

    /// <summary><c>RE::hkCriticalSectionLock::hkCriticalSectionLock(RE::hkCriticalSection*)</c></summary>
    public static OwnedValue<HkCriticalSectionLock> Create(HkCriticalSection? section)
    {
        var result = Bindings.HkCriticalSectionLock.Create(section?.Handle ?? 0);
        return OwnedValue<HkCriticalSectionLock>.Create(result, static address => new HkCriticalSectionLock(address));
    }
}
