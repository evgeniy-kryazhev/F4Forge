namespace F4Forge.Scaleform.Threading;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>Scaleform::Waitable::HandlerArray</c>.</summary>
public sealed class WaitableHandlerArray : CommonLibObject
{
    internal WaitableHandlerArray(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static WaitableHandlerArray? FromHandle(nint address) => address == 0 ? null : new WaitableHandlerArray(address);

    /// <summary><c>Scaleform::Waitable::HandlerArray::AddRef()</c></summary>
    public void AddRef() =>
        Bindings.Scaleform.WaitableHandlerArray.AddRef(Handle);
}
