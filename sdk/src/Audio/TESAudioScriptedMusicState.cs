namespace F4Forge.Audio;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::TESAudio::ScriptedMusicState</c>.</summary>
public sealed class TESAudioScriptedMusicState : CommonLibObject
{
    internal TESAudioScriptedMusicState(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TESAudioScriptedMusicState? FromHandle(nint address) => address == 0 ? null : new TESAudioScriptedMusicState(address);

    /// <summary><c>RE::TESAudio::ScriptedMusicState::GetSingleton()</c></summary>
    public static TESAudioScriptedMusicState? GetSingleton()
    {
        var result = Bindings.TESAudioScriptedMusicState.GetSingleton();
        return TESAudioScriptedMusicState.FromHandle(result);
    }

    /// <summary><c>RE::TESAudio::ScriptedMusicState::Remove(RE::BGSMusicType*)</c></summary>
    public void Remove(BGSMusicType? toRemove) =>
        Bindings.TESAudioScriptedMusicState.Remove(Handle, toRemove?.Handle ?? 0);
}
