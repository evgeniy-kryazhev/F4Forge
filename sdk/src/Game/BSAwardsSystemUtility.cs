namespace F4Forge.Game;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSAwardsSystemUtility</c>.</summary>
public sealed class BSAwardsSystemUtility : CommonLibObject
{
    internal BSAwardsSystemUtility(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSAwardsSystemUtility? FromHandle(nint address) => address == 0 ? null : new BSAwardsSystemUtility(address);

    /// <summary><c>RE::BSAwardsSystemUtility::DoClearAward(int)</c></summary>
    public void DoClearAward(int id) =>
        Bindings.BSAwardsSystemUtility.DoClearAward(Handle, id);

    /// <summary><c>RE::BSAwardsSystemUtility::DoDestroy()</c></summary>
    public void DoDestroy() =>
        Bindings.BSAwardsSystemUtility.DoDestroy(Handle);

    /// <summary><c>RE::BSAwardsSystemUtility::DoGetUltimateAwardEarned() const</c></summary>
    public bool DoGetUltimateAwardEarned() =>
        Bindings.BSAwardsSystemUtility.DoGetUltimateAwardEarned(Handle);

    /// <summary><c>RE::BSAwardsSystemUtility::DoInitialize()</c></summary>
    public void DoInitialize() =>
        Bindings.BSAwardsSystemUtility.DoInitialize(Handle);

    /// <summary><c>RE::BSAwardsSystemUtility::DoRegister()</c></summary>
    public void DoRegister() =>
        Bindings.BSAwardsSystemUtility.DoRegister(Handle);

    /// <summary><c>RE::BSAwardsSystemUtility::DoUnlockAward(int)</c></summary>
    public void DoUnlockAward(int id) =>
        Bindings.BSAwardsSystemUtility.DoUnlockAward(Handle, id);

    /// <summary><c>RE::BSAwardsSystemUtility::GetSingleton()</c></summary>
    public static BSAwardsSystemUtility GetSingleton()
    {
        var result = Bindings.BSAwardsSystemUtility.GetSingleton();
        return new BSAwardsSystemUtility(result);
    }
}
