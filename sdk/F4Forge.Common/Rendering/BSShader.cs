namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSShader</c>.</summary>
public sealed class BSShader : CommonLibObject
{
    internal BSShader(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSShader? FromHandle(nint address) => address == 0 ? null : new BSShader(address);

    /// <summary>Views the same native address as its primary NiRefObject base subobject.</summary>
    public NiRefObject AsNiRefObject() => ShareLifetime(new NiRefObject(Handle));

    /// <summary><c>RE::BSShader::GetBonesVertexConstant() const</c></summary>
    public uint GetBonesVertexConstant() =>
        Bindings.BSShader.GetBonesVertexConstant(Handle);

    /// <summary><c>RE::BSShader::GetTechniqueName(unsigned int, char *, unsigned int)</c></summary>
    public void GetTechniqueName(uint techniqueID, nint buffer, uint bufferSize) =>
        Bindings.BSShader.GetTechniqueName(Handle, techniqueID, buffer, bufferSize);

    /// <summary><c>RE::BSShader::RecreateRendererData()</c></summary>
    public void RecreateRendererData() =>
        Bindings.BSShader.RecreateRendererData(Handle);

    /// <summary><c>RE::BSShader::ReloadShaders(bool)</c></summary>
    public void ReloadShaders(bool clear) =>
        Bindings.BSShader.ReloadShaders(Handle, clear);

    /// <summary><c>RE::BSShader::RestoreGeometry(RE::BSRenderPass*)</c></summary>
    public void RestoreGeometry(nint currentPass) =>
        Bindings.BSShader.RestoreGeometry(Handle, currentPass);

    /// <summary><c>RE::BSShader::RestoreMaterial(const RE::BSShaderMaterial*)</c></summary>
    public void RestoreMaterial(BSShaderMaterial? material) =>
        Bindings.BSShader.RestoreMaterial(Handle, material?.Handle ?? 0);

    /// <summary><c>RE::BSShader::RestoreTechnique(unsigned int)</c></summary>
    public void RestoreTechnique(uint currentPass) =>
        Bindings.BSShader.RestoreTechnique(Handle, currentPass);

    /// <summary><c>RE::BSShader::SetupGeometry(RE::BSRenderPass*)</c></summary>
    public void SetupGeometry(nint currentPass) =>
        Bindings.BSShader.SetupGeometry(Handle, currentPass);

    /// <summary><c>RE::BSShader::SetupMaterial(const RE::BSShaderMaterial*)</c></summary>
    public void SetupMaterial(BSShaderMaterial? material) =>
        Bindings.BSShader.SetupMaterial(Handle, material?.Handle ?? 0);

    /// <summary><c>RE::BSShader::SetupMaterialSecondary(const RE::BSShaderMaterial*)</c></summary>
    public void SetupMaterialSecondary(BSShaderMaterial? material) =>
        Bindings.BSShader.SetupMaterialSecondary(Handle, material?.Handle ?? 0);

    /// <summary><c>RE::BSShader::SetupTechnique(unsigned int)</c></summary>
    public bool SetupTechnique(uint currentPass) =>
        Bindings.BSShader.SetupTechnique(Handle, currentPass);
}
