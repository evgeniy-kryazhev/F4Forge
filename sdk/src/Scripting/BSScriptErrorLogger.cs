namespace F4Forge.Scripting;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSScript::ErrorLogger</c>.</summary>
public sealed class BSScriptErrorLogger : CommonLibObject
{
    internal BSScriptErrorLogger(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSScriptErrorLogger? FromHandle(nint address) => address == 0 ? null : new BSScriptErrorLogger(address);

    /// <summary><c>RE::BSScript::ErrorLogger::PostErrorImpl(const RE::BSScript::ICachedErrorMessage *, RE::BSScript::ErrorLogger::Severity)</c></summary>
    public void PostErrorImpl(BSScriptICachedErrorMessage? errMsg, int severity) =>
        Bindings.BSScriptErrorLogger.PostErrorImpl(Handle, errMsg?.Handle ?? 0, severity);

    /// <summary><c>RE::BSScript::ErrorLogger::ResetImpl()</c></summary>
    public void ResetImpl() =>
        Bindings.BSScriptErrorLogger.ResetImpl(Handle);

    /// <summary>Enables SDK notifications from this live source. Call on its notifying thread.</summary>
    public void ObserveBSScriptLogEvent() =>
        Events.BSScriptLogEvent.ObserveBSScriptErrorLogger(Handle);
}
