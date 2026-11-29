namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::NiAccumulator</c>.</summary>
public sealed class NiAccumulator : CommonLibObject
{
    internal NiAccumulator(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static NiAccumulator? FromHandle(nint address) => address == 0 ? null : new NiAccumulator(address);

    /// <summary>Views the same native address as its primary NiObject base subobject.</summary>
    public NiObject AsNiObject() => ShareLifetime(new NiObject(Handle));

    /// <summary>Views the same native address as its primary NiRefObject base subobject.</summary>
    public NiRefObject AsNiRefObject() => ShareLifetime(new NiRefObject(Handle));

    /// <summary><c>RE::NiAccumulator::FinishAccumulating()</c></summary>
    public void FinishAccumulating() =>
        Bindings.NiAccumulator.FinishAccumulating(Handle);

    /// <summary><c>RE::NiAccumulator::RegisterObject(RE::BSGeometry*)</c></summary>
    public void RegisterObject(BSGeometry? unk0) =>
        Bindings.NiAccumulator.RegisterObject(Handle, unk0?.Handle ?? 0);

    /// <summary><c>RE::NiAccumulator::RegisterObjectArray(RE::NiVisibleArray*)</c></summary>
    public void RegisterObjectArray(nint unk0) =>
        Bindings.NiAccumulator.RegisterObjectArray(Handle, unk0);

    /// <summary><c>RE::NiAccumulator::StartAccumulating(const RE::NiCamera*)</c></summary>
    public void StartAccumulating(NiCamera? camera) =>
        Bindings.NiAccumulator.StartAccumulating(Handle, camera?.Handle ?? 0);

    /// <summary><c>RE::NiAccumulator::StartGroupingAlphas(const RE::NiBound*, bool)</c></summary>
    public void StartGroupingAlphas(nint unk0, bool unk1) =>
        Bindings.NiAccumulator.StartGroupingAlphas(Handle, unk0, unk1);

    /// <summary><c>RE::NiAccumulator::StopGroupingAlphas()</c></summary>
    public void StopGroupingAlphas() =>
        Bindings.NiAccumulator.StopGroupingAlphas(Handle);
}
