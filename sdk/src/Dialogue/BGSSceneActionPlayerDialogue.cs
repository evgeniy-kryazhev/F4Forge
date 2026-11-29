namespace F4Forge.Dialogue;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.World;

/// <summary>Typed view of <c>RE::BGSSceneActionPlayerDialogue</c>.</summary>
public sealed class BGSSceneActionPlayerDialogue : CommonLibObject
{
    internal BGSSceneActionPlayerDialogue(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSSceneActionPlayerDialogue? FromHandle(nint address) => address == 0 ? null : new BGSSceneActionPlayerDialogue(address);

    /// <summary><c>RE::BGSSceneActionPlayerDialogue::GetCurrentTopicInfo(RE::BGSScene*, RE::TESObjectREFR*, unsigned int)</c></summary>
    public TESTopicInfo? GetCurrentTopicInfo(BGSScene? parentScene, TESObjectREFR? target, uint type)
    {
        var result = Bindings.BGSSceneActionPlayerDialogue.GetCurrentTopicInfo(
            Handle,
            parentScene?.Handle ?? 0,
            target?.Handle ?? 0,
            type);
        return ShareLifetime(TESTopicInfo.FromHandle(result));
    }
}
