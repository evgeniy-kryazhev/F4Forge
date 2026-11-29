namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Memory;

/// <summary>Typed view of <c>RE::IMessageBoxCallback</c>.</summary>
public sealed class IMessageBoxCallback : CommonLibObject
{
    internal IMessageBoxCallback(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static IMessageBoxCallback? FromHandle(nint address) => address == 0 ? null : new IMessageBoxCallback(address);

    /// <summary>Views the same native address as its primary BSIntrusiveRefCounted base subobject.</summary>
    public BSIntrusiveRefCounted AsBSIntrusiveRefCounted() => ShareLifetime(new BSIntrusiveRefCounted(Handle));

    /// <summary><c>RE::IMessageBoxCallback::operator()(unsigned char)</c></summary>
    public void OperatorCall(byte buttonIdx) =>
        Bindings.IMessageBoxCallback.OperatorCall(Handle, buttonIdx);
}
