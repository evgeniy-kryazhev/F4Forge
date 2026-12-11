using System.Text.Json;
using F4Forge.Net.Operations;

namespace F4Forge.Net.UI.Commands;

/// <summary>Populates a temporary Scaleform object from an inventory row and copies its fields.</summary>
public sealed record PopulateMenuObj(bool InContainer, uint Index) : ICommand<IReadOnlyDictionary<string, JsonElement>>
{
    /// <inheritdoc />
    public string MethodName => "ui.barter.populate_menu_obj";

    /// <inheritdoc />
    public object Arguments => new { InContainer, Index };
}
