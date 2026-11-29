namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSGraphics::RenderTargetManager</c>.</summary>
public sealed class BSGraphicsRenderTargetManager : CommonLibObject
{
    internal BSGraphicsRenderTargetManager(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSGraphicsRenderTargetManager? FromHandle(nint address) => address == 0 ? null : new BSGraphicsRenderTargetManager(address);

    /// <summary><c>RE::BSGraphics::RenderTargetManager::GetSingleton()</c></summary>
    public static BSGraphicsRenderTargetManager? GetSingleton()
    {
        var result = Bindings.BSGraphicsRenderTargetManager.GetSingleton();
        return BSGraphicsRenderTargetManager.FromHandle(result);
    }

    /// <summary><c>RE::BSGraphics::RenderTargetManager::SetEnableDynamicResolution(bool)</c></summary>
    public void SetEnableDynamicResolution(bool enableDynamicResolution) =>
        Bindings.BSGraphicsRenderTargetManager.SetEnableDynamicResolution(Handle, enableDynamicResolution);
}
