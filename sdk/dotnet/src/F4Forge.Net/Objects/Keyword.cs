namespace F4Forge.Net.Objects;

/// <summary>A keyword (KYWD) definition, used to tag and filter other forms.</summary>
public sealed class Keyword : Form, IFormType<Keyword>
{
    private Keyword(Form source) : base(source)
    {
        if (!Matches(source.Snapshot))
        {
            throw new InvalidCastException("The supplied form is not a keyword.");
        }
    }

    /// <inheritdoc />
    public new static bool Matches(FormSnapshot snapshot) => snapshot.Type == "KYWD";

    /// <inheritdoc />
    public new static Keyword Create(Form form) => new(form);
}
