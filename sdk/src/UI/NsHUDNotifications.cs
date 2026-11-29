namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.Strings;

/// <summary>Operations on <c>RE::nsHUDNotifications</c>.</summary>
public static class NsHUDNotifications
{
    /// <summary><c>RE::nsHUDNotifications::IsLocationDiscoveredNotification(const RE::detail::BSFixedString&lt;char, false&gt; *)</c></summary>
    public static bool IsLocationDiscoveredNotification(DetailBSFixedStringOfCharAndFalse? type) =>
        Bindings.NsHUDNotifications.IsLocationDiscoveredNotification(type?.Handle ?? 0);

    /// <summary><c>RE::nsHUDNotifications::IsObjectiveNotification(const RE::detail::BSFixedString&lt;char, false&gt; *)</c></summary>
    public static bool IsObjectiveNotification(DetailBSFixedStringOfCharAndFalse? type) =>
        Bindings.NsHUDNotifications.IsObjectiveNotification(type?.Handle ?? 0);

    /// <summary><c>RE::nsHUDNotifications::IsQuestNotification(const RE::detail::BSFixedString&lt;char, false&gt; *)</c></summary>
    public static bool IsQuestNotification(DetailBSFixedStringOfCharAndFalse? type) =>
        Bindings.NsHUDNotifications.IsQuestNotification(type?.Handle ?? 0);
}
