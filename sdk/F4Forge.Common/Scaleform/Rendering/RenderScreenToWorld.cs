namespace F4Forge.Scaleform.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>Scaleform::Render::ScreenToWorld</c>.</summary>
public sealed class RenderScreenToWorld : CommonLibObject
{
    internal RenderScreenToWorld(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static RenderScreenToWorld? FromHandle(nint address) => address == 0 ? null : new RenderScreenToWorld(address);

    /// <summary><c>Scaleform::Render::ScreenToWorld::ScreenToWorld()</c></summary>
    public static OwnedValue<RenderScreenToWorld> Create() =>
        OwnedValue<RenderScreenToWorld>.Create(Bindings.Scaleform.RenderScreenToWorld.CreateOverloadfa26531f7cbce62(), static address => new RenderScreenToWorld(address));
}
