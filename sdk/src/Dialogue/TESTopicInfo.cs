namespace F4Forge.Dialogue;

using F4Forge.Actors;
using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;
using F4Forge.Handles;
using F4Forge.World;

/// <summary>Typed view of <c>RE::TESTopicInfo</c>.</summary>
public sealed class TESTopicInfo : CommonLibObject, IGameForm<TESTopicInfo>
{
    internal TESTopicInfo(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TESTopicInfo? FromHandle(nint address) => address == 0 ? null : new TESTopicInfo(address);

    /// <summary>Views the same native address as its primary TESForm base subobject.</summary>
    public TESForm AsTESForm() => ShareLifetime(new TESForm(Handle));

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary>The native form record type used for typed game and mod lookup.</summary>
    public static int FormTypeId => 0x4F;

    /// <summary><c>RE::TESTopicInfo::GetChallengeLevel()</c></summary>
    public uint GetChallengeLevel() =>
        Bindings.TESTopicInfo.GetChallengeLevel(Handle);

    /// <summary><c>RE::TESTopicInfo::GetParentInfoGroup()</c></summary>
    public TESTopicInfo? GetParentInfoGroup()
    {
        var result = Bindings.TESTopicInfo.GetParentInfoGroup(Handle);
        return ShareLifetime(TESTopicInfo.FromHandle(result));
    }

    /// <summary><c>RE::TESTopicInfo::GetScene()</c></summary>
    public BGSScene? GetScene()
    {
        var result = Bindings.TESTopicInfo.GetScene(Handle);
        return ShareLifetime(BGSScene.FromHandle(result));
    }

    /// <summary><c>RE::TESTopicInfo::GetSpeaker()</c></summary>
    public TESActorBase? GetSpeaker()
    {
        var result = Bindings.TESTopicInfo.GetSpeaker(Handle);
        return ShareLifetime(TESActorBase.FromHandle(result));
    }

    /// <summary><c>RE::TESTopicInfo::GetSuccessLevel()</c></summary>
    public int GetSuccessLevel() =>
        Bindings.TESTopicInfo.GetSuccessLevel(Handle);

    /// <summary><c>RE::TESTopicInfo::IsEndRunningScene() const</c></summary>
    public bool IsEndRunningScene() =>
        Bindings.TESTopicInfo.IsEndRunningScene(Handle);

    /// <summary><c>RE::TESTopicInfo::IsForceGreet() const</c></summary>
    public bool IsForceGreet() =>
        Bindings.TESTopicInfo.IsForceGreet(Handle);

    /// <summary><c>RE::TESTopicInfo::IsRandom() const</c></summary>
    public bool IsRandom() =>
        Bindings.TESTopicInfo.IsRandom(Handle);

    /// <summary><c>RE::TESTopicInfo::IsRandomEnd() const</c></summary>
    public bool IsRandomEnd() =>
        Bindings.TESTopicInfo.IsRandomEnd(Handle);

    /// <summary><c>RE::TESTopicInfo::IsSayOnce() const</c></summary>
    public bool IsSayOnce() =>
        Bindings.TESTopicInfo.IsSayOnce(Handle);

    /// <summary><c>RE::TESTopicInfo::IsStartSceneOnEnd() const</c></summary>
    public bool IsStartSceneOnEnd() =>
        Bindings.TESTopicInfo.IsStartSceneOnEnd(Handle);

    /// <summary><c>RE::TESTopicInfo::StartScene(RE::TESObjectREFR*)</c></summary>
    public void StartScene(TESObjectREFR? @ref) =>
        Bindings.TESTopicInfo.StartScene(Handle, @ref?.Handle ?? 0);

    /// <summary><c>RE::TESTopicInfo::StartSceneOnEnd(RE::BSPointerHandle&lt;RE::TESObjectREFR, RE::BSUntypedPointerHandle&lt;&gt;&gt;)</c></summary>
    public BGSScene? StartSceneOnEnd(WorldReferenceHandle @ref)
    {
        ArgumentNullException.ThrowIfNull(@ref);

        var result = Bindings.TESTopicInfo.StartSceneOnEnd(Handle, @ref.Handle);
        return ShareLifetime(BGSScene.FromHandle(result));
    }
}
