namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::ImageSpaceModifierInstance</c>.</summary>
public sealed class ImageSpaceModifierInstance : CommonLibObject
{
    internal ImageSpaceModifierInstance(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ImageSpaceModifierInstance? FromHandle(nint address) => address == 0 ? null : new ImageSpaceModifierInstance(address);

    /// <summary>Views the same native address as its primary NiObject base subobject.</summary>
    public NiObject AsNiObject() => ShareLifetime(new NiObject(Handle));

    /// <summary>Views the same native address as its primary NiRefObject base subobject.</summary>
    public NiRefObject AsNiRefObject() => ShareLifetime(new NiRefObject(Handle));

    /// <summary><c>RE::ImageSpaceModifierInstance::Apply()</c></summary>
    public void Apply() =>
        Bindings.ImageSpaceModifierInstance.Apply(Handle);

    /// <summary><c>RE::ImageSpaceModifierInstance::IsExpired()</c></summary>
    public bool IsExpired() =>
        Bindings.ImageSpaceModifierInstance.IsExpired(Handle);

    /// <summary><c>RE::ImageSpaceModifierInstance::IsForm()</c></summary>
    public ImageSpaceModifierInstanceForm? IsForm()
    {
        var result = Bindings.ImageSpaceModifierInstance.IsForm(Handle);
        return ShareLifetime(ImageSpaceModifierInstanceForm.FromHandle(result));
    }

    /// <summary><c>RE::ImageSpaceModifierInstance::PrintInfo(char *)</c></summary>
    public void PrintInfo(nint buffer) =>
        Bindings.ImageSpaceModifierInstance.PrintInfo(Handle, buffer);

    /// <summary><c>RE::ImageSpaceModifierInstance::Stop()</c></summary>
    public void Stop() =>
        Bindings.ImageSpaceModifierInstance.Stop(Handle);
}
