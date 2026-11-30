namespace F4Forge.Scaleform.Movies;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Scaleform.Values;

/// <summary>Borrowed view of <c>Scaleform::GFx::ExternalInterface</c>.</summary>
public sealed class GFxExternalInterface : CommonLibObject
{
    internal GFxExternalInterface(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static GFxExternalInterface? FromHandle(nint address) => address == 0 ? null : new GFxExternalInterface(address);

    /// <summary><c>Scaleform::GFx::ExternalInterface::Callback(Scaleform::GFx::Movie *, const char *, const Scaleform::GFx::Value *, unsigned int)</c></summary>
    /// <remarks>Pass the address of a contiguous array of numArgs native GFx values, or zero for an empty array.</remarks>
    public void Callback(GFxMovie? movieView, nint methodName, nint arguments, uint numArgs) =>
        Bindings.Scaleform.GFxExternalInterface.Callback(Handle, movieView?.Handle ?? 0, methodName, arguments, numArgs);
}
