namespace F4Forge.Resources;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSResource::IEntryDB::PostFlushNotify</c>.</summary>
public sealed class BSResourceIEntryDBPostFlushNotify : CommonLibObject
{
    internal BSResourceIEntryDBPostFlushNotify(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSResourceIEntryDBPostFlushNotify? FromHandle(nint address) => address == 0 ? null : new BSResourceIEntryDBPostFlushNotify(address);

    /// <summary><c>RE::BSResource::IEntryDB::PostFlushNotify::DoOnFinalize()</c></summary>
    public void DoOnFinalize() =>
        Bindings.BSResourceIEntryDBPostFlushNotify.DoOnFinalize(Handle);

    /// <summary><c>RE::BSResource::IEntryDB::PostFlushNotify::DoOnNotify()</c></summary>
    public bool DoOnNotify() =>
        Bindings.BSResourceIEntryDBPostFlushNotify.DoOnNotify(Handle);
}
