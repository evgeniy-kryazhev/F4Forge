using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Queries;

/// <summary>Finds the object modifications represented by a loose mod inventory item.</summary>
/// <param name="LooseMod">A miscellaneous item (MISC) used as a detached modification.</param>
public sealed record GetObjectModsForLooseMod(Form LooseMod) : FormOperation(LooseMod), IQuery<IReadOnlyList<uint>>
{
    /// <inheritdoc />
    public override string MethodName => "forms.object_mods_for_loose_mod";

    /// <inheritdoc />
    public override object Arguments => new { Form.FormId, Form.Session };
}
