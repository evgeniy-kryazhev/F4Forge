namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.Strings;

/// <summary>Operations on <c>RE::BSUIMessageData</c>.</summary>
public static class BSUIMessageData
{
    /// <summary><c>RE::BSUIMessageData::SendUIBoolMessage(const RE::detail::BSFixedString&lt;char, false&gt; &amp;, RE::UI_MESSAGE_TYPE, bool)</c></summary>
    public static void SendUIBoolMessage(DetailBSFixedStringOfCharAndFalse menuName, int type, bool @value)
    {
        ArgumentNullException.ThrowIfNull(menuName);

        Bindings.BSUIMessageData.SendUIBoolMessage(menuName.Handle, type, @value);
    }

    /// <summary><c>RE::BSUIMessageData::SendUIPtrMessage(const RE::detail::BSFixedString&lt;char, false&gt; &amp;, RE::UI_MESSAGE_TYPE, void *)</c></summary>
    public static void SendUIPtrMessage(DetailBSFixedStringOfCharAndFalse menuName, int type, nint data)
    {
        ArgumentNullException.ThrowIfNull(menuName);

        Bindings.BSUIMessageData.SendUIPtrMessage(menuName.Handle, type, data);
    }

    /// <summary><c>RE::BSUIMessageData::SendUIStringMessage(const RE::detail::BSFixedString&lt;char, false&gt; &amp;, RE::UI_MESSAGE_TYPE, const RE::detail::BSFixedString&lt;char, false&gt; &amp;)</c></summary>
    public static void SendUIStringMessage(
        DetailBSFixedStringOfCharAndFalse menuName,
        int type,
        DetailBSFixedStringOfCharAndFalse @string)
    {
        ArgumentNullException.ThrowIfNull(menuName);
        ArgumentNullException.ThrowIfNull(@string);

        Bindings.BSUIMessageData.SendUIStringMessage(menuName.Handle, type, @string.Handle);
    }

    /// <summary><c>RE::BSUIMessageData::SendUIStringUIntMessage(const RE::detail::BSFixedString&lt;char, false&gt; &amp;, RE::UI_MESSAGE_TYPE, const RE::detail::BSFixedString&lt;char, false&gt; &amp;, unsigned int)</c></summary>
    public static void SendUIStringUIntMessage(
        DetailBSFixedStringOfCharAndFalse menuName,
        int type,
        DetailBSFixedStringOfCharAndFalse fixedString,
        uint data)
    {
        ArgumentNullException.ThrowIfNull(menuName);
        ArgumentNullException.ThrowIfNull(fixedString);

        Bindings.BSUIMessageData.SendUIStringUIntMessage(menuName.Handle, type, fixedString.Handle, data);
    }
}
