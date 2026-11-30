namespace F4Forge.Runtime;

using F4Forge.Bridge;
using F4Forge.Forms;

/// <summary>Operations on <c>RE::detail</c>.</summary>
public static class Detail
{
    /// <summary><c>RE::detail::BGSKeywordGetIndexForTypedKeyword(RE::BGSKeyword*, RE::KeywordType)</c></summary>
    public static ushort BGSKeywordGetIndexForTypedKeyword(BGSKeyword? keyword, int type) =>
        Bindings.Detail.BGSKeywordGetIndexForTypedKeyword(keyword?.Handle ?? 0, type);

    /// <summary><c>RE::detail::BGSKeywordGetTypedKeywordByIndex(RE::KeywordType, unsigned short)</c></summary>
    public static BGSKeyword? BGSKeywordGetTypedKeywordByIndex(int type, ushort index)
    {
        var result = Bindings.Detail.BGSKeywordGetTypedKeywordByIndex(type, index);
        return BGSKeyword.FromHandle(result);
    }

    /// <summary><c>RE::detail::GenerateCRC32(std::span&lt;const unsigned char&gt;)</c></summary>
    public static uint GenerateCRC32(nint data) =>
        Bindings.Detail.GenerateCRC32(data);
}
