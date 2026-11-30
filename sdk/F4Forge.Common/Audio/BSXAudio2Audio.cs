namespace F4Forge.Audio;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSXAudio2Audio</c>.</summary>
public sealed class BSXAudio2Audio : CommonLibObject
{
    internal BSXAudio2Audio(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSXAudio2Audio? FromHandle(nint address) => address == 0 ? null : new BSXAudio2Audio(address);

    /// <summary><c>RE::BSXAudio2Audio::GetSingleton()</c></summary>
    public static BSXAudio2Audio? GetSingleton()
    {
        var result = Bindings.BSXAudio2Audio.GetSingleton();
        return BSXAudio2Audio.FromHandle(result);
    }
}
