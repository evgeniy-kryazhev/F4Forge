namespace F4Forge.Scaleform.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>Scaleform::Render::ThreadCommandQueue</c>.</summary>
public sealed class RenderThreadCommandQueue : CommonLibObject
{
    internal RenderThreadCommandQueue(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static RenderThreadCommandQueue? FromHandle(nint address) => address == 0 ? null : new RenderThreadCommandQueue(address);

    /// <summary><c>Scaleform::Render::ThreadCommandQueue::GetRenderInterfaces(Scaleform::Render::Interfaces *)</c></summary>
    public void GetRenderInterfaces(nint ptr) =>
        Bindings.Scaleform.RenderThreadCommandQueue.GetRenderInterfaces(Handle, ptr);

    /// <summary><c>Scaleform::Render::ThreadCommandQueue::PushThreadCommand(Scaleform::Render::ThreadCommand *)</c></summary>
    public void PushThreadCommand(RenderThreadCommand? command) =>
        Bindings.Scaleform.RenderThreadCommandQueue.PushThreadCommand(Handle, command?.Handle ?? 0);
}
