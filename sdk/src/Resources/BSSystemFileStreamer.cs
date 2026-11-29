namespace F4Forge.Resources;

using F4Forge.Bridge;

/// <summary>Operations on <c>RE::BSSystemFileStreamer</c>.</summary>
public static class BSSystemFileStreamer
{
    /// <summary><c>RE::BSSystemFileStreamer::UncacheAll(bool)</c></summary>
    public static void UncacheAll(bool block) =>
        Bindings.BSSystemFileStreamer.UncacheAll(block);
}
