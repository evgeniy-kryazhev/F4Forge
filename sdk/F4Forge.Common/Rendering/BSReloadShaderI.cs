namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSReloadShaderI</c>.</summary>
public sealed class BSReloadShaderI : CommonLibObject
{
    internal BSReloadShaderI(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSReloadShaderI? FromHandle(nint address) => address == 0 ? null : new BSReloadShaderI(address);

    /// <summary><c>RE::BSReloadShaderI::ReloadShaders(RE::BSIStream*)</c></summary>
    public void ReloadShaders(nint stream) =>
        Bindings.BSReloadShaderI.ReloadShaders(Handle, stream);
}
