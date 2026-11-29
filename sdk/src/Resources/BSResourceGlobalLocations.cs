namespace F4Forge.Resources;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSResource::GlobalLocations</c>.</summary>
public sealed class BSResourceGlobalLocations : CommonLibObject
{
    internal BSResourceGlobalLocations(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSResourceGlobalLocations? FromHandle(nint address) => address == 0 ? null : new BSResourceGlobalLocations(address);

    /// <summary><c>RE::BSResource::GlobalLocations::GetSingleton()</c></summary>
    public static BSResourceGlobalLocations? GetSingleton()
    {
        var result = Bindings.BSResourceGlobalLocations.GetSingleton();
        return BSResourceGlobalLocations.FromHandle(result);
    }
}
