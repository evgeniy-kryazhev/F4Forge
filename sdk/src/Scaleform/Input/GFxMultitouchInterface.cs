namespace F4Forge.Scaleform.Input;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>Scaleform::GFx::MultitouchInterface</c>.</summary>
public sealed class GFxMultitouchInterface : CommonLibObject
{
    internal GFxMultitouchInterface(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static GFxMultitouchInterface? FromHandle(nint address) => address == 0 ? null : new GFxMultitouchInterface(address);

    /// <summary><c>Scaleform::GFx::MultitouchInterface::GetMaxTouchPoints() const</c></summary>
    public uint GetMaxTouchPoints() =>
        Bindings.Scaleform.GFxMultitouchInterface.GetMaxTouchPoints(Handle);

    /// <summary><c>Scaleform::GFx::MultitouchInterface::GetSupportedGesturesMask() const</c></summary>
    public uint GetSupportedGesturesMask() =>
        Bindings.Scaleform.GFxMultitouchInterface.GetSupportedGesturesMask(Handle);

    /// <summary><c>Scaleform::GFx::MultitouchInterface::SetMultitouchInputMode(Scaleform::GFx::MultitouchInterface::MultitouchInputMode)</c></summary>
    public bool SetMultitouchInputMode(NativeEnums.Scaleform__GFx__MultitouchInterface__MultitouchInputMode inputMode) =>
        Bindings.Scaleform.GFxMultitouchInterface.SetMultitouchInputMode(Handle, (int)inputMode);
}
