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
    /// <remarks>Callback addresses must stay valid for as long as the native API may call them.</remarks>
    public void GetExternalEventRegistrations(nint eventName, nint data, nint functor) =>
        Bindings.F4SE.PapyrusInterface.GetExternalEventRegistrations(Handle, eventName, data, functor);

    /// <summary><c>F4SE::PapyrusInterface::Register(bool (*)(RE::BSScript::IVirtualMachine *)) const</c></summary>
    /// <remarks>Callback addresses must stay valid for as long as the native API may call them.</remarks>
    public bool Register(nint callback) =>
        Bindings.F4SE.PapyrusInterface.Register(Handle, callback);

    /// <summary><c>F4SE::PapyrusInterface::Version() const</c></summary>
    public uint Version() =>
        Bindings.F4SE.PapyrusInterface.Version(Handle);
}
