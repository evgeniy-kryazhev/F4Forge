namespace F4Forge.SaveGames;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BGSSaveLoadManager</c>.</summary>
public sealed class BGSSaveLoadManager : CommonLibObject
{
    internal BGSSaveLoadManager(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSSaveLoadManager? FromHandle(nint address) => address == 0 ? null : new BGSSaveLoadManager(address);

    /// <summary><c>RE::BGSSaveLoadManager::BuildSaveGameList(unsigned long long)</c></summary>
    public void BuildSaveGameList(ulong playerID) =>
        Bindings.BGSSaveLoadManager.BuildSaveGameList(Handle, playerID);

    /// <summary><c>RE::BGSSaveLoadManager::GetSaveDirectoryPath(char *)</c></summary>
    public void GetSaveDirectoryPath(nint directoryPath) =>
        Bindings.BGSSaveLoadManager.GetSaveDirectoryPath(Handle, directoryPath);

    /// <summary><c>RE::BGSSaveLoadManager::GetSingleton()</c></summary>
    public static BGSSaveLoadManager? GetSingleton()
    {
        var result = Bindings.BGSSaveLoadManager.GetSingleton();
        return BGSSaveLoadManager.FromHandle(result);
    }

    /// <summary><c>RE::BGSSaveLoadManager::ProcessEvent(const RE::SPECIALMenuEvent::NameChangedEvent &amp;, RE::BSTEventSource&lt;RE::SPECIALMenuEvent::NameChangedEvent&gt; *)</c></summary>
    public int ProcessEvent(nint @event, nint source) =>
        Bindings.BGSSaveLoadManager.ProcessEvent(Handle, @event, source);

    /// <summary><c>RE::BGSSaveLoadManager::QueueSaveLoadTask(RE::BGSSaveLoadManager::QUEUED_TASK)</c></summary>
    public void QueueSaveLoadTask(int task) =>
        Bindings.BGSSaveLoadManager.QueueSaveLoadTask(Handle, task);
}
