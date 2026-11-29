namespace F4Forge.Runtime;

using F4Forge.Animation;
using F4Forge.Bridge;
using F4Forge.Rendering;
using F4Forge.Strings;

/// <summary>Operations on <c>RE::BSUtilities</c>.</summary>
public static class BSUtilities
{
    /// <summary><c>RE::BSUtilities::ConvertFloatToHalf(float)</c></summary>
    public static ushort ConvertFloatToHalf(float @value) =>
        Bindings.BSUtilities.ConvertFloatToHalf(@value);

    /// <summary><c>RE::BSUtilities::ConvertHalfToFloat(unsigned short)</c></summary>
    public static float ConvertHalfToFloat(ushort @value) =>
        Bindings.BSUtilities.ConvertHalfToFloat(@value);

    /// <summary><c>RE::BSUtilities::GetFlattenedBoneTree(RE::NiAVObject*)</c></summary>
    public static BSFlattenedBoneTree? GetFlattenedBoneTree(NiAVObject? root)
    {
        var result = Bindings.BSUtilities.GetFlattenedBoneTree(root?.Handle ?? 0);
        return BSFlattenedBoneTree.FromHandle(result);
    }

    /// <summary><c>RE::BSUtilities::GetObjectByName(RE::NiAVObject*, const RE::detail::BSFixedString&lt;char, false&gt; &amp;, bool, bool)</c></summary>
    public static NiAVObject? GetObjectByName(
        NiAVObject? root,
        DetailBSFixedStringOfCharAndFalse name,
        bool tryInternal,
        bool dontAttach)
    {
        ArgumentNullException.ThrowIfNull(name);

        var result = Bindings.BSUtilities.GetObjectByName(root?.Handle ?? 0, name.Handle, tryInternal, dontAttach);
        return NiAVObject.FromHandle(result);
    }
}
