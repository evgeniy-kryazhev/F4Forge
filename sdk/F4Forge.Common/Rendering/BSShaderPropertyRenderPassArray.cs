namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSShaderProperty::RenderPassArray</c>.</summary>
public sealed class BSShaderPropertyRenderPassArray : CommonLibObject
{
    internal BSShaderPropertyRenderPassArray(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSShaderPropertyRenderPassArray? FromHandle(nint address) => address == 0 ? null : new BSShaderPropertyRenderPassArray(address);

    /// <summary><c>RE::BSShaderProperty::RenderPassArray::RenderPassArray()</c></summary>
    public static OwnedValue<BSShaderPropertyRenderPassArray> Create()
    {
        var result = Bindings.BSShaderPropertyRenderPassArray.CreateOverload30407b027f63e2a8();
        return OwnedValue<BSShaderPropertyRenderPassArray>.Create(result, static address => new BSShaderPropertyRenderPassArray(address));
    }
}
