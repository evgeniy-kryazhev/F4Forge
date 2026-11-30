namespace F4Forge.Forms;

using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BGSAction</c>.</summary>
public sealed class BGSAction : CommonLibObject, IGameForm<BGSAction>
{
    internal BGSAction(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSAction? FromHandle(nint address) => address == 0 ? null : new BGSAction(address);

    /// <summary>Views the same native address as its primary BGSKeyword base subobject.</summary>
    public BGSKeyword AsBGSKeyword() => ShareLifetime(new BGSKeyword(Handle));

    /// <summary>Views the same native address as its primary TESForm base subobject.</summary>
    public TESForm AsTESForm() => ShareLifetime(new TESForm(Handle));

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary>The native form record type used for typed game and mod lookup.</summary>
    public static int FormTypeId => 0x06;
}
