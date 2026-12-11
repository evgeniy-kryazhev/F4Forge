using F4Forge.Net.Operations;

namespace F4Forge.Net.UI.Commands;

/// <summary>Sends a button release by engine event name and returns whether it was handled.</summary>
public sealed record OnButtonEventRelease(string EventName) : ICommand<bool>
{
    /// <inheritdoc />
    public string MethodName => "ui.barter.on_button_event_release";

    /// <inheritdoc />
    public object Arguments => new { EventName };
}
