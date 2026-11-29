namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::ReferenceEffect</c>.</summary>
public sealed class ReferenceEffect : CommonLibObject
{
    internal ReferenceEffect(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ReferenceEffect? FromHandle(nint address) => address == 0 ? null : new ReferenceEffect(address);

    /// <summary>Views the same native address as its primary BSTempEffect base subobject.</summary>
    public BSTempEffect AsBSTempEffect() => ShareLifetime(new BSTempEffect(Handle));

    /// <summary>Views the same native address as its primary NiObject base subobject.</summary>
    public NiObject AsNiObject() => ShareLifetime(new NiObject(Handle));

    /// <summary>Views the same native address as its primary NiRefObject base subobject.</summary>
    public NiRefObject AsNiRefObject() => ShareLifetime(new NiRefObject(Handle));

    /// <summary><c>RE::ReferenceEffect::ClearTarget()</c></summary>
    public void ClearTarget() =>
        Bindings.ReferenceEffect.ClearTarget(Handle);

    /// <summary><c>RE::ReferenceEffect::DetachImpl()</c></summary>
    public void DetachImpl() =>
        Bindings.ReferenceEffect.DetachImpl(Handle);

    /// <summary><c>RE::ReferenceEffect::GetAttachRoot()</c></summary>
    public NiAVObject? GetAttachRoot()
    {
        var result = Bindings.ReferenceEffect.GetAttachRoot(Handle);
        return ShareLifetime(NiAVObject.FromHandle(result));
    }

    /// <summary><c>RE::ReferenceEffect::GetAttached()</c></summary>
    public bool GetAttached() =>
        Bindings.ReferenceEffect.GetAttached(Handle);

    /// <summary><c>RE::ReferenceEffect::Init()</c></summary>
    public bool Init() =>
        Bindings.ReferenceEffect.Init(Handle);

    /// <summary><c>RE::ReferenceEffect::Resume()</c></summary>
    public void Resume() =>
        Bindings.ReferenceEffect.Resume(Handle);

    /// <summary><c>RE::ReferenceEffect::Suspend()</c></summary>
    public void Suspend() =>
        Bindings.ReferenceEffect.Suspend(Handle);

    /// <summary><c>RE::ReferenceEffect::Update3D()</c></summary>
    public void Update3D() =>
        Bindings.ReferenceEffect.Update3D(Handle);

    /// <summary><c>RE::ReferenceEffect::UpdateParentCell(RE::NiAVObject*)</c></summary>
    public void UpdateParentCell(NiAVObject? root) =>
        Bindings.ReferenceEffect.UpdateParentCell(Handle, root?.Handle ?? 0);

    /// <summary><c>RE::ReferenceEffect::UpdatePosition()</c></summary>
    public void UpdatePosition() =>
        Bindings.ReferenceEffect.UpdatePosition(Handle);
}
