namespace F4Forge.F4SE.UI;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>F4SE::ScaleformInterface</c>.</summary>
public sealed class ScaleformInterface : CommonLibObject
{
    internal ScaleformInterface(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static ScaleformInterface? FromHandle(nint address) => address == 0 ? null : new ScaleformInterface(address);

    /// <summary><c>F4SE::GetScaleformInterface()</c></summary>
    public static ScaleformInterface? GetInterface() =>
        ScaleformInterface.FromHandle(Bindings.F4SE.GlobalFunctions.GetScaleformInterface());

    /// <summary><c>F4SE::ScaleformInterface::Register(std::basic_string_view&lt;char, std::char_traits&lt;char&gt;&gt;, bool (*)(Scaleform::GFx::Movie *, Scaleform::GFx::Value *)) const</c></summary>
    /// <remarks>Subscribe to the generated callback channel with Bridge.On&lt;Bridge.NativeCallback&gt; before enabling it.</remarks>
    public bool Register(nint name, bool enableCallback) =>
        Bindings.F4SE.ScaleformInterface.Register(Handle, name, enableCallback);

    /// <summary><c>F4SE::ScaleformInterface::Version() const</c></summary>
    public uint Version() =>
        Bindings.F4SE.ScaleformInterface.Version(Handle);
}
