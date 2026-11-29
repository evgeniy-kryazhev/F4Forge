namespace F4Forge.Dialogue;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;
using F4Forge.World;

/// <summary>Typed view of <c>RE::TESTopic</c>.</summary>
public sealed class TESTopic : CommonLibObject, IGameForm<TESTopic>
{
    internal TESTopic(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TESTopic? FromHandle(nint address) => address == 0 ? null : new TESTopic(address);

    /// <summary>Views the same native address as its primary TESForm base subobject.</summary>
    public TESForm AsTESForm() => ShareLifetime(new TESForm(Handle));

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary>The native form record type used for typed game and mod lookup.</summary>
    public static int FormTypeId => 0x4E;

    /// <summary><c>RE::TESTopic::InitDialogueItem(RE::DialogueItem&amp;, RE::TESObjectREFR*, RE::TESObjectREFR*, RE::TESTopicInfo*, RE::TESTopic*, RE::BSSimpleList&lt;RE::DialogueItem *&gt; *)</c></summary>
    public bool InitDialogueItem(
        DialogueItem outItem,
        TESObjectREFR? speaker,
        TESObjectREFR? target,
        TESTopicInfo? info,
        TESTopic? previousTopic,
        nint conversationList)
    {
        ArgumentNullException.ThrowIfNull(outItem);

        return Bindings.TESTopic.InitDialogueItem(
            Handle,
            outItem.Handle,
            speaker?.Handle ?? 0,
            target?.Handle ?? 0,
            info?.Handle ?? 0,
            previousTopic?.Handle ?? 0,
            conversationList);
    }
}
