namespace F4Forge.Quests;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::BGSStoryManagerTreeForm</c>.</summary>
public sealed class BGSStoryManagerTreeForm : CommonLibObject
{
    internal BGSStoryManagerTreeForm(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSStoryManagerTreeForm? FromHandle(nint address) => address == 0 ? null : new BGSStoryManagerTreeForm(address);

    /// <summary>Views the same native address as its primary TESForm base subobject.</summary>
    public TESForm AsTESForm() => ShareLifetime(new TESForm(Handle));

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary><c>RE::BGSStoryManagerTreeForm::AcceptVisitor(RE::BGSStoryManagerTreeVisitor&amp;)</c></summary>
    public int AcceptVisitor(BGSStoryManagerTreeVisitor visitor)
    {
        ArgumentNullException.ThrowIfNull(visitor);

        return Bindings.BGSStoryManagerTreeForm.AcceptVisitor(Handle, visitor.Handle);
    }

    /// <summary><c>RE::BGSStoryManagerTreeForm::GetChild(unsigned int) const</c></summary>
    public BGSStoryManagerTreeForm? GetChild(uint index)
    {
        var result = Bindings.BGSStoryManagerTreeForm.GetChild(Handle, index);
        return ShareLifetime(BGSStoryManagerTreeForm.FromHandle(result));
    }

    /// <summary><c>RE::BGSStoryManagerTreeForm::QChildCount() const</c></summary>
    public uint QChildCount() =>
        Bindings.BGSStoryManagerTreeForm.QChildCount(Handle);

    /// <summary><c>RE::BGSStoryManagerTreeForm::QConditions()</c></summary>
    public TESCondition? QConditions()
    {
        var result = Bindings.BGSStoryManagerTreeForm.QConditions(Handle);
        return ShareLifetime(TESCondition.FromHandle(result));
    }
}
