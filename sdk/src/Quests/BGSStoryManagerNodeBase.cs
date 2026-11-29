namespace F4Forge.Quests;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::BGSStoryManagerNodeBase</c>.</summary>
public sealed class BGSStoryManagerNodeBase : CommonLibObject
{
    internal BGSStoryManagerNodeBase(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSStoryManagerNodeBase? FromHandle(nint address) => address == 0 ? null : new BGSStoryManagerNodeBase(address);

    /// <summary>Views the same native address as its primary BGSStoryManagerTreeForm base subobject.</summary>
    public BGSStoryManagerTreeForm AsBGSStoryManagerTreeForm() => ShareLifetime(new BGSStoryManagerTreeForm(Handle));

    /// <summary>Views the same native address as its primary TESForm base subobject.</summary>
    public TESForm AsTESForm() => ShareLifetime(new TESForm(Handle));

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary><c>RE::BGSStoryManagerNodeBase::GetQuestsStarted() const</c></summary>
    public uint GetQuestsStarted() =>
        Bindings.BGSStoryManagerNodeBase.GetQuestsStarted(Handle);
}
