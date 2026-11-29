namespace F4Forge.Animation;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Handles;

/// <summary>Typed view of <c>RE::BGSSynchronizedAnimationManager</c>.</summary>
public sealed class BGSSynchronizedAnimationManager : CommonLibObject
{
    internal BGSSynchronizedAnimationManager(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSSynchronizedAnimationManager? FromHandle(nint address) => address == 0 ? null : new BGSSynchronizedAnimationManager(address);

    /// <summary><c>RE::BGSSynchronizedAnimationManager::GetSingleton()</c></summary>
    public static BGSSynchronizedAnimationManager? GetSingleton()
    {
        var result = Bindings.BGSSynchronizedAnimationManager.GetSingleton();
        return BGSSynchronizedAnimationManager.FromHandle(result);
    }

    /// <summary><c>RE::BGSSynchronizedAnimationManager::IsReferenceInSynchronizedScene(RE::BSPointerHandle&lt;RE::TESObjectREFR, RE::BSUntypedPointerHandle&lt;&gt;&gt;)</c></summary>
    public bool IsReferenceInSynchronizedScene(WorldReferenceHandle @ref)
    {
        ArgumentNullException.ThrowIfNull(@ref);

        return Bindings.BGSSynchronizedAnimationManager.IsReferenceInSynchronizedScene(Handle, @ref.Handle);
    }

    /// <summary><c>RE::BGSSynchronizedAnimationManager::ProcessEvent(const RE::AnimationDataCleanupEvent&amp;, RE::BSTEventSource&lt;RE::AnimationDataCleanupEvent&gt; *)</c></summary>
    public int ProcessEventOverloadf04df9b3fd1ae8d(nint arg0, nint arg1) =>
        Bindings.BGSSynchronizedAnimationManager.ProcessEventOverloadf04df9b3fd1ae8d(Handle, arg0, arg1);

    /// <summary><c>RE::BGSSynchronizedAnimationManager::ProcessEvent(const RE::AnimationDataSetupEvent&amp;, RE::BSTEventSource&lt;RE::AnimationDataSetupEvent&gt; *)</c></summary>
    public int ProcessEvent(nint arg0, nint arg1) =>
        Bindings.BGSSynchronizedAnimationManager.ProcessEventOverloadfc086d10099fa787(Handle, arg0, arg1);
}
