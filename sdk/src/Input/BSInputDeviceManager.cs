namespace F4Forge.Input;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSInputDeviceManager</c>.</summary>
public sealed class BSInputDeviceManager : CommonLibObject
{
    internal BSInputDeviceManager(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSInputDeviceManager? FromHandle(nint address) => address == 0 ? null : new BSInputDeviceManager(address);

    /// <summary><c>RE::BSInputDeviceManager::GetGamepad() const</c></summary>
    public BSInputDevice? GetGamepad()
    {
        var result = Bindings.BSInputDeviceManager.GetGamepad(Handle);
        return ShareLifetime(BSInputDevice.FromHandle(result));
    }

    /// <summary><c>RE::BSInputDeviceManager::GetSingleton()</c></summary>
    public static BSInputDeviceManager? GetSingleton()
    {
        var result = Bindings.BSInputDeviceManager.GetSingleton();
        return BSInputDeviceManager.FromHandle(result);
    }

    /// <summary><c>RE::BSInputDeviceManager::IsGamepadConnected() const</c></summary>
    public bool IsGamepadConnected() =>
        Bindings.BSInputDeviceManager.IsGamepadConnected(Handle);
}
