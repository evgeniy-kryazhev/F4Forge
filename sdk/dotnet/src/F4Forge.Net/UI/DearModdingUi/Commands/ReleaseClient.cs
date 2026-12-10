using F4Forge.Net.Operations;

namespace F4Forge.Net.UI.DearModdingUi.Commands;

internal sealed record ReleaseClient(string Owner) : ICommand<bool>
{
    public string MethodName => "dmui.client.release";
    public object Arguments => new { Owner };
}
