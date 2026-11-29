namespace F4Forge.Quests;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BGSStoryManagerTreeVisitor</c>.</summary>
public sealed class BGSStoryManagerTreeVisitor : CommonLibObject
{
    internal BGSStoryManagerTreeVisitor(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSStoryManagerTreeVisitor? FromHandle(nint address) => address == 0 ? null : new BGSStoryManagerTreeVisitor(address);

    /// <summary><c>RE::BGSStoryManagerTreeVisitor::Revert()</c></summary>
    public void Revert() =>
        Bindings.BGSStoryManagerTreeVisitor.Revert(Handle);

    /// <summary><c>RE::BGSStoryManagerTreeVisitor::VisitBranchNode(RE::BGSStoryManagerBranchNode&amp;)</c></summary>
    public int VisitBranchNode(BGSStoryManagerBranchNode node)
    {
        ArgumentNullException.ThrowIfNull(node);

        return Bindings.BGSStoryManagerTreeVisitor.VisitBranchNode(Handle, node.Handle);
    }

    /// <summary><c>RE::BGSStoryManagerTreeVisitor::VisitQuest(RE::TESQuest&amp;)</c></summary>
    public int VisitQuest(TESQuest quest)
    {
        ArgumentNullException.ThrowIfNull(quest);

        return Bindings.BGSStoryManagerTreeVisitor.VisitQuest(Handle, quest.Handle);
    }

    /// <summary><c>RE::BGSStoryManagerTreeVisitor::VisitQuestNode(RE::BGSStoryManagerQuestNode&amp;, bool)</c></summary>
    public int VisitQuestNode(BGSStoryManagerQuestNode node, bool canReset)
    {
        ArgumentNullException.ThrowIfNull(node);

        return Bindings.BGSStoryManagerTreeVisitor.VisitQuestNode(Handle, node.Handle, canReset);
    }
}
