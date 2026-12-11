namespace F4Forge.Net.Objects;

/// <summary>A form list (FLST): an ordered collection of other forms.</summary>
public sealed class FormList : Form, IFormType<FormList>
{
    private FormList(Form source) : base(source)
    {
        if (!Matches(source.Snapshot))
        {
            throw new InvalidCastException("The supplied form is not a form list.");
        }
    }

    /// <inheritdoc />
    public new static bool Matches(FormSnapshot snapshot) => snapshot.Type == "FLST";

    /// <inheritdoc />
    public new static FormList Create(Form form) => new(form);
}
