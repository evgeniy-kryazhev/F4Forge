namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSTriShape</c>.</summary>
public sealed class BSTriShape : CommonLibObject
{
    internal BSTriShape(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSTriShape? FromHandle(nint address) => address == 0 ? null : new BSTriShape(address);

    /// <summary>Views the same native address as its primary BSGeometry base subobject.</summary>
    public BSGeometry AsBSGeometry() => ShareLifetime(new BSGeometry(Handle));

    /// <summary>Views the same native address as its primary NiAVObject base subobject.</summary>
    public NiAVObject AsNiAVObject() => ShareLifetime(new NiAVObject(Handle));

    /// <summary>Views the same native address as its primary NiObjectNET base subobject.</summary>
    public NiObjectNET AsNiObjectNET() => ShareLifetime(new NiObjectNET(Handle));

    /// <summary>Views the same native address as its primary NiObject base subobject.</summary>
    public NiObject AsNiObject() => ShareLifetime(new NiObject(Handle));

    /// <summary>Views the same native address as its primary NiRefObject base subobject.</summary>
    public NiRefObject AsNiRefObject() => ShareLifetime(new NiRefObject(Handle));

    /// <summary><c>RE::BSTriShape::CreateClone(RE::NiCloningProcess&amp;)</c></summary>
    public NiObject? CreateClone(nint cloneData)
    {
        var result = Bindings.BSTriShape.CreateClone(Handle, cloneData);
        return ShareLifetime(NiObject.FromHandle(result));
    }

    /// <summary><c>RE::BSTriShape::GetRTTI() const</c></summary>
    public NiRTTI? GetRTTI()
    {
        var result = Bindings.BSTriShape.GetRTTI(Handle);
        return ShareLifetime(NiRTTI.FromHandle(result));
    }

    /// <summary><c>RE::BSTriShape::IsEqual(RE::NiObject*)</c></summary>
    public bool IsEqual(NiObject? @object) =>
        Bindings.BSTriShape.IsEqual(Handle, @object?.Handle ?? 0);

    /// <summary><c>RE::BSTriShape::IsTriShape()</c></summary>
    public BSTriShape? IsTriShape()
    {
        var result = Bindings.BSTriShape.IsTriShape(Handle);
        return ShareLifetime(BSTriShape.FromHandle(result));
    }

    /// <summary><c>RE::BSTriShape::LinkObject(RE::NiStream&amp;)</c></summary>
    public void LinkObject(NiStream stream)
    {
        ArgumentNullException.ThrowIfNull(stream);

        Bindings.BSTriShape.LinkObject(Handle, stream.Handle);
    }

    /// <summary><c>RE::BSTriShape::LoadBinary(RE::NiStream&amp;)</c></summary>
    public void LoadBinary(NiStream stream)
    {
        ArgumentNullException.ThrowIfNull(stream);

        Bindings.BSTriShape.LoadBinary(Handle, stream.Handle);
    }

    /// <summary><c>RE::BSTriShape::RegisterStreamables(RE::NiStream&amp;)</c></summary>
    public bool RegisterStreamables(NiStream stream)
    {
        ArgumentNullException.ThrowIfNull(stream);

        return Bindings.BSTriShape.RegisterStreamables(Handle, stream.Handle);
    }

    /// <summary><c>RE::BSTriShape::SaveBinary(RE::NiStream&amp;)</c></summary>
    public void SaveBinary(NiStream stream)
    {
        ArgumentNullException.ThrowIfNull(stream);

        Bindings.BSTriShape.SaveBinary(Handle, stream.Handle);
    }
}
