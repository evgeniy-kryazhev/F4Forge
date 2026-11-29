namespace F4Forge.Input;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::IMovementPlayerControls</c>.</summary>
public sealed class IMovementPlayerControls : CommonLibObject
{
    internal IMovementPlayerControls(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static IMovementPlayerControls? FromHandle(nint address) => address == 0 ? null : new IMovementPlayerControls(address);

    /// <summary><c>RE::IMovementPlayerControls::GetControllerOutput(unsigned int, RE::PlayerControlsMovementData&amp;)</c></summary>
    public void GetControllerOutput(uint numericID, nint normalizedOutputData) =>
        Bindings.IMovementPlayerControls.GetControllerOutput(Handle, numericID, normalizedOutputData);
}
