namespace F4Forge.Input;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::LookHandler</c>.</summary>
public sealed class LookHandler : CommonLibObject
{
    internal LookHandler(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static LookHandler? FromHandle(nint address) => address == 0 ? null : new LookHandler(address);

    /// <summary><c>RE::LookHandler::LookHandler(RE::PlayerControlsData&amp;)</c></summary>
    public static OwnedValue<LookHandler> Create(nint data)
    {
        var result = Bindings.LookHandler.Create(data);
        return OwnedValue<LookHandler>.Create(result, static address => new LookHandler(address));
    }
}
