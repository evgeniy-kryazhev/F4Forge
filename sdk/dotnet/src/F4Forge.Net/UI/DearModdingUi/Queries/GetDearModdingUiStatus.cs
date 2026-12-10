using F4Forge.Net.Operations;

namespace F4Forge.Net.UI.DearModdingUi.Queries;

internal sealed record GetDearModdingUiStatus : IQuery<DearModdingUiStatus>
{
    public string MethodName => "dmui.status";
    public object? Arguments => null;
}
