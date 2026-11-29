namespace F4Forge.Scaleform.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>Scaleform::Render::ContextImpl::RenderNotify::ServiceCommand</c>.</summary>
public sealed class RenderContextImplRenderNotifyServiceCommand : CommonLibObject
{
    internal RenderContextImplRenderNotifyServiceCommand(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static RenderContextImplRenderNotifyServiceCommand? FromHandle(nint address) => address == 0 ? null : new RenderContextImplRenderNotifyServiceCommand(address);

    /// <summary><c>Scaleform::Render::ContextImpl::RenderNotify::ServiceCommand::Execute()</c></summary>
    public void Execute() =>
        Bindings.Scaleform.RenderContextImplRenderNotifyServiceCommand.Execute(Handle);
}
