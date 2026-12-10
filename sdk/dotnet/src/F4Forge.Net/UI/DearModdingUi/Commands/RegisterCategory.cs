using F4Forge.Net.Operations;

namespace F4Forge.Net.UI.DearModdingUi.Commands;

internal sealed record RegisterCategory(string Owner, string Id, string Label) : ICommand<bool>
{
    public string MethodName => "dmui.category.register";
    public object Arguments => new { Owner, Id, Label };
}
