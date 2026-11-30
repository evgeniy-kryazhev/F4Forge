namespace F4Forge.Quests;

using F4Forge.Bridge;

/// <summary>Operations on <c>RE::BGSQuestInstanceText</c>.</summary>
public static class BGSQuestInstanceText
{
    /// <summary><c>RE::BGSQuestInstanceText::ParseString(RE::BSStringT&lt;char, 65535, RE::DynamicMemoryManagementPol&gt; *, const RE::TESQuest*, unsigned int)</c></summary>
    public static void ParseString(nint inOutText, TESQuest? quest, uint instanceID) =>
        Bindings.BGSQuestInstanceText.ParseString(inOutText, quest?.Handle ?? 0, instanceID);
}
