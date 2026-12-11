using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;

namespace F4Forge.Net.Operations;

/// <summary>Validates an operation on a form that also names a second, related form.</summary>
/// <param name="Form">The form the operation reads.</param>
/// <param name="Related">The second form, in the same plugin scope and game session.</param>
public abstract record FormPairOperation(Form Form, Form Related) : FormOperation(Form)
{
    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        ArgumentNullException.ThrowIfNull(Related);
        if (Form.Session == 0 || Form.Session != Related.Session || !ReferenceEquals(Related.Messages, messages))
        {
            throw new ArgumentException("Both forms must belong to the same game session and plugin scope.");
        }
    }
}
