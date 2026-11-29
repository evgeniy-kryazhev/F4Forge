namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSGraphics::Renderer</c>.</summary>
public sealed class BSGraphicsRenderer : CommonLibObject
{
    internal BSGraphicsRenderer(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSGraphicsRenderer? FromHandle(nint address) => address == 0 ? null : new BSGraphicsRenderer(address);

    /// <summary><c>RE::BSGraphics::Renderer::Begin(unsigned int)</c></summary>
    public void Begin(uint windowID) =>
        Bindings.BSGraphicsRenderer.Begin(Handle, windowID);

    /// <summary><c>RE::BSGraphics::Renderer::DecRef(RE::BSGraphics::Buffer *)</c></summary>
    public void DecRef(nint vertexBuffer) =>
        Bindings.BSGraphicsRenderer.DecRef(Handle, vertexBuffer);

    /// <summary><c>RE::BSGraphics::Renderer::End()</c></summary>
    public void End() =>
        Bindings.BSGraphicsRenderer.End(Handle);

    /// <summary><c>RE::BSGraphics::Renderer::IncRef(RE::BSGraphics::Buffer *)</c></summary>
    public void IncRef(nint vertexBuffer) =>
        Bindings.BSGraphicsRenderer.IncRef(Handle, vertexBuffer);

    /// <summary><c>RE::BSGraphics::Renderer::Lock()</c></summary>
    public void Lock() =>
        Bindings.BSGraphicsRenderer.Lock(Handle);

    /// <summary><c>RE::BSGraphics::Renderer::Unlock()</c></summary>
    public void Unlock() =>
        Bindings.BSGraphicsRenderer.Unlock(Handle);
}
