namespace F4Forge.Scaleform.Movies;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>Scaleform::GFx::ASIntervalTimerIntf</c>.</summary>
public sealed class GFxASIntervalTimerIntf : CommonLibObject
{
    internal GFxASIntervalTimerIntf(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static GFxASIntervalTimerIntf? FromHandle(nint address) => address == 0 ? null : new GFxASIntervalTimerIntf(address);

    /// <summary><c>Scaleform::GFx::ASIntervalTimerIntf::Clear()</c></summary>
    public void Clear() =>
        Bindings.Scaleform.GFxASIntervalTimerIntf.Clear(Handle);

    /// <summary><c>Scaleform::GFx::ASIntervalTimerIntf::ClearFor(Scaleform::GFx::MovieImpl *, Scaleform::GFx::MovieDefImpl *)</c></summary>
    public bool ClearFor(nint root, nint def) =>
        Bindings.Scaleform.GFxASIntervalTimerIntf.ClearFor(Handle, root, def);

    /// <summary><c>Scaleform::GFx::ASIntervalTimerIntf::GetId() const</c></summary>
    public int GetId() =>
        Bindings.Scaleform.GFxASIntervalTimerIntf.GetId(Handle);

    /// <summary><c>Scaleform::GFx::ASIntervalTimerIntf::GetNextInvokeTime() const</c></summary>
    public ulong GetNextInvokeTime() =>
        Bindings.Scaleform.GFxASIntervalTimerIntf.GetNextInvokeTime(Handle);

    /// <summary><c>Scaleform::GFx::ASIntervalTimerIntf::Invoke(Scaleform::GFx::MovieImpl *, float)</c></summary>
    public bool Invoke(nint root, float frameTime) =>
        Bindings.Scaleform.GFxASIntervalTimerIntf.Invoke(Handle, root, frameTime);

    /// <summary><c>Scaleform::GFx::ASIntervalTimerIntf::IsActive() const</c></summary>
    public bool IsActive() =>
        Bindings.Scaleform.GFxASIntervalTimerIntf.IsActive(Handle);

    /// <summary><c>Scaleform::GFx::ASIntervalTimerIntf::SetId(int)</c></summary>
    public void SetId(int id) =>
        Bindings.Scaleform.GFxASIntervalTimerIntf.SetId(Handle, id);

    /// <summary><c>Scaleform::GFx::ASIntervalTimerIntf::Start(Scaleform::GFx::MovieImpl *)</c></summary>
    public void Start(nint root) =>
        Bindings.Scaleform.GFxASIntervalTimerIntf.Start(Handle, root);
}
