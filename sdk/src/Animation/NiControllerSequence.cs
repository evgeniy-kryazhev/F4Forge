namespace F4Forge.Animation;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Rendering;

/// <summary>Typed view of <c>RE::NiControllerSequence</c>.</summary>
public sealed class NiControllerSequence : CommonLibObject
{
    internal NiControllerSequence(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static NiControllerSequence? FromHandle(nint address) => address == 0 ? null : new NiControllerSequence(address);

    /// <summary>Views the same native address as its primary NiObject base subobject.</summary>
    public NiObject AsNiObject() => ShareLifetime(new NiObject(Handle));

    /// <summary>Views the same native address as its primary NiRefObject base subobject.</summary>
    public NiRefObject AsNiRefObject() => ShareLifetime(new NiRefObject(Handle));

    /// <summary><c>RE::NiControllerSequence::Activate(unsigned char, bool, float, float, RE::NiControllerSequence*, bool)</c></summary>
    public bool Activate(
        byte priority,
        bool startOver,
        float weight,
        float easeInTime,
        NiControllerSequence? timeSyncSeq,
        bool transition) =>
        Bindings.NiControllerSequence.Activate(Handle, priority, startOver, weight, easeInTime, timeSyncSeq?.Handle ?? 0, transition);
}
