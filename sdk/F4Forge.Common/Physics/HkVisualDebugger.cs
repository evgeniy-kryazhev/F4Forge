namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::hkVisualDebugger</c>.</summary>
public sealed class HkVisualDebugger : CommonLibObject
{
    internal HkVisualDebugger(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static HkVisualDebugger? FromHandle(nint address) => address == 0 ? null : new HkVisualDebugger(address);

    /// <summary><c>RE::hkVisualDebugger::AddContext(RE::hkProcessContext*)</c></summary>
    public void AddContext(HkProcessContext? context) =>
        Bindings.HkVisualDebugger.AddContext(Handle, context?.Handle ?? 0);

    /// <summary><c>RE::hkVisualDebugger::AddDefaultProcess(const char *)</c></summary>
    public void AddDefaultProcess(nint name) =>
        Bindings.HkVisualDebugger.AddDefaultProcess(Handle, name);

    /// <summary><c>RE::hkVisualDebugger::PollForNewClients()</c></summary>
    public void PollForNewClients() =>
        Bindings.HkVisualDebugger.PollForNewClients(Handle);

    /// <summary><c>RE::hkVisualDebugger::Serve(unsigned int)</c></summary>
    public void Serve(uint port) =>
        Bindings.HkVisualDebugger.Serve(Handle, port);

    /// <summary><c>RE::hkVisualDebugger::Shutdown()</c></summary>
    public void Shutdown() =>
        Bindings.HkVisualDebugger.Shutdown(Handle);

    /// <summary><c>RE::hkVisualDebugger::Step(float)</c></summary>
    public void Step(float frameTime) =>
        Bindings.HkVisualDebugger.Step(Handle, frameTime);

    /// <summary><c>RE::hkVisualDebugger::hkVisualDebugger(const RE::hkArray&lt;RE::hkProcessContext *, RE::hkContainerHeapAllocator&gt; &amp;, const RE::hkVtableClassRegistry*)</c></summary>
    public static OwnedValue<HkVisualDebugger> Create(nint contexts, HkVtableClassRegistry? classReg)
    {
        var result = Bindings.HkVisualDebugger.Create(contexts, classReg?.Handle ?? 0);
        return OwnedValue<HkVisualDebugger>.Create(result, static address => new HkVisualDebugger(address));
    }
}
