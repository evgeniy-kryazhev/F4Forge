namespace F4Forge.Rendering;

using F4Forge.Bridge;

/// <summary>Operations on <c>RE::BSGraphics</c>.</summary>
public static class BSGraphics
{
    /// <summary><c>RE::BSGraphics::GetCurrentRendererWindow()</c></summary>
    public static nint GetCurrentRendererWindow() =>
        Bindings.BSGraphics.GetCurrentRendererWindow();

    /// <summary><c>RE::BSGraphics::GetRendererData()</c></summary>
    public static nint GetRendererData() =>
        Bindings.BSGraphics.GetRendererData();
}
