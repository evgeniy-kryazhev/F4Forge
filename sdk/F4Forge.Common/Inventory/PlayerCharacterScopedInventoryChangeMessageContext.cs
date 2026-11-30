namespace F4Forge.Inventory;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::PlayerCharacter::ScopedInventoryChangeMessageContext</c>.</summary>
public sealed class PlayerCharacterScopedInventoryChangeMessageContext : CommonLibObject
{
    internal PlayerCharacterScopedInventoryChangeMessageContext(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static PlayerCharacterScopedInventoryChangeMessageContext? FromHandle(nint address) => address == 0 ? null : new PlayerCharacterScopedInventoryChangeMessageContext(address);

    /// <summary><c>RE::PlayerCharacter::ScopedInventoryChangeMessageContext::ScopedInventoryChangeMessageContext(bool, bool)</c></summary>
    public static OwnedValue<PlayerCharacterScopedInventoryChangeMessageContext> Create(
        bool suppressMessages,
        bool suppressAudio)
    {
        var result = Bindings.PlayerCharacterScopedInventoryChangeMessageContext.Create(suppressMessages, suppressAudio);
        return OwnedValue<PlayerCharacterScopedInventoryChangeMessageContext>.Create(result, static address => new PlayerCharacterScopedInventoryChangeMessageContext(address));
    }
}
