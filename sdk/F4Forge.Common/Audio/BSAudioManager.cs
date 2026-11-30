namespace F4Forge.Audio;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Resources;

/// <summary>Typed view of <c>RE::BSAudioManager</c>.</summary>
public sealed class BSAudioManager : CommonLibObject
{
    internal BSAudioManager(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSAudioManager? FromHandle(nint address) => address == 0 ? null : new BSAudioManager(address);

    /// <summary><c>RE::BSAudioManager::GetPlatformSingleton()</c></summary>
    public static BSAudioManager? GetPlatformSingleton()
    {
        var result = Bindings.BSAudioManager.GetPlatformSingleton();
        return BSAudioManager.FromHandle(result);
    }

    /// <summary><c>RE::BSAudioManager::GetSingleton()</c></summary>
    public static BSAudioManager? GetSingleton()
    {
        var result = Bindings.BSAudioManager.GetSingleton();
        return BSAudioManager.FromHandle(result);
    }

    /// <summary><c>RE::BSAudioManager::GetSoundHandle(RE::BSSoundHandle&amp;, const RE::BSISoundDescriptor*, float, unsigned int, RE::BSISoundDescriptor::ExtraResolutionData *)</c></summary>
    public bool GetSoundHandle(BSSoundHandle handle, BSISoundDescriptor? descriptor, float distance, uint usageFlags, nint data)
    {
        ArgumentNullException.ThrowIfNull(handle);

        return Bindings.BSAudioManager.GetSoundHandle(Handle, handle.Handle, descriptor?.Handle ?? 0, distance, usageFlags, data);
    }

    /// <summary><c>RE::BSAudioManager::GetSoundHandleByFile(RE::BSSoundHandle&amp;, const RE::BSResource::ID &amp;, unsigned int, unsigned char)</c></summary>
    public void GetSoundHandleByFile(BSSoundHandle handle, BSResourceID file, uint usageFlags, byte priority)
    {
        ArgumentNullException.ThrowIfNull(handle);
        ArgumentNullException.ThrowIfNull(file);

        Bindings.BSAudioManager.GetSoundHandleByFile(Handle, handle.Handle, file.Handle, usageFlags, priority);
    }

    /// <summary><c>RE::BSAudioManager::GetSoundHandleByName(RE::BSSoundHandle&amp;, const char *, float, unsigned int, RE::BSISoundDescriptor::ExtraResolutionData *)</c></summary>
    public void GetSoundHandleByName(BSSoundHandle handle, nint soundName, float distance, uint usageFlags, nint data)
    {
        ArgumentNullException.ThrowIfNull(handle);

        Bindings.BSAudioManager.GetSoundHandleByName(Handle, handle.Handle, soundName, distance, usageFlags, data);
    }
}
