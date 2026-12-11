using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Saves.Queries;

/// <summary>Converts a form ID stored in save data to the current load order. Returns null when
/// the form's plugin is no longer loaded. Fails until a saved game has been loaded.</summary>
/// <param name="FormId">The form ID as it was when the data was saved.</param>
public sealed record ResolveSavedFormId(uint FormId) : IQuery<uint?>
{
    /// <inheritdoc />
    public string MethodName => "saves.resolve_form_id";

    /// <inheritdoc />
    public object Arguments => new { FormId };

    /// <inheritdoc />
    public void Validate(IMessageChannel messages)
    {
        ArgumentOutOfRangeException.ThrowIfZero(FormId);
    }
}
