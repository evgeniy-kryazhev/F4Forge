namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSMaterialObject</c>.</summary>
public sealed class BSMaterialObject : CommonLibObject
{
    internal BSMaterialObject(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSMaterialObject? FromHandle(nint address) => address == 0 ? null : new BSMaterialObject(address);

    /// <summary><c>RE::BSMaterialObject::EnsureLoaded()</c></summary>
    public void EnsureLoaded() =>
        Bindings.BSMaterialObject.EnsureLoaded(Handle);
}
