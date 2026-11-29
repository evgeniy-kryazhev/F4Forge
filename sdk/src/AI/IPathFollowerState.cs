namespace F4Forge.AI;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::IPathFollowerState</c>.</summary>
public sealed class IPathFollowerState : CommonLibObject
{
    internal IPathFollowerState(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static IPathFollowerState? FromHandle(nint address) => address == 0 ? null : new IPathFollowerState(address);

    /// <summary><c>RE::IPathFollowerState::LoadGame(RE::BSPathingStreamRead*, const RE::ICheckEndReachedFunctorMapper*)</c></summary>
    public void LoadGame(nint arg0, nint arg1) =>
        Bindings.IPathFollowerState.LoadGame(Handle, arg0, arg1);

    /// <summary><c>RE::IPathFollowerState::SaveGame(RE::BSPathingStreamWrite*, const RE::ICheckEndReachedFunctorMapper*)</c></summary>
    public void SaveGame(nint arg0, nint arg1) =>
        Bindings.IPathFollowerState.SaveGame(Handle, arg0, arg1);

    /// <summary><c>RE::IPathFollowerState::Update(const RE::PathFollowerStateUpdateData*, RE::MovementPlannerAgentReturnDataSmallDelta*, RE::MovementTweenerAgentOutputData*)</c></summary>
    public uint Update(nint arg0, nint arg1, nint arg2) =>
        Bindings.IPathFollowerState.Update(Handle, arg0, arg1, arg2);
}
