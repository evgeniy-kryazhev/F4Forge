namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::hkVtableClassRegistry</c>.</summary>
public sealed class HkVtableClassRegistry : CommonLibObject
{
    internal HkVtableClassRegistry(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static HkVtableClassRegistry? FromHandle(nint address) => address == 0 ? null : new HkVtableClassRegistry(address);

    /// <summary><c>RE::hkVtableClassRegistry::GetSingleton()</c></summary>
    public static HkVtableClassRegistry? GetSingleton()
    {
        var result = Bindings.HkVtableClassRegistry.GetSingleton();
        return HkVtableClassRegistry.FromHandle(result);
    }
}
