using F4Forge.Net.Events;

namespace F4Forge.Net.UI.DearModdingUi.Events;

internal sealed record SettingChangedEvent(string Owner, string Page, string Setting, object? Value) : IGameEvent
{
    public static string EventName => "dmui.setting.changed";
}
