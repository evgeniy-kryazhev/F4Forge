namespace F4Forge.Input;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSInputEnableManager</c>.</summary>
public sealed class BSInputEnableManager : CommonLibObject
{
    internal BSInputEnableManager(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSInputEnableManager? FromHandle(nint address) => address == 0 ? null : new BSInputEnableManager(address);

    /// <summary><c>RE::BSInputEnableManager::AllocateNewLayer(RE::BSTSmartPointer&lt;RE::BSInputEnableLayer, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;, const char *)</c></summary>
    public bool AllocateNewLayer(nint layer, nint debugName) =>
        Bindings.BSInputEnableManager.AllocateNewLayer(Handle, layer, debugName);

    /// <summary><c>RE::BSInputEnableManager::ClearForcedState()</c></summary>
    public void ClearForcedState() =>
        Bindings.BSInputEnableManager.ClearForcedState(Handle);

    /// <summary><c>RE::BSInputEnableManager::EnableOtherEvent(unsigned int, RE::OtherInputEvents::OTHER_EVENT_FLAG, bool, RE::UserEvents::SENDER_ID)</c></summary>
    public bool EnableOtherEvent(uint layerID, int otherEventFlags, bool enable, int senderID) =>
        Bindings.BSInputEnableManager.EnableOtherEvent(Handle, layerID, otherEventFlags, enable, senderID);

    /// <summary><c>RE::BSInputEnableManager::EnableUserEvent(unsigned int, RE::UserEvents::USER_EVENT_FLAG, bool, RE::UserEvents::SENDER_ID)</c></summary>
    public bool EnableUserEvent(uint layerID, int userEventFlags, bool enable, int senderID) =>
        Bindings.BSInputEnableManager.EnableUserEvent(Handle, layerID, userEventFlags, enable, senderID);

    /// <summary><c>RE::BSInputEnableManager::ForceOtherEventEnabled(RE::OtherInputEvents::OTHER_EVENT_FLAG, bool)</c></summary>
    public void ForceOtherEventEnabled(int otherEventFlags, bool enable) =>
        Bindings.BSInputEnableManager.ForceOtherEventEnabled(Handle, otherEventFlags, enable);

    /// <summary><c>RE::BSInputEnableManager::ForceUserEventEnabled(RE::UserEvents::USER_EVENT_FLAG, bool)</c></summary>
    public void ForceUserEventEnabled(int userEventFlags, bool enable) =>
        Bindings.BSInputEnableManager.ForceUserEventEnabled(Handle, userEventFlags, enable);

    /// <summary><c>RE::BSInputEnableManager::GetSingleton()</c></summary>
    public static BSInputEnableManager? GetSingleton()
    {
        var result = Bindings.BSInputEnableManager.GetSingleton();
        return BSInputEnableManager.FromHandle(result);
    }

    /// <summary>Enables SDK notifications from this live source. Call on its notifying thread.</summary>
    public void ObserveInputEnableLayerDestroyedEvent() =>
        Events.InputEnableLayerDestroyedEvent.ObserveBSInputEnableManager(Handle);

    /// <summary>Enables SDK notifications from this live source. Call on its notifying thread.</summary>
    public void ObserveOtherEventEnabledEvent() =>
        Events.OtherEventEnabledEvent.ObserveBSInputEnableManager(Handle);

    /// <summary>Enables SDK notifications from this live source. Call on its notifying thread.</summary>
    public void ObserveUserEventEnabledEvent() =>
        Events.UserEventEnabledEvent.ObserveBSInputEnableManager(Handle);
}
