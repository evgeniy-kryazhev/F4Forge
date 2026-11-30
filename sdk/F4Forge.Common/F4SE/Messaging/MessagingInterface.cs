namespace F4Forge.F4SE.Messaging;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>F4SE::MessagingInterface</c>.</summary>
public sealed class MessagingInterface : CommonLibObject
{
    internal MessagingInterface(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static MessagingInterface? FromHandle(nint address) => address == 0 ? null : new MessagingInterface(address);

    /// <summary><c>F4SE::GetMessagingInterface()</c></summary>
    public static MessagingInterface? GetInterface() =>
        MessagingInterface.FromHandle(Bindings.F4SE.GlobalFunctions.GetMessagingInterface());

    /// <summary><c>F4SE::MessagingInterface::Dispatch(unsigned int, void *, unsigned int, const char *) const</c></summary>
    public bool Dispatch(uint messageType, nint data, uint dataLen, nint receiver) =>
        Bindings.F4SE.MessagingInterface.Dispatch(Handle, messageType, data, dataLen, receiver);

    /// <summary><c>F4SE::MessagingInterface::GetEventDispatcher(unsigned int) const</c></summary>
    public nint GetEventDispatcher(uint dispatcherID) =>
        Bindings.F4SE.MessagingInterface.GetEventDispatcher(Handle, dispatcherID);

    /// <summary><c>F4SE::MessagingInterface::RegisterListener(void (*)(F4SE::MessagingInterface::Message *)) const</c></summary>
    /// <remarks>Subscribe to the generated callback channel with Bridge.On&lt;Bridge.NativeCallback&gt; before enabling it.</remarks>
    public bool RegisterListener(bool enableHandler) =>
        Bindings.F4SE.MessagingInterface.RegisterListenerOverloada79b000800288a2c(Handle, enableHandler);

    /// <summary><c>F4SE::MessagingInterface::RegisterListener(void (*)(F4SE::MessagingInterface::Message *), std::basic_string_view&lt;char, std::char_traits&lt;char&gt;&gt;) const</c></summary>
    /// <remarks>Subscribe to the generated callback channel with Bridge.On&lt;Bridge.NativeCallback&gt; before enabling it.</remarks>
    public bool RegisterListener(bool enableHandler, nint sender) =>
        Bindings.F4SE.MessagingInterface.RegisterListenerOverload8b808f2bd952d9e5(Handle, enableHandler, sender);

    /// <summary><c>F4SE::MessagingInterface::Version() const</c></summary>
    public uint Version() =>
        Bindings.F4SE.MessagingInterface.Version(Handle);
}
