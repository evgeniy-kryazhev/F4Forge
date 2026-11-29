namespace F4Forge.Scripting;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::GameScript::Logger</c>.</summary>
public sealed class GameScriptLogger : CommonLibObject
{
    internal GameScriptLogger(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static GameScriptLogger? FromHandle(nint address) => address == 0 ? null : new GameScriptLogger(address);

    /// <summary><c>RE::GameScript::Logger::PostErrorImpl(const RE::BSScript::ICachedErrorMessage *, RE::BSScript::ErrorLogger::Severity)</c></summary>
    public void PostErrorImpl(BSScriptICachedErrorMessage? errMsg, int severity) =>
        Bindings.GameScriptLogger.PostErrorImpl(Handle, errMsg?.Handle ?? 0, severity);
}
