namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::HUDModeType</c>.</summary>
public sealed class HUDModeType : CommonLibObject
{
    internal HUDModeType(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static HUDModeType? FromHandle(nint address) => address == 0 ? null : new HUDModeType(address);

    /// <summary><c>RE::HUDModeType::HUDModeType(const char *)</c></summary>
    public static OwnedValue<HUDModeType> Create(nint modeString)
    {
        var result = Bindings.HUDModeType.Create(modeString);
        return OwnedValue<HUDModeType>.Create(result, static address => new HUDModeType(address));
    }
}
