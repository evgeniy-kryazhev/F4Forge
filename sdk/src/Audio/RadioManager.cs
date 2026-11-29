namespace F4Forge.Audio;

using F4Forge.Bridge;

/// <summary>Operations on <c>RE::RadioManager</c>.</summary>
public static class RadioManager
{
    /// <summary><c>RE::RadioManager::EnablePlayerRadio(bool, bool)</c></summary>
    public static void EnablePlayerRadio(bool enable, bool playOnOffSound) =>
        Bindings.RadioManager.EnablePlayerRadio(enable, playOnOffSound);

    /// <summary><c>RE::RadioManager::QCurrentPlayerFreq()</c></summary>
    public static float QCurrentPlayerFreq() =>
        Bindings.RadioManager.QCurrentPlayerFreq();

    /// <summary><c>RE::RadioManager::QPlayerRadioEnabled()</c></summary>
    public static bool QPlayerRadioEnabled() =>
        Bindings.RadioManager.QPlayerRadioEnabled();
}
