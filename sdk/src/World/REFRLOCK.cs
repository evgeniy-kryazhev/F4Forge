namespace F4Forge.World;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::REFR_LOCK</c>.</summary>
public sealed class REFRLOCK : CommonLibObject
{
    internal REFRLOCK(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static REFRLOCK? FromHandle(nint address) => address == 0 ? null : new REFRLOCK(address);

    /// <summary><c>RE::REFR_LOCK::GetLockLevel(RE::TESObjectREFR*)</c></summary>
    public int GetLockLevel(TESObjectREFR? owner) =>
        Bindings.REFRLOCK.GetLockLevel(Handle, owner?.Handle ?? 0);

    /// <summary><c>RE::REFR_LOCK::IsBroken()</c></summary>
    public bool IsBroken() =>
        Bindings.REFRLOCK.IsBroken(Handle);

    /// <summary><c>RE::REFR_LOCK::NumericValueToEnum(int)</c></summary>
    public static int NumericValueToEnum(int @value) =>
        Bindings.REFRLOCK.NumericValueToEnum(@value);

    /// <summary><c>RE::REFR_LOCK::SetLocked(bool)</c></summary>
    public void SetLocked(bool locked) =>
        Bindings.REFRLOCK.SetLocked(Handle, locked);
}
