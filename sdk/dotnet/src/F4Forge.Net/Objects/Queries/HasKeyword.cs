using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Queries;

/// <summary>Checks whether a form, or a reference including its base object, has a keyword.</summary>
/// <param name="Form">A form with keywords, such as a weapon, armor or world reference.</param>
/// <param name="Keyword">The keyword to look for, resolved in the same game session.</param>
public sealed record HasKeyword(Form Form, Keyword Keyword) : FormPairOperation(Form, Keyword), IQuery<bool>
{
    /// <inheritdoc />
    public override string MethodName => "forms.has_keyword";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Form.FormId,
        Form.Session,
        KeywordFormId = Keyword.FormId,
        KeywordSession = Keyword.Session
    };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        // A record copy must not redirect the wire target after ownership validation.
        if (!ReferenceEquals(Keyword, Related))
        {
            throw new ArgumentException("The keyword must match the operation's related form.");
        }
    }
}
