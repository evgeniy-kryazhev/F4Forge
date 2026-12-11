using F4Forge.Net.Operations;

namespace F4Forge.Net.UI.Queries;

/// <summary>Returns whether the named custom UI renderer has quads.</summary>
/// <param name="RendererName">The game's custom renderer name.</param>
public sealed record CustomRendererHasQuads(string RendererName) : IQuery<bool>
{
    /// <inheritdoc />
    public string MethodName => "ui.custom_renderer_has_quads";

    /// <inheritdoc />
    public object Arguments => new { RendererName };
}
