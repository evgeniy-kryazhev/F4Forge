namespace F4Forge.Scaleform.Resources;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>Scaleform::GFx::ResourceLibBase</c>.</summary>
public sealed class GFxResourceLibBase : CommonLibObject
{
    internal GFxResourceLibBase(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static GFxResourceLibBase? FromHandle(nint address) => address == 0 ? null : new GFxResourceLibBase(address);

    /// <summary><c>Scaleform::GFx::ResourceLibBase::PinResource(Scaleform::GFx::Resource *)</c></summary>
    public void PinResource(GFxResource? res) =>
        Bindings.Scaleform.GFxResourceLibBase.PinResource(Handle, res?.Handle ?? 0);

    /// <summary><c>Scaleform::GFx::ResourceLibBase::RemoveResourceOnRelease(Scaleform::GFx::Resource *)</c></summary>
    public void RemoveResourceOnRelease(GFxResource? res) =>
        Bindings.Scaleform.GFxResourceLibBase.RemoveResourceOnRelease(Handle, res?.Handle ?? 0);

    /// <summary><c>Scaleform::GFx::ResourceLibBase::UnpinResource(Scaleform::GFx::Resource *)</c></summary>
    public void UnpinResource(GFxResource? res) =>
        Bindings.Scaleform.GFxResourceLibBase.UnpinResource(Handle, res?.Handle ?? 0);
}
