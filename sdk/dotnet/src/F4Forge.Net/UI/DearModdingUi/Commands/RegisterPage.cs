using F4Forge.Net.Operations;

namespace F4Forge.Net.UI.DearModdingUi.Commands;

internal sealed record RegisterPage(string Owner, string Id, string Label, string Summary, string Category,
    DearModdingUiField[] Fields) : ICommand<bool>
{
    public string MethodName => "dmui.page.register";
    public object Arguments => new { Owner, Id, Label, Summary, Category, Fields };
}
