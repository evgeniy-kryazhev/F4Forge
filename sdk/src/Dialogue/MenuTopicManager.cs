namespace F4Forge.Dialogue;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Handles;

/// <summary>Typed view of <c>RE::MenuTopicManager</c>.</summary>
public sealed class MenuTopicManager : CommonLibObject
{
    internal MenuTopicManager(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static MenuTopicManager? FromHandle(nint address) => address == 0 ? null : new MenuTopicManager(address);

    /// <summary><c>RE::MenuTopicManager::GetSingleton()</c></summary>
    public static MenuTopicManager? GetSingleton()
    {
        var result = Bindings.MenuTopicManager.GetSingleton();
        return MenuTopicManager.FromHandle(result);
    }

    /// <summary><c>RE::MenuTopicManager::IsCurrentSpeaker(const RE::BSPointerHandle&lt;RE::TESObjectREFR, RE::BSUntypedPointerHandle&lt;&gt;&gt; &amp;) const</c></summary>
    public bool IsCurrentSpeaker(WorldReferenceHandle handle)
    {
        ArgumentNullException.ThrowIfNull(handle);

        return Bindings.MenuTopicManager.IsCurrentSpeaker(Handle, handle.Handle);
    }
}
