namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSAttachTechniques::AttachTechniqueInput</c>.</summary>
public sealed class BSAttachTechniquesAttachTechniqueInput : CommonLibObject
{
    internal BSAttachTechniquesAttachTechniqueInput(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSAttachTechniquesAttachTechniqueInput? FromHandle(nint address) => address == 0 ? null : new BSAttachTechniquesAttachTechniqueInput(address);

    /// <summary><c>RE::BSAttachTechniques::AttachTechniqueInput::Clear()</c></summary>
    public void Clear() =>
        Bindings.BSAttachTechniquesAttachTechniqueInput.Clear(Handle);
}
