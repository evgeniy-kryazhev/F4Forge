using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Queries;

/// <summary>Checks whether a form list contains a form, including entries added by scripts.</summary>
/// <param name="List">The form list to search.</param>
/// <param name="Item">The form to look for, resolved in the same game session.</param>
public sealed record FormListContains(FormList List, Form Item) : FormPairOperation(List, Item), IQuery<bool>
{
    /// <inheritdoc />
    public override string MethodName => "forms.list_contains";

    /// <inheritdoc />
    public override object Arguments => new
    {
        List.FormId,
        List.Session,
        ItemFormId = Item.FormId,
        ItemSession = Item.Session
    };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        // A record copy must not redirect the wire target after ownership validation.
        if (!ReferenceEquals(List, Form) || !ReferenceEquals(Item, Related))
        {
            throw new ArgumentException("The list and item must match the operation's form identities.");
        }
    }
}
