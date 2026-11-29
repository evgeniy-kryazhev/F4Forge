namespace F4Forge.Input;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::HeldStateHandler</c>.</summary>
public sealed class HeldStateHandler : CommonLibObject
{
    internal HeldStateHandler(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static HeldStateHandler? FromHandle(nint address) => address == 0 ? null : new HeldStateHandler(address);

    /// <summary>Views the same native address as its primary PlayerInputHandler base subobject.</summary>
    public PlayerInputHandler AsPlayerInputHandler() => ShareLifetime(new PlayerInputHandler(Handle));

    /// <summary>Views the same native address as its primary BSInputEventUser base subobject.</summary>
    public BSInputEventUser AsBSInputEventUser() => ShareLifetime(new BSInputEventUser(Handle));

    /// <summary><c>RE::HeldStateHandler::HeldStateHandler(RE::PlayerControlsData&amp;)</c></summary>
    public static OwnedValue<HeldStateHandler> Create(nint data)
    {
        var result = Bindings.HeldStateHandler.Create(data);
        return OwnedValue<HeldStateHandler>.Create(result, static address => new HeldStateHandler(address));
    }

    /// <summary><c>RE::HeldStateHandler::SetHeldStateActive(bool)</c></summary>
    public void SetHeldStateActive(bool flag) =>
        Bindings.HeldStateHandler.SetHeldStateActive(Handle, flag);

    /// <summary><c>RE::HeldStateHandler::UpdateHeldStateActive(const RE::ButtonEvent*)</c></summary>
    public void UpdateHeldStateActive(ButtonEvent? @event) =>
        Bindings.HeldStateHandler.UpdateHeldStateActive(Handle, @event?.Handle ?? 0);
}
