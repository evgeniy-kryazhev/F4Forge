namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSShaderTextureSet</c>.</summary>
public sealed class BSShaderTextureSet : CommonLibObject
{
    internal BSShaderTextureSet(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSShaderTextureSet? FromHandle(nint address) => address == 0 ? null : new BSShaderTextureSet(address);

    /// <summary>Views the same native address as its primary BSTextureSet base subobject.</summary>
    public BSTextureSet AsBSTextureSet() => ShareLifetime(new BSTextureSet(Handle));

    /// <summary>Views the same native address as its primary NiObject base subobject.</summary>
    public NiObject AsNiObject() => ShareLifetime(new NiObject(Handle));

    /// <summary>Views the same native address as its primary NiRefObject base subobject.</summary>
    public NiRefObject AsNiRefObject() => ShareLifetime(new NiRefObject(Handle));

    /// <summary><c>RE::BSShaderTextureSet::CreateObject()</c></summary>
    public static BSShaderTextureSet? CreateObject()
    {
        var result = Bindings.BSShaderTextureSet.CreateObject();
        return BSShaderTextureSet.FromHandle(result);
    }
}
