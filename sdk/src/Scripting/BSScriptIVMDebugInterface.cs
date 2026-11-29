namespace F4Forge.Scripting;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::BSScript::IVMDebugInterface</c>.</summary>
public sealed class BSScriptIVMDebugInterface : CommonLibObject
{
    internal BSScriptIVMDebugInterface(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSScriptIVMDebugInterface? FromHandle(nint address) => address == 0 ? null : new BSScriptIVMDebugInterface(address);

    /// <summary><c>RE::BSScript::IVMDebugInterface::DumpEventRelayInformationToLog(const char *, unsigned long long, const RE::detail::BSFixedString&lt;char, false&gt; &amp;) const</c></summary>
    public void DumpEventRelayInformationToLog(nint logfile, ulong v, DetailBSFixedStringOfCharAndFalse @string)
    {
        ArgumentNullException.ThrowIfNull(@string);

        Bindings.BSScriptIVMDebugInterface.DumpEventRelayInformationToLog(Handle, logfile, v, @string.Handle);
    }

    /// <summary><c>RE::BSScript::IVMDebugInterface::DumpPersistenceInformationToLog(const char *, unsigned long long) const</c></summary>
    public void DumpPersistenceInformationToLog(nint logfile, ulong v) =>
        Bindings.BSScriptIVMDebugInterface.DumpPersistenceInformationToLog(Handle, logfile, v);

    /// <summary><c>RE::BSScript::IVMDebugInterface::DumpRunningStacksToLog()</c></summary>
    public void DumpRunningStacksToLog() =>
        Bindings.BSScriptIVMDebugInterface.DumpRunningStacksToLog(Handle);

    /// <summary><c>RE::BSScript::IVMDebugInterface::DumpStackFrameToLog(unsigned int, unsigned int, bool)</c></summary>
    public void DumpStackFrameToLog(uint v, uint bV, bool flag) =>
        Bindings.BSScriptIVMDebugInterface.DumpStackFrameToLog(Handle, v, bV, flag);

    /// <summary><c>RE::BSScript::IVMDebugInterface::GetStackFrame(unsigned int, unsigned int, bool, RE::detail::BSFixedString&lt;char, false&gt; &amp;)</c></summary>
    public void GetStackFrame(uint v, uint bV, bool flag, DetailBSFixedStringOfCharAndFalse identifier)
    {
        ArgumentNullException.ThrowIfNull(identifier);

        Bindings.BSScriptIVMDebugInterface.GetStackFrame(Handle, v, bV, flag, identifier.Handle);
    }
}
