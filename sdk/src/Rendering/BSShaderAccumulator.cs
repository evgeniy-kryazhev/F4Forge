namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSShaderAccumulator</c>.</summary>
public sealed class BSShaderAccumulator : CommonLibObject
{
    internal BSShaderAccumulator(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSShaderAccumulator? FromHandle(nint address) => address == 0 ? null : new BSShaderAccumulator(address);

    /// <summary><c>RE::BSShaderAccumulator::FinishAccumulatingPostResolveDepth()</c></summary>
    public void FinishAccumulatingPostResolveDepth() =>
        Bindings.BSShaderAccumulator.FinishAccumulatingPostResolveDepth(Handle);

    /// <summary><c>RE::BSShaderAccumulator::FinishAccumulatingPreResolveDepth()</c></summary>
    public void FinishAccumulatingPreResolveDepth() =>
        Bindings.BSShaderAccumulator.FinishAccumulatingPreResolveDepth(Handle);
}
