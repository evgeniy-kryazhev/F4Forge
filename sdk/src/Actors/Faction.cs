namespace F4Forge.Actors;

using F4Forge.Bridge;

/// <summary>A borrowed TESFaction form.</summary>
public sealed class Faction
{
    private Faction(nint handle)
    {
        Handle = handle;
    }

    /// <summary>The live TESFaction address.</summary>
    public nint Handle { get; }

    /// <summary>Wraps a known TESFaction address from the bridge.</summary>
    public static Faction? FromHandle(nint handle) => handle == 0 ? null : new Faction(handle);

    /// <summary>Finds the form and checks its native form type.</summary>
    public static Faction? Find(uint formId)
    {
        const int formType = 0x0E; // ENUM_FORM_ID for TESFaction.
        var address = Bindings.TESForm.GetFormByID(formId);
        return address != 0 && Bindings.TESForm.GetFormType(address) == formType ? FromHandle(address) : null;
    }
}
