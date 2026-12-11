using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Queries;

/// <summary>Reads the keyword form IDs attached to a form. A reference reports its base object's keywords.</summary>
/// <param name="Form">A form with keywords, such as a weapon, armor or world reference.</param>
public sealed record GetKeywords(Form Form) : FormOperation(Form), IQuery<IReadOnlyList<uint>>
{
    /// <inheritdoc />
    public override string MethodName => "forms.keywords";

    /// <inheritdoc />
    public override object Arguments => new { Form.FormId, Form.Session };
}
