namespace F4Forge.Input;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::SneakHandler</c>.</summary>
public sealed class SneakHandler : CommonLibObject
{
    internal SneakHandler(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static SneakHandler? FromHandle(nint address) => address == 0 ? null : new SneakHandler(address);

    /// <summary><c>RE::SneakHandler::SneakHandler(RE::PlayerControlsData&amp;)</c></summary>
    public static OwnedValue<SneakHandler> Create(nint data)
    {
        var result = Bindings.SneakHandler.Create(data);
        return OwnedValue<SneakHandler>.Create(result, static address => new SneakHandler(address));
    }
}
