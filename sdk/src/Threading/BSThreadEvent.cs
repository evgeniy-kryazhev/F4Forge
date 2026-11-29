namespace F4Forge.Threading;

using F4Forge.Bridge;

/// <summary>Operations on <c>RE::BSThreadEvent</c>.</summary>
public static class BSThreadEvent
{
    /// <summary><c>RE::BSThreadEvent::InitSDM()</c></summary>
    public static void InitSDM() =>
        Bindings.BSThreadEvent.InitSDM();
}
