using F4Forge.Net.Operations;

namespace F4Forge.Net.UI.DearModdingUi.Commands;

internal sealed record UpdatePage(string Owner, string Id, DearModdingUiField[] Fields) : ICommand<bool>
{
    public string MethodName => "dmui.page.update";
    public object Arguments => new { Owner, Id, Fields };
}
