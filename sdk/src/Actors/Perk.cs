namespace F4Forge.Actors;

using F4Forge.Bridge;

/// <summary>A borrowed BGSPerk form.</summary>
public sealed class Perk
{
    private Perk(nint handle)
    {
        Handle = handle;
    }

    /// <summary>The live BGSPerk address.</summary>
    public nint Handle { get; }

    /// <summary>Wraps a known BGSPerk address from the bridge.</summary>
    public static Perk? FromHandle(nint handle) => handle == 0 ? null : new Perk(handle);

    /// <summary>Finds the form and checks its native form type.</summary>
    public static Perk? Find(uint formId)
    {
        const int formType = 0x5F; // ENUM_FORM_ID for BGSPerk.
        var address = Bindings.TESForm.GetFormByID(formId);
        return address != 0 && Bindings.TESForm.GetFormType(address) == formType ? FromHandle(address) : null;
    }
}
