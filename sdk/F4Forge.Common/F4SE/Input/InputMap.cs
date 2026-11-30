namespace F4Forge.F4SE.Input;

using F4Forge.Bridge;

/// <summary>Operations from <c>F4SE::InputMap</c>.</summary>
public static class InputMap
{
    /// <summary><c>F4SE::InputMap::GamepadKeycodeToMask(unsigned int)</c></summary>
    public static uint GamepadKeycodeToMask(uint keyCode) =>
        Bindings.F4SE.InputMap.GamepadKeycodeToMask(keyCode);

    /// <summary><c>F4SE::InputMap::GamepadMaskToKeycode(unsigned int)</c></summary>
    public static uint GamepadMaskToKeycode(uint keyMask) =>
        Bindings.F4SE.InputMap.GamepadMaskToKeycode(keyMask);

    /// <summary><c>F4SE::InputMap::ScePadOffsetToXInput(unsigned int)</c></summary>
    public static uint ScePadOffsetToXInput(uint keyMask) =>
        Bindings.F4SE.InputMap.ScePadOffsetToXInput(keyMask);

    /// <summary><c>F4SE::InputMap::XInputToScePadOffset(unsigned int)</c></summary>
    public static uint XInputToScePadOffset(uint keyMask) =>
        Bindings.F4SE.InputMap.XInputToScePadOffset(keyMask);
}
