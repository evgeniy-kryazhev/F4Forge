namespace F4Forge.Resources;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSResource::IEntryDB::NotifyLoadDone</c>.</summary>
public sealed class BSResourceIEntryDBNotifyLoadDone : CommonLibObject
{
    internal BSResourceIEntryDBNotifyLoadDone(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSResourceIEntryDBNotifyLoadDone? FromHandle(nint address) => address == 0 ? null : new BSResourceIEntryDBNotifyLoadDone(address);

    /// <summary><c>RE::BSResource::IEntryDB::NotifyLoadDone::operator()()</c></summary>
    public void OperatorCall() =>
        Bindings.BSResourceIEntryDBNotifyLoadDone.OperatorCall(Handle);
}
