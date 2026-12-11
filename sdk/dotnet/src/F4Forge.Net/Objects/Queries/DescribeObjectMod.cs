using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Queries;

/// <summary>Reads the attach point, slots, filters, target type and loose item of an object modification.</summary>
/// <param name="ObjectMod">The object modification to resolve again.</param>
public sealed record DescribeObjectMod(ObjectMod ObjectMod) : FormOperation(ObjectMod), IQuery<ObjectModSnapshot>
{
    /// <inheritdoc />
    public override string MethodName => "forms.object_mod";

    /// <inheritdoc />
    public override object Arguments => new { ObjectMod.FormId, ObjectMod.Session };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        // A record copy must not redirect the wire target after ownership validation.
        if (!ReferenceEquals(ObjectMod, Form))
        {
            throw new ArgumentException("The object modification must match the operation's form identity.");
        }
    }
}
