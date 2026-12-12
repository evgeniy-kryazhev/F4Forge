using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Inventory.Queries;

/// <summary>Reads whether two armor forms occupy at least one common body slot, so wearing one would replace the other.</summary>
/// <param name="Armor">An armor form.</param>
/// <param name="OtherArmor">Another armor form in the same session and plugin scope.</param>
public sealed record DoArmorSlotsOverlap(Form Armor, Form OtherArmor) : FormPairOperation(Armor, OtherArmor), IQuery<bool>
{
    /// <inheritdoc />
    public override string MethodName => "inventory.armor_slots_overlap";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Armor.FormId,
        OtherFormId = OtherArmor.FormId,
        Armor.Session
    };
}
