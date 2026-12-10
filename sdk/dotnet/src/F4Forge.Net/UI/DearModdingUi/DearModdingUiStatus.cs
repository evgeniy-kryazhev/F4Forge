namespace F4Forge.Net.UI.DearModdingUi;

internal sealed record DearModdingUiStatus(string State, bool RegistrationOpen)
{
    internal bool CanUpdate => State is "pending" or "connected";
}
