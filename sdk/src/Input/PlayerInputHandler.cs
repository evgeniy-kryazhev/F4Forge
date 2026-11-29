namespace F4Forge.Input;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::PlayerInputHandler</c>.</summary>
public sealed class PlayerInputHandler : CommonLibObject
{
    internal PlayerInputHandler(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static PlayerInputHandler? FromHandle(nint address) => address == 0 ? null : new PlayerInputHandler(address);

    /// <summary>Views the same native address as its primary BSInputEventUser base subobject.</summary>
    public BSInputEventUser AsBSInputEventUser() => ShareLifetime(new BSInputEventUser(Handle));

    /// <summary><c>RE::PlayerInputHandler::PerFrameUpdate()</c></summary>
    public void PerFrameUpdate() =>
        Bindings.PlayerInputHandler.PerFrameUpdate(Handle);

    /// <summary><c>RE::PlayerInputHandler::PlayerInputHandler(RE::PlayerControlsData&amp;)</c></summary>
    public static OwnedValue<PlayerInputHandler> Create(nint data)
    {
        var result = Bindings.PlayerInputHandler.Create(data);
        return OwnedValue<PlayerInputHandler>.Create(result, static address => new PlayerInputHandler(address));
    }
}
