namespace F4Forge.Scaleform.Runtime;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>Scaleform::LogMessageId</c>.</summary>
public sealed class LogMessageId : CommonLibObject
{
    internal LogMessageId(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static LogMessageId? FromHandle(nint address) => address == 0 ? null : new LogMessageId(address);

    /// <summary><c>Scaleform::LogMessageId::LogMessageId(int)</c></summary>
    public static OwnedValue<LogMessageId> Create(int id) =>
        OwnedValue<LogMessageId>.Create(Bindings.Scaleform.LogMessageId.Create(id), static address => new LogMessageId(address));
}
