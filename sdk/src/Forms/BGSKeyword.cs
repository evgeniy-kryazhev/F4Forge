namespace F4Forge.Forms;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BGSKeyword</c>.</summary>
public sealed class BGSKeyword : CommonLibObject, IGameForm<BGSKeyword>
{
    internal BGSKeyword(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSKeyword? FromHandle(nint address) => address == 0 ? null : new BGSKeyword(address);

    /// <summary>Views the same native address as its primary TESForm base subobject.</summary>
    public TESForm AsTESForm() => ShareLifetime(new TESForm(Handle));

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary>The native form record type used for typed game and mod lookup.</summary>
    public static int FormTypeId => 0x04;

    /// <summary><c>RE::BGSKeyword::GetIndexForTypedKeyword(const RE::BGSKeyword*, RE::KeywordType)</c></summary>
    public static ushort GetIndexForTypedKeyword(BGSKeyword? keyword, int type) =>
        Bindings.BGSKeyword.GetIndexForTypedKeyword(keyword?.Handle ?? 0, type);

    /// <summary><c>RE::BGSKeyword::GetTypedKeywordByIndex(RE::KeywordType, unsigned short)</c></summary>
    public static BGSKeyword? GetTypedKeywordByIndex(int type, ushort index)
    {
        var result = Bindings.BGSKeyword.GetTypedKeywordByIndex(type, index);
        return BGSKeyword.FromHandle(result);
    }

    /// <summary><c>RE::BGSKeyword::GetTypedKeywords()</c></summary>
    public static NativeValue GetTypedKeywords() =>
        Bindings.BGSKeyword.GetTypedKeywords();
}
