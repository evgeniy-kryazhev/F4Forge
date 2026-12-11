namespace F4Forge.Net.UI.DearModdingUi;

internal sealed record DearModdingUiField(string Id, string Label, string Type, object Value, object? Min = null,
    object? Max = null, DearModdingUiOption[]? Options = null);
