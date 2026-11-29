namespace F4Forge.Dialogue;

using F4Forge.Bridge;

/// <summary>Operations on <c>RE::DialogueMenuUtils</c>.</summary>
public static class DialogueMenuUtils
{
    /// <summary><c>RE::DialogueMenuUtils::CloseMenu()</c></summary>
    public static void CloseMenu() =>
        Bindings.DialogueMenuUtils.CloseMenu();

    /// <summary><c>RE::DialogueMenuUtils::OpenMenu()</c></summary>
    public static void OpenMenu() =>
        Bindings.DialogueMenuUtils.OpenMenu();

    /// <summary><c>RE::DialogueMenuUtils::ShowSpeechChallengeAnim()</c></summary>
    public static void ShowSpeechChallengeAnim() =>
        Bindings.DialogueMenuUtils.ShowSpeechChallengeAnim();
}
