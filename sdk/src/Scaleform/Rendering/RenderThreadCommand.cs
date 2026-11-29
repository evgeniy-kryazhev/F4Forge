namespace F4Forge.Scaleform.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>Scaleform::Render::ThreadCommand</c>.</summary>
public sealed class RenderThreadCommand : CommonLibObject
{
    internal RenderThreadCommand(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static RenderThreadCommand? FromHandle(nint address) => address == 0 ? null : new RenderThreadCommand(address);

    /// <summary><c>Scaleform::Render::ThreadCommand::Execute()</c></summary>
    public void Execute() =>
        Bindings.Scaleform.RenderThreadCommand.Execute(Handle);
}
