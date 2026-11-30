namespace F4Forge.UI;

using F4Forge.Bridge;

/// <summary>Operations on <c>RE::SendHUDMessage</c>.</summary>
public static class SendHUDMessage
{
    /// <summary><c>RE::SendHUDMessage::PopHUDMode(const RE::HUDModeType&amp;)</c></summary>
    public static void PopHUDMode(HUDModeType hudMode)
    {
        ArgumentNullException.ThrowIfNull(hudMode);

        Bindings.SendHUDMessage.PopHUDMode(hudMode.Handle);
    }

    /// <summary><c>RE::SendHUDMessage::PushHUDMode(const RE::HUDModeType&amp;)</c></summary>
    public static void PushHUDMode(HUDModeType hudMode)
    {
        ArgumentNullException.ThrowIfNull(hudMode);

        Bindings.SendHUDMessage.PushHUDMode(hudMode.Handle);
    }

    /// <summary><c>RE::SendHUDMessage::SetPowerArmorMode(bool)</c></summary>
    public static void SetPowerArmorMode(bool inPowerArmor) =>
        Bindings.SendHUDMessage.SetPowerArmorMode(inPowerArmor);

    /// <summary><c>RE::SendHUDMessage::ShowHUDMessage(const char *, const char *, bool, bool)</c></summary>
    public static void ShowHUDMessage(nint message, nint sound, bool throttle, bool warning) =>
        Bindings.SendHUDMessage.ShowHUDMessage(message, sound, throttle, warning);
}
