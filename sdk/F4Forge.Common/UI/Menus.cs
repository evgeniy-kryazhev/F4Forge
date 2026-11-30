using System.Runtime.InteropServices;

namespace F4Forge.UI;

using F4Forge.Bridge;

/// <summary>Queries Fallout 4 menus and receives their open and close notifications.</summary>
public static class Menus
{
    private static readonly MenuNotifications Notifications =
        new(Bindings.UI.GetSingleton, Events.MenuOpenCloseEvent.ObserveUI);

    /// <summary>Checks the engine menu stack by name. Returns false when the UI or menu is unavailable.</summary>
    public static bool IsOpen(string menuName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(menuName);
        if (menuName.Contains('\0'))
        {
            throw new ArgumentException("A menu name cannot contain a null character.", nameof(menuName));
        }

        var ui = Bindings.UI.GetSingleton();
        if (ui == 0)
        {
            return false;
        }

        var text = Marshal.StringToCoTaskMemUTF8(menuName);
        try
        {
            using var name = Bindings.DetailBSFixedStringOfCharAndFalse.CreateOverloadd476bb224ba048d2(text);
            return Bindings.UI.GetMenuOpen(ui, name.Address);
        }
        finally
        {
            Marshal.FreeCoTaskMem(text);
        }
    }

    /// <summary>Raised on the notifying thread with the menu name and whether it is opening.</summary>
    public static event EventHandler<Events.MenuOpenCloseEvent> OnOpenClose
    {
        add => Notifications.Add(value);
        remove => Notifications.Remove(value);
    }
}
