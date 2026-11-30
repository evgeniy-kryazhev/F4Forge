namespace F4Forge.Quests;

using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::BGSStoryManagerBranchNode</c>.</summary>
public sealed class BGSStoryManagerBranchNode : CommonLibObject, IGameForm<BGSStoryManagerBranchNode>
{
    internal BGSStoryManagerBranchNode(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSStoryManagerBranchNode? FromHandle(nint address) => address == 0 ? null : new BGSStoryManagerBranchNode(address);

    /// <summary>Views the same native address as its primary BGSStoryManagerNodeBase base subobject.</summary>
    public BGSStoryManagerNodeBase AsBGSStoryManagerNodeBase() => ShareLifetime(new BGSStoryManagerNodeBase(Handle));

    /// <summary>Views the same native address as its primary BGSStoryManagerTreeForm base subobject.</summary>
    public BGSStoryManagerTreeForm AsBGSStoryManagerTreeForm() => ShareLifetime(new BGSStoryManagerTreeForm(Handle));

    /// <summary>Views the same native address as its primary TESForm base subobject.</summary>
    public TESForm AsTESForm() => ShareLifetime(new TESForm(Handle));

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary>The native form record type used for typed game and mod lookup.</summary>
    public static int FormTypeId => 0x74;
}
