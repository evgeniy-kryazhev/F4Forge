namespace F4Forge.Dialogue;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Threading;

/// <summary>Typed view of <c>RE::SubtitleManager</c>.</summary>
public sealed class SubtitleManager : CommonLibObject
{
    internal SubtitleManager(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static SubtitleManager? FromHandle(nint address) => address == 0 ? null : new SubtitleManager(address);

    /// <summary><c>RE::SubtitleManager::GetRWLock()</c></summary>
    public static BSReadWriteLock GetRWLock()
    {
        var result = Bindings.SubtitleManager.GetRWLock();
        return new BSReadWriteLock(result);
    }

    /// <summary><c>RE::SubtitleManager::GetSingleton()</c></summary>
    public static SubtitleManager? GetSingleton()
    {
        var result = Bindings.SubtitleManager.GetSingleton();
        return SubtitleManager.FromHandle(result);
    }
}
