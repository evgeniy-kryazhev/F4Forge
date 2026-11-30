namespace F4Forge.Quests;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BGSStoryEventManager</c>.</summary>
public sealed class BGSStoryEventManager : CommonLibObject
{
    internal BGSStoryEventManager(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSStoryEventManager? FromHandle(nint address) => address == 0 ? null : new BGSStoryEventManager(address);

    /// <summary><c>RE::BGSStoryEventManager::AddEvent(unsigned int, const void *)</c></summary>
    public uint AddEvent(uint index, nint @event) =>
        Bindings.BGSStoryEventManager.AddEvent(Handle, index, @event);

    /// <summary><c>RE::BGSStoryEventManager::GetSingleton()</c></summary>
    public static BGSStoryEventManager? GetSingleton()
    {
        var result = Bindings.BGSStoryEventManager.GetSingleton();
        return BGSStoryEventManager.FromHandle(result);
    }
}
