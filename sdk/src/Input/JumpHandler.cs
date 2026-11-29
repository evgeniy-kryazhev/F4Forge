namespace F4Forge.Input;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::JumpHandler</c>.</summary>
public sealed class JumpHandler : CommonLibObject
{
    internal JumpHandler(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static JumpHandler? FromHandle(nint address) => address == 0 ? null : new JumpHandler(address);

    /// <summary><c>RE::JumpHandler::JumpHandler(RE::PlayerControlsData&amp;)</c></summary>
    public static OwnedValue<JumpHandler> Create(nint data)
    {
        var result = Bindings.JumpHandler.Create(data);
        return OwnedValue<JumpHandler>.Create(result, static address => new JumpHandler(address));
    }
}
