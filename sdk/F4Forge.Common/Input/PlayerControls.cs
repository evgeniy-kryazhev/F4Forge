namespace F4Forge.Input;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::PlayerControls</c>.</summary>
public sealed class PlayerControls : CommonLibObject
{
    internal PlayerControls(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static PlayerControls? FromHandle(nint address) => address == 0 ? null : new PlayerControls(address);

    /// <summary>Views the same native address as its primary BSInputEventReceiver base subobject.</summary>
    public BSInputEventReceiver AsBSInputEventReceiver() => ShareLifetime(new BSInputEventReceiver(Handle));

    /// <summary><c>RE::PlayerControls::DoAction(RE::DEFAULT_OBJECT, RE::ActionInput::ACTIONPRIORITY)</c></summary>
    public bool DoAction(int action, int priority) =>
        Bindings.PlayerControls.DoAction(Handle, action, priority);

    /// <summary><c>RE::PlayerControls::GetSingleton()</c></summary>
    public static PlayerControls? GetSingleton()
    {
        var result = Bindings.PlayerControls.GetSingleton();
        return PlayerControls.FromHandle(result);
    }

    /// <summary><c>RE::PlayerControls::RegisterHandler(RE::HeldStateHandler*)</c></summary>
    public void RegisterHandler(HeldStateHandler? handler) =>
        Bindings.PlayerControls.RegisterHandlerOverload9cd21234428cfb66(Handle, handler?.Handle ?? 0);

    /// <summary><c>RE::PlayerControls::RegisterHandler(RE::PlayerInputHandler*)</c></summary>
    public void RegisterHandler(PlayerInputHandler? handler) =>
        Bindings.PlayerControls.RegisterHandlerOverloada4076bb4a9e0c53b(Handle, handler?.Handle ?? 0);
}
