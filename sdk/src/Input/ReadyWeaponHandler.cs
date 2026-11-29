namespace F4Forge.Input;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::ReadyWeaponHandler</c>.</summary>
public sealed class ReadyWeaponHandler : CommonLibObject
{
    internal ReadyWeaponHandler(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ReadyWeaponHandler? FromHandle(nint address) => address == 0 ? null : new ReadyWeaponHandler(address);

    /// <summary><c>RE::ReadyWeaponHandler::ReadyWeaponHandler(RE::PlayerControlsData&amp;)</c></summary>
    public static OwnedValue<ReadyWeaponHandler> Create(nint data)
    {
        var result = Bindings.ReadyWeaponHandler.Create(data);
        return OwnedValue<ReadyWeaponHandler>.Create(result, static address => new ReadyWeaponHandler(address));
    }
}
