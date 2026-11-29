namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::UIMessageQueue</c>.</summary>
public sealed class UIMessageQueue : CommonLibObject
{
    internal UIMessageQueue(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static UIMessageQueue? FromHandle(nint address) => address == 0 ? null : new UIMessageQueue(address);

    /// <summary><c>RE::UIMessageQueue::AddMessage(const RE::detail::BSFixedString&lt;char, false&gt; &amp;, RE::UI_MESSAGE_TYPE)</c></summary>
    public void AddMessage(DetailBSFixedStringOfCharAndFalse menu, int type)
    {
        ArgumentNullException.ThrowIfNull(menu);

        Bindings.UIMessageQueue.AddMessage(Handle, menu.Handle, type);
    }

    /// <summary><c>RE::UIMessageQueue::GetSingleton()</c></summary>
    public static UIMessageQueue? GetSingleton()
    {
        var result = Bindings.UIMessageQueue.GetSingleton();
        return UIMessageQueue.FromHandle(result);
    }
}
