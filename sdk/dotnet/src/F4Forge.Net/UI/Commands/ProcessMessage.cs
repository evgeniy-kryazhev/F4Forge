using F4Forge.Net.Operations;

namespace F4Forge.Net.UI.Commands;

/// <summary>Sends a supported message to the open barter menu and returns its result.</summary>
/// <param name="MessageType">The message to send.</param>
/// <param name="InContainer">Required for an inventory update and omitted for payload-free messages.</param>
/// <remarks>Menu lifecycle messages are managed by the game's UI stack.</remarks>
public sealed record ProcessMessage(BarterMessageType MessageType, bool? InContainer = null) : ICommand<BarterMessageResult>
{
    /// <inheritdoc />
    public string MethodName => "ui.barter.process_message";

    /// <inheritdoc />
    public object Arguments => new { MessageType = (int)MessageType, InContainer };
}
