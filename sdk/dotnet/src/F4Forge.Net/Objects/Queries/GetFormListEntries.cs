using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Queries;

/// <summary>Reads one page of a form list's entries, including entries added by scripts. Execute it with
/// <see cref="FormPageExtensions.QueryPage{TForm}"/>.</summary>
/// <typeparam name="TForm">The form type of every entry; use <see cref="Form"/> for mixed lists.</typeparam>
/// <param name="List">The form list to read.</param>
/// <param name="Offset">Index of the first entry to return.</param>
/// <param name="Limit">Maximum number of entries, from 1 to <see cref="FormPaging.MaxLimit"/>.</param>
public sealed record GetFormListEntries<TForm>(FormList List, int Offset = 0, int Limit = FormPaging.DefaultLimit)
    : FormOperation(List), IFormPageQuery<TForm>
    where TForm : Form, IFormType<TForm>
{
    /// <inheritdoc />
    public override string MethodName => "forms.list";

    /// <inheritdoc />
    public override object Arguments => new { List.FormId, List.Session, Offset, Limit };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        // A record copy must not redirect the wire target after ownership validation.
        if (!ReferenceEquals(List, Form))
        {
            throw new ArgumentException("The list must match the operation's form identity.");
        }
        FormPaging.Validate(Offset, Limit);
    }
}
