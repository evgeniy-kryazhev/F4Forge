namespace F4Forge.Actors;

using F4Forge.Bridge;

/// <summary>A borrowed ActorValueInfo form.</summary>
public sealed class ActorAttribute
{
    private ActorAttribute(nint handle)
    {
        Handle = handle;
    }

    /// <summary>The live ActorValueInfo address.</summary>
    public nint Handle { get; }

    /// <summary>Wraps a known ActorValueInfo address from the bridge.</summary>
    public static ActorAttribute? FromHandle(nint handle) => handle == 0 ? null : new ActorAttribute(handle);

    /// <summary>Finds the form and checks its native form type.</summary>
    public static ActorAttribute? Find(uint formId)
    {
        const int formType = 0x62; // ENUM_FORM_ID for ActorValueInfo.
        var address = Bindings.TESForm.GetFormByID(formId);
        return address != 0 && Bindings.TESForm.GetFormType(address) == formType ? FromHandle(address) : null;
    }
}
