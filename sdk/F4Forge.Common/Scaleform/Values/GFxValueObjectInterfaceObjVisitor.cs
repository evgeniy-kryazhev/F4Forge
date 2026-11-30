namespace F4Forge.Scaleform.Values;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>Scaleform::GFx::Value::ObjectInterface::ObjVisitor</c>.</summary>
public sealed class GFxValueObjectInterfaceObjVisitor : CommonLibObject
{
    internal GFxValueObjectInterfaceObjVisitor(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static GFxValueObjectInterfaceObjVisitor? FromHandle(nint address) => address == 0 ? null : new GFxValueObjectInterfaceObjVisitor(address);

    /// <summary><c>Scaleform::GFx::Value::ObjectInterface::ObjVisitor::IncludeAS3PublicMembers() const</c></summary>
    public bool IncludeAS3PublicMembers() =>
        Bindings.Scaleform.GFxValueObjectInterfaceObjVisitor.IncludeAS3PublicMembers(Handle);

    /// <summary><c>Scaleform::GFx::Value::ObjectInterface::ObjVisitor::Visit(const char *, const Scaleform::GFx::Value &amp;)</c></summary>
    public void Visit(nint name, GFxValue val)
    {
        ArgumentNullException.ThrowIfNull(val);
        Bindings.Scaleform.GFxValueObjectInterfaceObjVisitor.Visit(Handle, name, val.Handle);
    }
}
