namespace F4Forge.Scaleform.Runtime;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>Scaleform::Log</c>.</summary>
public sealed class ScaleformLog : CommonLibObject
{
    internal ScaleformLog(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static ScaleformLog? FromHandle(nint address) => address == 0 ? null : new ScaleformLog(address);

    /// <summary><c>Scaleform::Log::LogMessageVarg(Scaleform::LogMessageId, const char *, char *)</c></summary>
    public void LogMessageVarg(LogMessageId messageID, nint fmt, nint argList)
    {
        ArgumentNullException.ThrowIfNull(messageID);
        Bindings.Scaleform.Log.LogMessageVarg(Handle, messageID.Handle, fmt, argList);
    }
}
