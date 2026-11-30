namespace F4Forge.Resources;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSResource::GlobalPaths</c>.</summary>
public sealed class BSResourceGlobalPaths : CommonLibObject
{
    internal BSResourceGlobalPaths(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSResourceGlobalPaths? FromHandle(nint address) => address == 0 ? null : new BSResourceGlobalPaths(address);

    /// <summary><c>RE::BSResource::GlobalPaths::GetSingleton()</c></summary>
    public static BSResourceGlobalPaths? GetSingleton()
    {
        var result = Bindings.BSResourceGlobalPaths.GetSingleton();
        return BSResourceGlobalPaths.FromHandle(result);
    }
}
