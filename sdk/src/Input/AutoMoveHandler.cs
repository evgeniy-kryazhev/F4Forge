namespace F4Forge.Input;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::AutoMoveHandler</c>.</summary>
public sealed class AutoMoveHandler : CommonLibObject
{
    internal AutoMoveHandler(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static AutoMoveHandler? FromHandle(nint address) => address == 0 ? null : new AutoMoveHandler(address);

    /// <summary><c>RE::AutoMoveHandler::AutoMoveHandler(RE::PlayerControlsData&amp;)</c></summary>
    public static OwnedValue<AutoMoveHandler> Create(nint data)
    {
        var result = Bindings.AutoMoveHandler.Create(data);
        return OwnedValue<AutoMoveHandler>.Create(result, static address => new AutoMoveHandler(address));
    }
}
