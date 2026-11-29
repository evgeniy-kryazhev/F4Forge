namespace F4Forge.Actors;

using F4Forge.Forms;

/// <summary>A borrowed TESFaction form.</summary>
public sealed class Faction : IGameForm<Faction>
{
    /// <summary>The CommonLibF4 record type for this form.</summary>
    public static int FormTypeId => 0x0E;

    private Faction(nint handle)
    {
        Handle = handle;
    }

    /// <summary>The live TESFaction address.</summary>
    public nint Handle { get; }

    /// <summary>Wraps a known TESFaction address from the bridge.</summary>
    public static Faction? FromHandle(nint handle) => handle == 0 ? null : new Faction(handle);

    /// <summary>Finds the form and checks its native form type.</summary>
    public static Faction? Find(uint formId) => GameForm.Find<Faction>(formId);
}
