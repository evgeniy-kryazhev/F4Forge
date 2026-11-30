namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::BSTextureSet</c>.</summary>
public sealed class BSTextureSet : CommonLibObject
{
    internal BSTextureSet(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSTextureSet? FromHandle(nint address) => address == 0 ? null : new BSTextureSet(address);

    /// <summary>Views the same native address as its primary NiObject base subobject.</summary>
    public NiObject AsNiObject() => ShareLifetime(new NiObject(Handle));

    /// <summary>Views the same native address as its primary NiRefObject base subobject.</summary>
    public NiRefObject AsNiRefObject() => ShareLifetime(new NiRefObject(Handle));

    /// <summary><c>RE::BSTextureSet::GetTexture(RE::BSShaderProperty::TextureTypeEnum, RE::NiPointer&lt;RE::NiTexture&gt; *, bool)</c></summary>
    public void GetTexture(int type, nint texture, bool srgb) =>
        Bindings.BSTextureSet.GetTextureOverloadbefed7476c228b88(Handle, type, texture, srgb);

    /// <summary><c>RE::BSTextureSet::GetTexture(const void *, RE::BSShaderProperty::TextureTypeEnum, RE::NiPointer&lt;RE::NiTexture&gt; *, bool)</c></summary>
    public void GetTexture(nint prefetchedHandle, int type, nint texture, bool srgb) =>
        Bindings.BSTextureSet.GetTextureOverload4eaf4884119f11f7(Handle, prefetchedHandle, type, texture, srgb);

    /// <summary><c>RE::BSTextureSet::GetTextureFilename(RE::BSShaderProperty::TextureTypeEnum)</c></summary>
    public nint GetTextureFilename(int type) =>
        Bindings.BSTextureSet.GetTextureFilename(Handle, type);

    /// <summary><c>RE::BSTextureSet::GetTextureFilenameFS(RE::BSShaderProperty::TextureTypeEnum)</c></summary>
    public DetailBSFixedStringOfCharAndFalse? GetTextureFilenameFS(int type)
    {
        var result = Bindings.BSTextureSet.GetTextureFilenameFS(Handle, type);
        return ShareLifetime(DetailBSFixedStringOfCharAndFalse.FromHandle(result));
    }

    /// <summary><c>RE::BSTextureSet::SetTextureFilename(RE::BSShaderProperty::TextureTypeEnum, const char *)</c></summary>
    public void SetTextureFilename(int type, nint filename) =>
        Bindings.BSTextureSet.SetTextureFilename(Handle, type, filename);
}
