namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::hkCriticalSection</c>.</summary>
public sealed class HkCriticalSection : CommonLibObject
{
    internal HkCriticalSection(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static HkCriticalSection? FromHandle(nint address) => address == 0 ? null : new HkCriticalSection(address);

    /// <summary><c>RE::hkCriticalSection::Enter()</c></summary>
    public void Enter() =>
        Bindings.HkCriticalSection.Enter(Handle);

    /// <summary><c>RE::hkCriticalSection::Leave()</c></summary>
    public void Leave() =>
        Bindings.HkCriticalSection.Leave(Handle);

    /// <summary><c>RE::hkCriticalSection::hkCriticalSection(int)</c></summary>
    public static OwnedValue<HkCriticalSection> Create(int spinCount)
    {
        var result = Bindings.HkCriticalSection.Create(spinCount);
        return OwnedValue<HkCriticalSection>.Create(result, static address => new HkCriticalSection(address));
    }
}
