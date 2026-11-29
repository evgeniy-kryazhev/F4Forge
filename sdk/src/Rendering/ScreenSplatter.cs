namespace F4Forge.Rendering;

using F4Forge.Bridge;

/// <summary>Operations on <c>RE::ScreenSplatter</c>.</summary>
public static class ScreenSplatter
{
    /// <summary><c>RE::ScreenSplatter::Clear()</c></summary>
    public static void Clear() =>
        Bindings.ScreenSplatter.Clear();

    /// <summary><c>RE::ScreenSplatter::Update()</c></summary>
    public static void Update() =>
        Bindings.ScreenSplatter.Update();
}
