namespace F4Forge.Audio;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSISoundOutputModel</c>.</summary>
public sealed class BSISoundOutputModel : CommonLibObject
{
    internal BSISoundOutputModel(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSISoundOutputModel? FromHandle(nint address) => address == 0 ? null : new BSISoundOutputModel(address);

    /// <summary><c>RE::BSISoundOutputModel::DoGetAttenuatesWithDistance() const</c></summary>
    public bool DoGetAttenuatesWithDistance() =>
        Bindings.BSISoundOutputModel.DoGetAttenuatesWithDistance(Handle);

    /// <summary><c>RE::BSISoundOutputModel::DoGetAttenuation() const</c></summary>
    public nint DoGetAttenuation() =>
        Bindings.BSISoundOutputModel.DoGetAttenuation(Handle);

    /// <summary><c>RE::BSISoundOutputModel::DoGetAudibility(float) const</c></summary>
    public bool DoGetAudibility(float distance) =>
        Bindings.BSISoundOutputModel.DoGetAudibility(Handle, distance);

    /// <summary><c>RE::BSISoundOutputModel::DoGetDebugID() const</c></summary>
    public nint DoGetDebugID() =>
        Bindings.BSISoundOutputModel.DoGetDebugID(Handle);

    /// <summary><c>RE::BSISoundOutputModel::DoGetEffectChain() const</c></summary>
    public BSIAudioEffectChain? DoGetEffectChain()
    {
        var result = Bindings.BSISoundOutputModel.DoGetEffectChain(Handle);
        return ShareLifetime(BSIAudioEffectChain.FromHandle(result));
    }

    /// <summary><c>RE::BSISoundOutputModel::DoGetHasSpeakerBias() const</c></summary>
    public bool DoGetHasSpeakerBias() =>
        Bindings.BSISoundOutputModel.DoGetHasSpeakerBias(Handle);

    /// <summary><c>RE::BSISoundOutputModel::DoGetReverbSendLevel() const</c></summary>
    public float DoGetReverbSendLevel() =>
        Bindings.BSISoundOutputModel.DoGetReverbSendLevel(Handle);

    /// <summary><c>RE::BSISoundOutputModel::DoGetSpeakerBias(unsigned int, unsigned int, float (&amp;)[8]) const</c></summary>
    public bool DoGetSpeakerBias(uint srcChannels, uint channel, nint levels) =>
        Bindings.BSISoundOutputModel.DoGetSpeakerBias(Handle, srcChannels, channel, levels);

    /// <summary><c>RE::BSISoundOutputModel::DoGetStaticAttenuation() const</c></summary>
    public ushort DoGetStaticAttenuation() =>
        Bindings.BSISoundOutputModel.DoGetStaticAttenuation(Handle);

    /// <summary><c>RE::BSISoundOutputModel::DoGetSupportedInputChannels() const</c></summary>
    public uint DoGetSupportedInputChannels() =>
        Bindings.BSISoundOutputModel.DoGetSupportedInputChannels(Handle);

    /// <summary><c>RE::BSISoundOutputModel::DoGetSupportsMonitor(unsigned int) const</c></summary>
    public bool DoGetSupportsMonitor(uint monitorID) =>
        Bindings.BSISoundOutputModel.DoGetSupportsMonitor(Handle, monitorID);

    /// <summary><c>RE::BSISoundOutputModel::DoGetTryPlayThroughController() const</c></summary>
    public bool DoGetTryPlayThroughController() =>
        Bindings.BSISoundOutputModel.DoGetTryPlayThroughController(Handle);

    /// <summary><c>RE::BSISoundOutputModel::DoGetUseDoppler() const</c></summary>
    public bool DoGetUseDoppler() =>
        Bindings.BSISoundOutputModel.DoGetUseDoppler(Handle);

    /// <summary><c>RE::BSISoundOutputModel::DoGetUseSoSDelay() const</c></summary>
    public bool DoGetUseSoSDelay() =>
        Bindings.BSISoundOutputModel.DoGetUseSoSDelay(Handle);

    /// <summary><c>RE::BSISoundOutputModel::DoGetUsesHRTF() const</c></summary>
    public bool DoGetUsesHRTF() =>
        Bindings.BSISoundOutputModel.DoGetUsesHRTF(Handle);
}
