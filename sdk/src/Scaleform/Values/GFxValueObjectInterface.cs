namespace F4Forge.Scaleform.Values;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>Scaleform::GFx::Value::ObjectInterface</c>.</summary>
public sealed class GFxValueObjectInterface : CommonLibObject
{
    internal GFxValueObjectInterface(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static GFxValueObjectInterface? FromHandle(nint address) => address == 0 ? null : new GFxValueObjectInterface(address);

    /// <summary><c>Scaleform::GFx::Value::ObjectInterface::GetArraySize(void *) const</c></summary>
    public uint GetArraySize(nint data) =>
        Bindings.Scaleform.GFxValueObjectInterface.GetArraySize(Handle, data);

    /// <summary><c>Scaleform::GFx::Value::ObjectInterface::GetDisplayInfo(void *, Scaleform::GFx::Value::DisplayInfo *) const</c></summary>
    public bool GetDisplayInfo(nint data, GFxValueDisplayInfo? info) =>
        Bindings.Scaleform.GFxValueObjectInterface.GetDisplayInfo(Handle, data, info?.Handle ?? 0);

    /// <summary><c>Scaleform::GFx::Value::ObjectInterface::GetElement(void *, unsigned int, Scaleform::GFx::Value *) const</c></summary>
    public bool GetElement(nint data, uint idx, GFxValue? val) =>
        Bindings.Scaleform.GFxValueObjectInterface.GetElement(Handle, data, idx, val?.Handle ?? 0);

    /// <summary><c>Scaleform::GFx::Value::ObjectInterface::GetMember(void *, const char *, Scaleform::GFx::Value *, bool) const</c></summary>
    public bool GetMember(nint data, nint name, GFxValue? val, bool isdobj) =>
        Bindings.Scaleform.GFxValueObjectInterface.GetMember(Handle, data, name, val?.Handle ?? 0, isdobj);

    /// <summary><c>Scaleform::GFx::Value::ObjectInterface::HasMember(void *, const char *, bool) const</c></summary>
    public bool HasMember(nint data, nint name, bool isdobj) =>
        Bindings.Scaleform.GFxValueObjectInterface.HasMember(Handle, data, name, isdobj);

    /// <summary><c>Scaleform::GFx::Value::ObjectInterface::Invoke(void *, Scaleform::GFx::Value *, const char *, const Scaleform::GFx::Value *, unsigned long long, bool)</c></summary>
    /// <remarks>Pass the address of a contiguous array of numArgs native GFx values, or zero for an empty array.</remarks>
    public bool Invoke(nint data, GFxValue? result, nint name, nint arguments, ulong numArgs, bool isdobj) =>
        Bindings.Scaleform.GFxValueObjectInterface.Invoke(Handle, data, result?.Handle ?? 0, name, arguments, numArgs, isdobj);

    /// <summary><c>Scaleform::GFx::Value::ObjectInterface::ObjectAddRef(Scaleform::GFx::Value *, void *)</c></summary>
    public void ObjectAddRef(GFxValue? val, nint obj) =>
        Bindings.Scaleform.GFxValueObjectInterface.ObjectAddRef(Handle, val?.Handle ?? 0, obj);

    /// <summary><c>Scaleform::GFx::Value::ObjectInterface::ObjectRelease(Scaleform::GFx::Value *, void *)</c></summary>
    public void ObjectRelease(GFxValue? val, nint obj) =>
        Bindings.Scaleform.GFxValueObjectInterface.ObjectRelease(Handle, val?.Handle ?? 0, obj);

    /// <summary><c>Scaleform::GFx::Value::ObjectInterface::PushBack(void *, const Scaleform::GFx::Value &amp;)</c></summary>
    public bool PushBack(nint data, GFxValue value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return Bindings.Scaleform.GFxValueObjectInterface.PushBack(Handle, data, value.Handle);
    }

    /// <summary><c>Scaleform::GFx::Value::ObjectInterface::RemoveElements(void *, unsigned int, int)</c></summary>
    public bool RemoveElements(nint data, uint idx, int count) =>
        Bindings.Scaleform.GFxValueObjectInterface.RemoveElements(Handle, data, idx, count);

    /// <summary><c>Scaleform::GFx::Value::ObjectInterface::SetElement(void *, unsigned int, const Scaleform::GFx::Value &amp;)</c></summary>
    public bool SetElement(nint data, uint idx, GFxValue val)
    {
        ArgumentNullException.ThrowIfNull(val);
        return Bindings.Scaleform.GFxValueObjectInterface.SetElement(Handle, data, idx, val.Handle);
    }

    /// <summary><c>Scaleform::GFx::Value::ObjectInterface::SetMember(void *, const char *, const Scaleform::GFx::Value &amp;, bool)</c></summary>
    public bool SetMember(nint data, nint name, GFxValue value, bool isdobj)
    {
        ArgumentNullException.ThrowIfNull(value);
        return Bindings.Scaleform.GFxValueObjectInterface.SetMember(Handle, data, name, value.Handle, isdobj);
    }

    /// <summary><c>Scaleform::GFx::Value::ObjectInterface::VisitMembers(void *, Scaleform::GFx::Value::ObjectInterface::ObjVisitor *, bool) const</c></summary>
    public void VisitMembers(nint data, GFxValueObjectInterfaceObjVisitor? visitor, bool isDObj) =>
        Bindings.Scaleform.GFxValueObjectInterface.VisitMembers(Handle, data, visitor?.Handle ?? 0, isDObj);
}
