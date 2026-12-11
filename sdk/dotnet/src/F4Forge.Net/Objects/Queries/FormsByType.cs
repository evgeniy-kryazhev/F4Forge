using F4Forge.Net.Messaging;

namespace F4Forge.Net.Objects.Queries;

/// <summary>Reads one page of loaded forms of a record type. Execute it with
/// <see cref="FormPageExtensions.QueryPage{TForm}"/>.</summary>
/// <typeparam name="TForm">The form type of every item, such as <see cref="ObjectMod"/> for OMOD.</typeparam>
/// <param name="Type">Four-character record type, such as WEAP, ARMO, OMOD or KYWD.</param>
/// <param name="Offset">Index of the first form to return.</param>
/// <param name="Limit">Maximum number of forms, from 1 to <see cref="FormPaging.MaxLimit"/>.</param>
public sealed record FormsByType<TForm>(string Type, int Offset = 0, int Limit = FormPaging.DefaultLimit) : IFormPageQuery<TForm>
    where TForm : Form, IFormType<TForm>
{
    /// <inheritdoc />
    public string MethodName => "forms.by_type";

    /// <inheritdoc />
    public object Arguments => new { Type, Offset, Limit };

    /// <inheritdoc />
    public void Validate(IMessageChannel messages)
    {
        ArgumentNullException.ThrowIfNull(Type);
        if (Type.Length != 4 || !Type.All(character => char.IsAsciiLetterUpper(character) || char.IsAsciiDigit(character) || character == '_'))
        {
            throw new ArgumentException("The type must be a four-character record type, such as WEAP.", nameof(Type));
        }
        FormPaging.Validate(Offset, Limit);
    }
}
