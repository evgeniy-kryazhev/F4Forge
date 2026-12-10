using F4Forge.Net.Operations;

namespace F4Forge.Net.UI.DearModdingUi.Commands;

internal sealed record RegisterClient(string Owner, string Label) : ICommand<bool>
{
    public string MethodName => "dmui.client.register";
    public object Arguments => new { Owner, Label };
}
