namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::ImageSpaceModifierInstanceRB</c>.</summary>
public sealed class ImageSpaceModifierInstanceRB : CommonLibObject
{
    internal ImageSpaceModifierInstanceRB(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ImageSpaceModifierInstanceRB? FromHandle(nint address) => address == 0 ? null : new ImageSpaceModifierInstanceRB(address);

    /// <summary><c>RE::ImageSpaceModifierInstanceRB::Apply()</c></summary>
    public void Apply() =>
        Bindings.ImageSpaceModifierInstanceRB.Apply(Handle);

    /// <summary><c>RE::ImageSpaceModifierInstanceRB::PrintInfo(char *)</c></summary>
    public void PrintInfo(nint buffer) =>
        Bindings.ImageSpaceModifierInstanceRB.PrintInfo(Handle, buffer);
}
