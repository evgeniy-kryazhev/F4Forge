namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::MessageMenuManager</c>.</summary>
public sealed class MessageMenuManager : CommonLibObject
{
    internal MessageMenuManager(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static MessageMenuManager? FromHandle(nint address) => address == 0 ? null : new MessageMenuManager(address);

    /// <summary><c>RE::MessageMenuManager::Create(const char *, const char *, RE::IMessageBoxCallback*, RE::WARNING_TYPES, const char *, const char *, const char *, const char *, bool)</c></summary>
    public void Create(
        nint headerText,
        nint bodyText,
        IMessageBoxCallback? callback,
        int warningContext,
        nint button1Text,
        nint button2Text,
        nint button3Text,
        nint button4Text,
        bool ensureUnique) =>
        Bindings.MessageMenuManager.Create(
            Handle,
            headerText,
            bodyText,
            callback?.Handle ?? 0,
            warningContext,
            button1Text,
            button2Text,
            button3Text,
            button4Text,
            ensureUnique);

    /// <summary><c>RE::MessageMenuManager::GetSingleton()</c></summary>
    public static MessageMenuManager? GetSingleton()
    {
        var result = Bindings.MessageMenuManager.GetSingleton();
        return MessageMenuManager.FromHandle(result);
    }
}
