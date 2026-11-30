namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::IUIMessageData</c>.</summary>
public sealed class IUIMessageData : CommonLibObject
{
    internal IUIMessageData(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static IUIMessageData? FromHandle(nint address) => address == 0 ? null : new IUIMessageData(address);

    /// <summary>Views the same native address as its primary UIMessage base subobject.</summary>
    public UIMessage AsUIMessage() => ShareLifetime(new UIMessage(Handle));

    /// <summary><c>RE::IUIMessageData::QData()</c></summary>
    public IUIMessageData? QData()
    {
        var result = Bindings.IUIMessageData.QDataOverloadaf879dd4b8394a58(Handle);
        return ShareLifetime(IUIMessageData.FromHandle(result));
    }

    /// <summary><c>RE::IUIMessageData::QData() const</c></summary>
    public IUIMessageData? QDataOverloada96131a8b1b20b()
    {
        var result = Bindings.IUIMessageData.QDataOverloada96131a8b1b20b(Handle);
        return ShareLifetime(IUIMessageData.FromHandle(result));
    }
}
