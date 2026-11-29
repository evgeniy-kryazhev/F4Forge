namespace F4Forge.Rendering;

using F4Forge.Bridge;

/// <summary>Operations on <c>RE::BSShaderUtil</c>.</summary>
public static class BSShaderUtil
{
    /// <summary><c>RE::BSShaderUtil::SetMaterialAlpha(RE::NiAvObject*, float, bool)</c></summary>
    public static void SetMaterialAlpha(nint @object, float alpha, bool onlyFade) =>
        Bindings.BSShaderUtil.SetMaterialAlpha(@object, alpha, onlyFade);
}
