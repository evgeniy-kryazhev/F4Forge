namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::NiProperty</c>.</summary>
public sealed class NiProperty : CommonLibObject
{
    internal NiProperty(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static NiProperty? FromHandle(nint address) => address == 0 ? null : new NiProperty(address);

    /// <summary>Views the same native address as its primary NiObjectNET base subobject.</summary>
    public NiObjectNET AsNiObjectNET() => ShareLifetime(new NiObjectNET(Handle));

    /// <summary>Views the same native address as its primary NiObject base subobject.</summary>
    public NiObject AsNiObject() => ShareLifetime(new NiObject(Handle));

    /// <summary>Views the same native address as its primary NiRefObject base subobject.</summary>
    public NiRefObject AsNiRefObject() => ShareLifetime(new NiRefObject(Handle));

    /// <summary><c>RE::NiProperty::Type()</c></summary>
    public int Type() =>
        Bindings.NiProperty.Type(Handle);

    /// <summary><c>RE::NiProperty::Update(RE::NiUpdateData&amp;)</c></summary>
    public void Update(nint updateData) =>
        Bindings.NiProperty.Update(Handle, updateData);
}
