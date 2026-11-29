namespace F4Forge.Scaleform.Values;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>Scaleform::GFx::Value::ObjectInterface::ArrVisitor</c>.</summary>
public sealed class GFxValueObjectInterfaceArrVisitor : CommonLibObject
{
    internal GFxValueObjectInterfaceArrVisitor(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static GFxValueObjectInterfaceArrVisitor? FromHandle(nint address) => address == 0 ? null : new GFxValueObjectInterfaceArrVisitor(address);

    /// <summary><c>Scaleform::GFx::Value::ObjectInterface::ArrVisitor::Visit(unsigned int, const Scaleform::GFx::Value &amp;)</c></summary>
    public void Visit(uint idx, GFxValue val)
    {
        ArgumentNullException.ThrowIfNull(val);
        Bindings.Scaleform.GFxValueObjectInterfaceArrVisitor.Visit(Handle, idx, val.Handle);
    }
}
