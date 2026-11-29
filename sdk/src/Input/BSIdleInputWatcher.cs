namespace F4Forge.Input;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSIdleInputWatcher</c>.</summary>
public sealed class BSIdleInputWatcher : CommonLibObject
{
    internal BSIdleInputWatcher(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSIdleInputWatcher? FromHandle(nint address) => address == 0 ? null : new BSIdleInputWatcher(address);

    /// <summary><c>RE::BSIdleInputWatcher::GetSingleton()</c></summary>
    public static BSIdleInputWatcher? GetSingleton()
    {
        var result = Bindings.BSIdleInputWatcher.GetSingleton();
        return BSIdleInputWatcher.FromHandle(result);
    }

    /// <summary>Enables SDK notifications from this live source. Call on its notifying thread.</summary>
    public void ObserveIdleInputEvent() =>
        Events.IdleInputEvent.ObserveBSIdleInputWatcher(Handle);
}
