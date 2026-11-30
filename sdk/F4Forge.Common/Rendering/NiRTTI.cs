namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::NiRTTI</c>.</summary>
public sealed class NiRTTI : CommonLibObject
{
    internal NiRTTI(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static NiRTTI? FromHandle(nint address) => address == 0 ? null : new NiRTTI(address);

    /// <summary><c>RE::NiRTTI::GetBaseRTTI() const</c></summary>
    public NiRTTI? GetBaseRTTI()
    {
        var result = Bindings.NiRTTI.GetBaseRTTI(Handle);
        return ShareLifetime(NiRTTI.FromHandle(result));
    }

    /// <summary><c>RE::NiRTTI::GetName() const</c></summary>
    public nint GetName() =>
        Bindings.NiRTTI.GetName(Handle);

    /// <summary><c>RE::NiRTTI::IsKindOf(const RE::NiRTTI*) const</c></summary>
    public bool IsKindOf(NiRTTI? rtti) =>
        Bindings.NiRTTI.IsKindOf(Handle, rtti?.Handle ?? 0);

    /// <summary><c>RE::NiRTTI::NiRTTI(const char *, const RE::NiRTTI*)</c></summary>
    public static OwnedValue<NiRTTI> Create(nint name, NiRTTI? baseRTTI)
    {
        var result = Bindings.NiRTTI.CreateOverloada4d0056181b9cec(name, baseRTTI?.Handle ?? 0);
        return OwnedValue<NiRTTI>.Create(result, static address => new NiRTTI(address));
    }
}
