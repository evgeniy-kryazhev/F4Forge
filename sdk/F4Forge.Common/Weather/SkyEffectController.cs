namespace F4Forge.Weather;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Rendering;
using F4Forge.World;

/// <summary>Typed view of <c>RE::SkyEffectController</c>.</summary>
public sealed class SkyEffectController : CommonLibObject
{
    internal SkyEffectController(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static SkyEffectController? FromHandle(nint address) => address == 0 ? null : new SkyEffectController(address);

    /// <summary>Views the same native address as its primary ReferenceEffectController base subobject.</summary>
    public ReferenceEffectController AsReferenceEffectController() => ShareLifetime(new ReferenceEffectController(Handle));

    /// <summary><c>RE::SkyEffectController::EffectAttachesToCamera()</c></summary>
    public bool EffectAttachesToCamera() =>
        Bindings.SkyEffectController.EffectAttachesToCamera(Handle);

    /// <summary><c>RE::SkyEffectController::EffectRotatesWithCamera()</c></summary>
    public bool EffectRotatesWithCamera() =>
        Bindings.SkyEffectController.EffectRotatesWithCamera(Handle);

    /// <summary><c>RE::SkyEffectController::GetAttachRoot()</c></summary>
    public NiAVObject? GetAttachRoot()
    {
        var result = Bindings.SkyEffectController.GetAttachRoot(Handle);
        return ShareLifetime(NiAVObject.FromHandle(result));
    }

    /// <summary><c>RE::SkyEffectController::GetHitEffectArt()</c></summary>
    public BGSArtObject? GetHitEffectArt()
    {
        var result = Bindings.SkyEffectController.GetHitEffectArt(Handle);
        return ShareLifetime(BGSArtObject.FromHandle(result));
    }

    /// <summary><c>RE::SkyEffectController::GetHitEffectShader()</c></summary>
    public TESEffectShader? GetHitEffectShader()
    {
        var result = Bindings.SkyEffectController.GetHitEffectShader(Handle);
        return ShareLifetime(TESEffectShader.FromHandle(result));
    }

    /// <summary><c>RE::SkyEffectController::GetManagerHandlesSaveLoad()</c></summary>
    public bool GetManagerHandlesSaveLoad() =>
        Bindings.SkyEffectController.GetManagerHandlesSaveLoad(Handle);

    /// <summary><c>RE::SkyEffectController::GetTargetReference()</c></summary>
    public TESObjectREFR? GetTargetReference()
    {
        var result = Bindings.SkyEffectController.GetTargetReference(Handle);
        return ShareLifetime(TESObjectREFR.FromHandle(result));
    }

    /// <summary><c>RE::SkyEffectController::RemoveHitEffect(RE::ReferenceEffect*)</c></summary>
    public void RemoveHitEffect(ReferenceEffect? refEffect) =>
        Bindings.SkyEffectController.RemoveHitEffect(Handle, refEffect?.Handle ?? 0);
}
