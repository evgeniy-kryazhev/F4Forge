namespace F4Forge.F4SE.Scripting;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>F4SE::PapyrusInterface</c>.</summary>
public sealed class PapyrusInterface : CommonLibObject
{
    internal PapyrusInterface(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static PapyrusInterface? FromHandle(nint address) => address == 0 ? null : new PapyrusInterface(address);

    /// <summary><c>F4SE::GetPapyrusInterface()</c></summary>
    public static PapyrusInterface? GetInterface() =>
        PapyrusInterface.FromHandle(Bindings.F4SE.GlobalFunctions.GetPapyrusInterface());

    /// <summary><c>F4SE::PapyrusInterface::GetExternalEventRegistrations(std::basic_string_view&lt;char, std::char_traits&lt;char&gt;&gt;, void *, void (*)(unsigned long long, const char *, const char *, void *)) const</c></summary>
    /// <remarks>Subscribe to the generated callback channel with Bridge.On&lt;Bridge.NativeCallback&gt; before enabling it.</remarks>
    public void GetExternalEventRegistrations(nint eventName, nint data, bool enableFunctor) =>
        Bindings.F4SE.PapyrusInterface.GetExternalEventRegistrations(Handle, eventName, data, enableFunctor);

    /// <summary><c>F4SE::PapyrusInterface::Register(bool (*)(RE::BSScript::IVirtualMachine *)) const</c></summary>
    /// <remarks>Subscribe to the generated callback channel with Bridge.On&lt;Bridge.NativeCallback&gt; before enabling it.</remarks>
    public bool Register(bool enableCallback) =>
        Bindings.F4SE.PapyrusInterface.Register(Handle, enableCallback);

    /// <summary><c>F4SE::PapyrusInterface::Version() const</c></summary>
    public uint Version() =>
        Bindings.F4SE.PapyrusInterface.Version(Handle);
}
