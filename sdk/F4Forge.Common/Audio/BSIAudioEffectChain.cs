namespace F4Forge.Audio;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSIAudioEffectChain</c>.</summary>
public sealed class BSIAudioEffectChain : CommonLibObject
{
    internal BSIAudioEffectChain(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSIAudioEffectChain? FromHandle(nint address) => address == 0 ? null : new BSIAudioEffectChain(address);

    /// <summary><c>RE::BSIAudioEffectChain::ForEachEffectImpl(const RE::BSIAudioEffectVisitorBase&amp;) const</c></summary>
    public void ForEachEffectImpl(nint visitor) =>
        Bindings.BSIAudioEffectChain.ForEachEffectImpl(Handle, visitor);

    /// <summary><c>RE::BSIAudioEffectChain::GetDebugID() const</c></summary>
    public nint GetDebugID() =>
        Bindings.BSIAudioEffectChain.GetDebugID(Handle);

    /// <summary><c>RE::BSIAudioEffectChain::QEffectCount() const</c></summary>
    public uint QEffectCount() =>
        Bindings.BSIAudioEffectChain.QEffectCount(Handle);
}
