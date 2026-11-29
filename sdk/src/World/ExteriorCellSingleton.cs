namespace F4Forge.World;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::ExteriorCellSingleton</c>.</summary>
public sealed class ExteriorCellSingleton : CommonLibObject
{
    internal ExteriorCellSingleton(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ExteriorCellSingleton? FromHandle(nint address) => address == 0 ? null : new ExteriorCellSingleton(address);

    /// <summary><c>RE::ExteriorCellSingleton::GetSingleton()</c></summary>
    public static ExteriorCellSingleton? GetSingleton()
    {
        var result = Bindings.ExteriorCellSingleton.GetSingleton();
        return ExteriorCellSingleton.FromHandle(result);
    }
}
