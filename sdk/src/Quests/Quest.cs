namespace F4Forge.Quests;

using F4Forge.Bridge;
using F4Forge.Forms;

/// <summary>A borrowed Fallout 4 quest form (QUST).</summary>
public sealed class Quest : IGameForm<Quest>
{
    private Quest(nint handle) => Handle = handle;

    /// <summary>The CommonLibF4 QUST record type.</summary>
    public static int FormTypeId => 0x50;

    /// <summary>The live TESQuest address.</summary>
    public nint Handle { get; }

    /// <summary>Accesses the CommonLibF4 quest operations, including alias lookup.</summary>
    public TESQuest AsTESQuest() => new(Handle);

    /// <summary>Wraps a known TESQuest address. Zero returns null.</summary>
    public static Quest? FromHandle(nint handle) => handle == 0 ? null : new Quest(handle);

    /// <summary>Finds a quest by runtime form ID. Returns null for a missing form or a different record type.</summary>
    public static Quest? Find(uint formId) => GameForm.Find<Quest>(formId);

    /// <summary>Requests the given quest stage and returns the game's success flag.</summary>
    public bool SetStage(ushort stage) => Bindings.TESQuest.SetStage(Handle, stage);
}
