namespace F4Forge.Quests;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;
using F4Forge.Handles;

/// <summary>Typed view of <c>RE::TESQuest</c>.</summary>
public sealed class TESQuest : CommonLibObject, IGameForm<TESQuest>
{
    internal TESQuest(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TESQuest? FromHandle(nint address) => address == 0 ? null : new TESQuest(address);

    /// <summary>Views the same native address as its primary BGSStoryManagerTreeForm base subobject.</summary>
    public BGSStoryManagerTreeForm AsBGSStoryManagerTreeForm() => ShareLifetime(new BGSStoryManagerTreeForm(Handle));

    /// <summary>Views the same native address as its primary TESForm base subobject.</summary>
    public TESForm AsTESForm() => ShareLifetime(new TESForm(Handle));

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary>The native form record type used for typed game and mod lookup.</summary>
    public static int FormTypeId => 0x50;

    /// <summary><c>RE::TESQuest::GetAliasedRef(RE::BSPointerHandle&lt;RE::TESObjectREFR, RE::BSUntypedPointerHandle&lt;&gt;&gt; *, unsigned int)</c></summary>
    public WorldReferenceHandle? GetAliasedRef(WorldReferenceHandle destination, uint aliasId)
    {
        ArgumentNullException.ThrowIfNull(destination);
        var result = Bindings.TESQuest.GetAliasedRef(Handle, destination.Handle, aliasId);
        return result == destination.Handle ? destination : ShareLifetime(WorldReferenceHandle.FromHandle(result));
    }

    /// <summary><c>RE::TESQuest::SetStage(unsigned short)</c></summary>
    public bool SetStage(ushort stage) =>
        Bindings.TESQuest.SetStage(Handle, stage);
}
