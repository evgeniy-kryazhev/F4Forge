namespace F4Forge.Audio;

using F4Forge.Bridge;

/// <summary>Operations on <c>RE::BSAudioUtil</c>.</summary>
public static class BSAudioUtil
{
    /// <summary><c>RE::BSAudioUtil::ClampFadeTimeSeconds(float)</c></summary>
    public static ushort ClampFadeTimeSeconds(float seconds) =>
        Bindings.BSAudioUtil.ClampFadeTimeSeconds(seconds);
}
