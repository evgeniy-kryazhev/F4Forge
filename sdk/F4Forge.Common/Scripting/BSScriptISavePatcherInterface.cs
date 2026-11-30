namespace F4Forge.Scripting;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSScript::ISavePatcherInterface</c>.</summary>
public sealed class BSScriptISavePatcherInterface : CommonLibObject
{
    internal BSScriptISavePatcherInterface(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSScriptISavePatcherInterface? FromHandle(nint address) => address == 0 ? null : new BSScriptISavePatcherInterface(address);

    /// <summary><c>RE::BSScript::ISavePatcherInterface::PatchStackFrame(RE::BSScript::StackFrame &amp;, RE::BSScript::IVirtualMachine &amp;)</c></summary>
    public void PatchStackFrame(BSScriptStackFrame arg0, BSScriptIVirtualMachine arg1)
    {
        ArgumentNullException.ThrowIfNull(arg0);
        ArgumentNullException.ThrowIfNull(arg1);

        Bindings.BSScriptISavePatcherInterface.PatchStackFrame(Handle, arg0.Handle, arg1.Handle);
    }
}
