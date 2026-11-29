namespace F4Forge.Audio;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::CXAPOBase</c>.</summary>
public sealed class CXAPOBase : CommonLibObject
{
    internal CXAPOBase(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static CXAPOBase? FromHandle(nint address) => address == 0 ? null : new CXAPOBase(address);

    /// <summary><c>RE::CXAPOBase::ValidateFormatDefault(REX::W32::WAVEFORMATEX *, int)</c></summary>
    public int ValidateFormatDefault(nint format, int overwrite) =>
        Bindings.CXAPOBase.ValidateFormatDefault(Handle, format, overwrite);
}
