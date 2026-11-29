namespace F4Forge.Audio;

using F4Forge.Bridge;

/// <summary>Operations on <c>RE::BGSAudio</c>.</summary>
public static class BGSAudio
{
    /// <summary><c>RE::BGSAudio::GetSoundDescriptor(const char *)</c></summary>
    public static BGSSoundDescriptorForm? GetSoundDescriptor(nint formName)
    {
        var result = Bindings.BGSAudio.GetSoundDescriptor(formName);
        return BGSSoundDescriptorForm.FromHandle(result);
    }

    /// <summary><c>RE::BGSAudio::GetUIOutputModel()</c></summary>
    public static BGSSoundOutput? GetUIOutputModel()
    {
        var result = Bindings.BGSAudio.GetUIOutputModel();
        return BGSSoundOutput.FromHandle(result);
    }
}
