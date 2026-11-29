namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSGraphics::State</c>.</summary>
public sealed class BSGraphicsState : CommonLibObject
{
    internal BSGraphicsState(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSGraphicsState? FromHandle(nint address) => address == 0 ? null : new BSGraphicsState(address);

    /// <summary><c>RE::BSGraphics::State::GetSingleton()</c></summary>
    public static BSGraphicsState? GetSingleton()
    {
        var result = Bindings.BSGraphicsState.GetSingleton();
        return BSGraphicsState.FromHandle(result);
    }
}
