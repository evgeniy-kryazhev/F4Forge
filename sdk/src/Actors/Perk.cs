namespace F4Forge.Actors;

using F4Forge.Forms;

/// <summary>A borrowed BGSPerk form.</summary>
public sealed class Perk : IGameForm<Perk>
{
    /// <summary>The CommonLibF4 record type for this form.</summary>
    public static int FormTypeId => 0x5F;

    private Perk(nint handle)
    {
        Handle = handle;
    }

    /// <summary>The live BGSPerk address.</summary>
    public nint Handle { get; }

    /// <summary>Wraps a known BGSPerk address from the bridge.</summary>
    public static Perk? FromHandle(nint handle) => handle == 0 ? null : new Perk(handle);

    /// <summary>Finds the form and checks its native form type.</summary>
    public static Perk? Find(uint formId) => GameForm.Find<Perk>(formId);
}
