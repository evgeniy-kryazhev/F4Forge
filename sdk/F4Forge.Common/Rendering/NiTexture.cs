namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::NiTexture</c>.</summary>
public sealed class NiTexture : CommonLibObject
{
    internal NiTexture(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static NiTexture? FromHandle(nint address) => address == 0 ? null : new NiTexture(address);

    /// <summary>Views the same native address as its primary NiObject base subobject.</summary>
    public NiObject AsNiObject() => ShareLifetime(new NiObject(Handle));

    /// <summary>Views the same native address as its primary NiRefObject base subobject.</summary>
    public NiRefObject AsNiRefObject() => ShareLifetime(new NiRefObject(Handle));

    /// <summary><c>RE::NiTexture::GetName() const</c></summary>
    public NativeValue GetName() =>
        Bindings.NiTexture.GetName(Handle);

    /// <summary><c>RE::NiTexture::IsBSTextureArray()</c></summary>
    public nint IsBSTextureArray() =>
        Bindings.NiTexture.IsBSTextureArray(Handle);

    /// <summary><c>RE::NiTexture::SetAllowDegrade(bool)</c></summary>
    public static void SetAllowDegrade(bool allow) =>
        Bindings.NiTexture.SetAllowDegrade(allow);
}
