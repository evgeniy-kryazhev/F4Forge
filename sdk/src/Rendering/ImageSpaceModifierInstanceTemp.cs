namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::ImageSpaceModifierInstanceTemp</c>.</summary>
public sealed class ImageSpaceModifierInstanceTemp : CommonLibObject
{
    internal ImageSpaceModifierInstanceTemp(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ImageSpaceModifierInstanceTemp? FromHandle(nint address) => address == 0 ? null : new ImageSpaceModifierInstanceTemp(address);

    /// <summary>Views the same native address as its primary ImageSpaceModifierInstance base subobject.</summary>
    public ImageSpaceModifierInstance AsImageSpaceModifierInstance() => ShareLifetime(new ImageSpaceModifierInstance(Handle));

    /// <summary>Views the same native address as its primary NiObject base subobject.</summary>
    public NiObject AsNiObject() => ShareLifetime(new NiObject(Handle));

    /// <summary>Views the same native address as its primary NiRefObject base subobject.</summary>
    public NiRefObject AsNiRefObject() => ShareLifetime(new NiRefObject(Handle));

    /// <summary><c>RE::ImageSpaceModifierInstanceTemp::IsExpired()</c></summary>
    public bool IsExpired() =>
        Bindings.ImageSpaceModifierInstanceTemp.IsExpired(Handle);

    /// <summary><c>RE::ImageSpaceModifierInstanceTemp::PrintInfo(char *)</c></summary>
    public void PrintInfo(nint buffer) =>
        Bindings.ImageSpaceModifierInstanceTemp.PrintInfo(Handle, buffer);
}
