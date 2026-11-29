namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::HUDSubtitleDisplayData</c>.</summary>
public sealed class HUDSubtitleDisplayData : CommonLibObject
{
    internal HUDSubtitleDisplayData(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static HUDSubtitleDisplayData? FromHandle(nint address) => address == 0 ? null : new HUDSubtitleDisplayData(address);

    /// <summary><c>RE::HUDSubtitleDisplayData::operator!=(const RE::HUDSubtitleDisplayData&amp;)</c></summary>
    public bool OperatorNotEqual(HUDSubtitleDisplayData rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        return Bindings.HUDSubtitleDisplayData.OperatorNotEqual(Handle, rhs.Handle);
    }

    /// <summary><c>RE::HUDSubtitleDisplayData::operator==(const RE::HUDSubtitleDisplayData&amp;)</c></summary>
    public bool OperatorEqual(HUDSubtitleDisplayData rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        return Bindings.HUDSubtitleDisplayData.OperatorEqual(Handle, rhs.Handle);
    }
}
