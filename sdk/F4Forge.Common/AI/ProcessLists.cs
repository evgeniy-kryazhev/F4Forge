namespace F4Forge.AI;

using F4Forge.Actors;
using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.World;

/// <summary>Typed view of <c>RE::ProcessLists</c>.</summary>
public sealed class ProcessLists : CommonLibObject
{
    internal ProcessLists(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ProcessLists? FromHandle(nint address) => address == 0 ? null : new ProcessLists(address);

    /// <summary><c>RE::ProcessLists::AreHostileActorsNear(RE::BSTArray&lt;RE::BSPointerHandle&lt;RE::Actor, RE::BSUntypedPointerHandle&lt;&gt;&gt;, RE::BSScrapArrayAllocator&gt; *)</c></summary>
    public bool AreHostileActorsNear(nint hostileActorArray) =>
        Bindings.ProcessLists.AreHostileActorsNear(Handle, hostileActorArray);

    /// <summary><c>RE::ProcessLists::ForEachMagicTempEffect(std::function&lt;RE::BSContainer::ForEachResult (RE::BSTempEffect *)&gt;)</c></summary>
    public void ForEachMagicTempEffect(nint callback) =>
        Bindings.ProcessLists.ForEachMagicTempEffect(Handle, callback);

    /// <summary><c>RE::ProcessLists::ForEachModelEffect(std::function&lt;RE::BSContainer::ForEachResult (RE::ModelReferenceEffect *)&gt;)</c></summary>
    public void ForEachModelEffect(nint callback) =>
        Bindings.ProcessLists.ForEachModelEffect(Handle, callback);

    /// <summary><c>RE::ProcessLists::ForEachShaderEffect(std::function&lt;RE::BSContainer::ForEachResult (RE::ShaderReferenceEffect *)&gt;)</c></summary>
    public void ForEachShaderEffect(nint callback) =>
        Bindings.ProcessLists.ForEachShaderEffect(Handle, callback);

    /// <summary><c>RE::ProcessLists::GetSingleton()</c></summary>
    public static ProcessLists? GetSingleton()
    {
        var result = Bindings.ProcessLists.GetSingleton();
        return ProcessLists.FromHandle(result);
    }

    /// <summary><c>RE::ProcessLists::IsActorTargetingREFinPackage(const RE::TESObjectREFR*, RE::PTYPE, bool)</c></summary>
    public bool IsActorTargetingREFinPackage(TESObjectREFR? actor, int type, bool onlyHigh) =>
        Bindings.ProcessLists.IsActorTargetingREFinPackage(Handle, actor?.Handle ?? 0, type, onlyHigh);

    /// <summary><c>RE::ProcessLists::ProcessEvent(const RE::PositionPlayerEvent&amp;, RE::BSTEventSource&lt;RE::PositionPlayerEvent&gt; *)</c></summary>
    public int ProcessEvent(nint arg0, nint arg1) =>
        Bindings.ProcessLists.ProcessEvent(Handle, arg0, arg1);

    /// <summary><c>RE::ProcessLists::RequestHighestDetectionLevelAgainstActor(RE::Actor*, unsigned int &amp;)</c></summary>
    public unsafe short RequestHighestDetectionLevelAgainstActor(Actor? actor, ref uint LOSCount)
    {
        fixed (uint* LOSCountPointer = &LOSCount)
        {
            return Bindings.ProcessLists.RequestHighestDetectionLevelAgainstActor(Handle, actor?.Handle ?? 0, (nint)LOSCountPointer);
        }
    }
}
