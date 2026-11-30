namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::NiShadeProperty</c>.</summary>
public sealed class NiShadeProperty : CommonLibObject
{
    internal NiShadeProperty(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static NiShadeProperty? FromHandle(nint address) => address == 0 ? null : new NiShadeProperty(address);

    /// <summary>Views the same native address as its primary NiProperty base subobject.</summary>
    public NiProperty AsNiProperty() => ShareLifetime(new NiProperty(Handle));

    /// <summary>Views the same native address as its primary NiObjectNET base subobject.</summary>
    public NiObjectNET AsNiObjectNET() => ShareLifetime(new NiObjectNET(Handle));

    /// <summary>Views the same native address as its primary NiObject base subobject.</summary>
    public NiObject AsNiObject() => ShareLifetime(new NiObject(Handle));

    /// <summary>Views the same native address as its primary NiRefObject base subobject.</summary>
    public NiRefObject AsNiRefObject() => ShareLifetime(new NiRefObject(Handle));

    /// <summary><c>RE::NiShadeProperty::SetupGeometry(RE::BSGeometry*)</c></summary>
    public bool SetupGeometry(BSGeometry? geometry) =>
        Bindings.NiShadeProperty.SetupGeometry(Handle, geometry?.Handle ?? 0);
}
