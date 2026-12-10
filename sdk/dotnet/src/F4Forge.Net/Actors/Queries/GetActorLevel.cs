using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Queries;

/// <summary>Reads the current level of a resolved actor on the game thread.</summary>
/// <param name="Actor">The actor in the current plugin scope and game session.</param>
public sealed record GetActorLevel(Actor Actor) : FormOperation(Actor), IQuery<short>
{
    /// <inheritdoc />
    public override string MethodName => "actors.get_level";

    /// <inheritdoc />
    public override object Arguments => new { Actor.FormId, Actor.Session };
}
