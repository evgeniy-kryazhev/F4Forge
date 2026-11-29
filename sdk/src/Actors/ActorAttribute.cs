namespace F4Forge.Actors;

using F4Forge.Forms;

/// <summary>A borrowed ActorValueInfo form.</summary>
public sealed class ActorAttribute : IGameForm<ActorAttribute>
{
    /// <summary>The CommonLibF4 record type for this form.</summary>
    public static int FormTypeId => 0x62;

    private ActorAttribute(nint handle)
    {
        Handle = handle;
    }

    /// <summary>The live ActorValueInfo address.</summary>
    public nint Handle { get; }

    /// <summary>Wraps a known ActorValueInfo address from the bridge.</summary>
    public static ActorAttribute? FromHandle(nint handle) => handle == 0 ? null : new ActorAttribute(handle);

    /// <summary>Finds the form and checks its native form type.</summary>
    public static ActorAttribute? Find(uint formId) => GameForm.Find<ActorAttribute>(formId);
}
