namespace F4Forge.Net.Objects;

/// <summary>An object modification (OMOD) that can be attached to weapons, armor and other items.</summary>
public sealed class ObjectMod : Form, IFormType<ObjectMod>
{
    private ObjectMod(Form source) : base(source)
    {
        if (!Matches(source.Snapshot))
        {
            throw new InvalidCastException("The supplied form is not an object modification.");
        }
    }

    /// <inheritdoc />
    public new static bool Matches(FormSnapshot snapshot) => snapshot.Type == "OMOD";

    /// <inheritdoc />
    public new static ObjectMod Create(Form form) => new(form);
}
