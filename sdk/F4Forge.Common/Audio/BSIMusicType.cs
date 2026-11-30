namespace F4Forge.Audio;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSIMusicType</c>.</summary>
public sealed class BSIMusicType : CommonLibObject
{
    internal BSIMusicType(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSIMusicType? FromHandle(nint address) => address == 0 ? null : new BSIMusicType(address);

    /// <summary><c>RE::BSIMusicType::DoApplyDuckingAttenuation(unsigned short)</c></summary>
    public void DoApplyDuckingAttenuation(ushort ducking) =>
        Bindings.BSIMusicType.DoApplyDuckingAttenuation(Handle, ducking);

    /// <summary><c>RE::BSIMusicType::DoClearDucking()</c></summary>
    public void DoClearDucking() =>
        Bindings.BSIMusicType.DoClearDucking(Handle);

    /// <summary><c>RE::BSIMusicType::DoFinish(bool)</c></summary>
    public void DoFinish(bool immediate) =>
        Bindings.BSIMusicType.DoFinish(Handle, immediate);

    /// <summary><c>RE::BSIMusicType::DoPause()</c></summary>
    public void DoPause() =>
        Bindings.BSIMusicType.DoPause(Handle);

    /// <summary><c>RE::BSIMusicType::DoPlay()</c></summary>
    public void DoPlay() =>
        Bindings.BSIMusicType.DoPlay(Handle);

    /// <summary><c>RE::BSIMusicType::DoPrepare()</c></summary>
    public void DoPrepare() =>
        Bindings.BSIMusicType.DoPrepare(Handle);

    /// <summary><c>RE::BSIMusicType::DoUpdate()</c></summary>
    public void DoUpdate() =>
        Bindings.BSIMusicType.DoUpdate(Handle);
}
