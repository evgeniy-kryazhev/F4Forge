using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Asks the engine to rebuild an actor's 3D, for example after its equipment changed.
/// The reset is queued in the engine's own 3D update.</summary>
/// <param name="Actor">The actor to reset.</param>
/// <param name="ReloadAll">Whether to reload all of the actor's 3D instead of only what changed.</param>
public sealed record ResetActor3D(Actor Actor, bool ReloadAll = false) : FormOperation(Actor), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.reset_3d";

    /// <inheritdoc />
    public override object Arguments => new { Actor.FormId, Actor.Session, ReloadAll };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        // A record copy must not redirect the wire target after ownership validation.
        if (!ReferenceEquals(Actor, Form))
        {
            throw new ArgumentException("The actor must match the operation's form identity.");
        }
    }
}
