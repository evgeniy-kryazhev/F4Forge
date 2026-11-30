namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::ImageSpaceModifierInstanceDOF</c>.</summary>
public sealed class ImageSpaceModifierInstanceDOF : CommonLibObject
{
    internal ImageSpaceModifierInstanceDOF(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ImageSpaceModifierInstanceDOF? FromHandle(nint address) => address == 0 ? null : new ImageSpaceModifierInstanceDOF(address);

    /// <summary>Views the same native address as its primary ImageSpaceModifierInstanceTemp base subobject.</summary>
    public ImageSpaceModifierInstanceTemp AsImageSpaceModifierInstanceTemp() => ShareLifetime(new ImageSpaceModifierInstanceTemp(Handle));

    /// <summary>Views the same native address as its primary ImageSpaceModifierInstance base subobject.</summary>
    public ImageSpaceModifierInstance AsImageSpaceModifierInstance() => ShareLifetime(new ImageSpaceModifierInstance(Handle));

    /// <summary>Views the same native address as its primary NiObject base subobject.</summary>
    public NiObject AsNiObject() => ShareLifetime(new NiObject(Handle));

    /// <summary>Views the same native address as its primary NiRefObject base subobject.</summary>
    public NiRefObject AsNiRefObject() => ShareLifetime(new NiRefObject(Handle));

    /// <summary><c>RE::ImageSpaceModifierInstanceDOF::Apply()</c></summary>
    public void Apply() =>
        Bindings.ImageSpaceModifierInstanceDOF.Apply(Handle);

    /// <summary><c>RE::ImageSpaceModifierInstanceDOF::PrintInfo(char *)</c></summary>
    public void PrintInfo(nint buffer) =>
        Bindings.ImageSpaceModifierInstanceDOF.PrintInfo(Handle, buffer);

    /// <summary><c>RE::ImageSpaceModifierInstanceDOF::Trigger(float, float, float, float, RE::ImageSpaceModifierInstanceDOF::DepthOfFieldMode, float, float)</c></summary>
    public static ImageSpaceModifierInstanceDOF? Trigger(
        float distance,
        float range,
        float vignetteRadius,
        float vignetteStrength,
        int mode,
        float strength,
        float duration)
    {
        var result = Bindings.ImageSpaceModifierInstanceDOF.Trigger(
            distance,
            range,
            vignetteRadius,
            vignetteStrength,
            mode,
            strength,
            duration);
        return ImageSpaceModifierInstanceDOF.FromHandle(result);
    }
}
