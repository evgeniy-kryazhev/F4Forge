namespace F4Forge.Dialogue;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BGSSceneActionNPCResponseDialogue</c>.</summary>
public sealed class BGSSceneActionNPCResponseDialogue : CommonLibObject
{
    internal BGSSceneActionNPCResponseDialogue(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSSceneActionNPCResponseDialogue? FromHandle(nint address) => address == 0 ? null : new BGSSceneActionNPCResponseDialogue(address);

    /// <summary><c>RE::BGSSceneActionNPCResponseDialogue::GetCurrentTopicInfo(RE::BGSScene*)</c></summary>
    public TESTopicInfo? GetCurrentTopicInfo(BGSScene? parentScene)
    {
        var result = Bindings.BGSSceneActionNPCResponseDialogue.GetCurrentTopicInfo(Handle, parentScene?.Handle ?? 0);
        return ShareLifetime(TESTopicInfo.FromHandle(result));
    }
}
