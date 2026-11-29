namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Geometry;
using F4Forge.SaveGames;
using F4Forge.Strings;
using F4Forge.World;

/// <summary>Typed view of <c>RE::ReferenceEffectController</c>.</summary>
public sealed class ReferenceEffectController : CommonLibObject
{
    internal ReferenceEffectController(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ReferenceEffectController? FromHandle(nint address) => address == 0 ? null : new ReferenceEffectController(address);

    /// <summary><c>RE::ReferenceEffectController::EffectAttachesToCamera()</c></summary>
    public bool EffectAttachesToCamera() =>
        Bindings.ReferenceEffectController.EffectAttachesToCamera(Handle);

    /// <summary><c>RE::ReferenceEffectController::EffectRotatesWithCamera()</c></summary>
    public bool EffectRotatesWithCamera() =>
        Bindings.ReferenceEffectController.EffectRotatesWithCamera(Handle);

    /// <summary><c>RE::ReferenceEffectController::EffectShouldFaceTarget()</c></summary>
    public bool EffectShouldFaceTarget() =>
        Bindings.ReferenceEffectController.EffectShouldFaceTarget(Handle);

    /// <summary><c>RE::ReferenceEffectController::GetAllowNo3D()</c></summary>
    public bool GetAllowNo3D() =>
        Bindings.ReferenceEffectController.GetAllowNo3D(Handle);

    /// <summary><c>RE::ReferenceEffectController::GetAllowTargetRoot()</c></summary>
    public bool GetAllowTargetRoot() =>
        Bindings.ReferenceEffectController.GetAllowTargetRoot(Handle);

    /// <summary><c>RE::ReferenceEffectController::GetAttachRoot()</c></summary>
    public NiAVObject? GetAttachRoot()
    {
        var result = Bindings.ReferenceEffectController.GetAttachRoot(Handle);
        return ShareLifetime(NiAVObject.FromHandle(result));
    }

    /// <summary><c>RE::ReferenceEffectController::GetClearWhenCellIsUnloaded()</c></summary>
    public bool GetClearWhenCellIsUnloaded() =>
        Bindings.ReferenceEffectController.GetClearWhenCellIsUnloaded(Handle);

    /// <summary><c>RE::ReferenceEffectController::GetDoParticles()</c></summary>
    public bool GetDoParticles() =>
        Bindings.ReferenceEffectController.GetDoParticles(Handle);

    /// <summary><c>RE::ReferenceEffectController::GetEffectPersists()</c></summary>
    public bool GetEffectPersists() =>
        Bindings.ReferenceEffectController.GetEffectPersists(Handle);

    /// <summary><c>RE::ReferenceEffectController::GetElapsedTime()</c></summary>
    public float GetElapsedTime() =>
        Bindings.ReferenceEffectController.GetElapsedTime(Handle);

    /// <summary><c>RE::ReferenceEffectController::GetFacingTarget()</c></summary>
    public TESObjectREFR? GetFacingTarget()
    {
        var result = Bindings.ReferenceEffectController.GetFacingTarget(Handle);
        return ShareLifetime(TESObjectREFR.FromHandle(result));
    }

    /// <summary><c>RE::ReferenceEffectController::GetGoryVisuals()</c></summary>
    public bool GetGoryVisuals() =>
        Bindings.ReferenceEffectController.GetGoryVisuals(Handle);

    /// <summary><c>RE::ReferenceEffectController::GetHitEffectArt()</c></summary>
    public BGSArtObject? GetHitEffectArt()
    {
        var result = Bindings.ReferenceEffectController.GetHitEffectArt(Handle);
        return ShareLifetime(BGSArtObject.FromHandle(result));
    }

    /// <summary><c>RE::ReferenceEffectController::GetHitEffectShader()</c></summary>
    public TESEffectShader? GetHitEffectShader()
    {
        var result = Bindings.ReferenceEffectController.GetHitEffectShader(Handle);
        return ShareLifetime(TESEffectShader.FromHandle(result));
    }

    /// <summary><c>RE::ReferenceEffectController::GetIsRootActor()</c></summary>
    public bool GetIsRootActor() =>
        Bindings.ReferenceEffectController.GetIsRootActor(Handle);

    /// <summary><c>RE::ReferenceEffectController::GetManagerHandlesSaveLoad()</c></summary>
    public bool GetManagerHandlesSaveLoad() =>
        Bindings.ReferenceEffectController.GetManagerHandlesSaveLoad(Handle);

    /// <summary><c>RE::ReferenceEffectController::GetNoInitialFlare()</c></summary>
    public bool GetNoInitialFlare() =>
        Bindings.ReferenceEffectController.GetNoInitialFlare(Handle);

    /// <summary><c>RE::ReferenceEffectController::GetParticleAttachExtent()</c></summary>
    public float GetParticleAttachExtent() =>
        Bindings.ReferenceEffectController.GetParticleAttachExtent(Handle);

    /// <summary><c>RE::ReferenceEffectController::GetParticlesUseLocalSpace()</c></summary>
    public bool GetParticlesUseLocalSpace() =>
        Bindings.ReferenceEffectController.GetParticlesUseLocalSpace(Handle);

    /// <summary><c>RE::ReferenceEffectController::GetScale()</c></summary>
    public float GetScale() =>
        Bindings.ReferenceEffectController.GetScale(Handle);

    /// <summary><c>RE::ReferenceEffectController::GetShaderUseParentCell()</c></summary>
    public bool GetShaderUseParentCell() =>
        Bindings.ReferenceEffectController.GetShaderUseParentCell(Handle);

    /// <summary><c>RE::ReferenceEffectController::GetSourcePosition()</c></summary>
    public NiPoint3 GetSourcePosition()
    {
        var result = Bindings.ReferenceEffectController.GetSourcePosition(Handle);
        return ShareLifetime(new NiPoint3(result));
    }

    /// <summary><c>RE::ReferenceEffectController::GetTargetReference()</c></summary>
    public TESObjectREFR? GetTargetReference()
    {
        var result = Bindings.ReferenceEffectController.GetTargetReference(Handle);
        return ShareLifetime(TESObjectREFR.FromHandle(result));
    }

    /// <summary><c>RE::ReferenceEffectController::GetUseParticleAttachExtent()</c></summary>
    public bool GetUseParticleAttachExtent() =>
        Bindings.ReferenceEffectController.GetUseParticleAttachExtent(Handle);

    /// <summary><c>RE::ReferenceEffectController::GetUseRootWorldRotate()</c></summary>
    public bool GetUseRootWorldRotate() =>
        Bindings.ReferenceEffectController.GetUseRootWorldRotate(Handle);

    /// <summary><c>RE::ReferenceEffectController::GetUseSourcePosition()</c></summary>
    public bool GetUseSourcePosition() =>
        Bindings.ReferenceEffectController.GetUseSourcePosition(Handle);

    /// <summary><c>RE::ReferenceEffectController::GetWindPoint()</c></summary>
    public NiPoint3 GetWindPoint()
    {
        var result = Bindings.ReferenceEffectController.GetWindPoint(Handle);
        return ShareLifetime(new NiPoint3(result));
    }

    /// <summary><c>RE::ReferenceEffectController::HandleEvent(const RE::detail::BSFixedString&lt;char, false&gt; &amp;)</c></summary>
    public void HandleEvent(DetailBSFixedStringOfCharAndFalse @event)
    {
        ArgumentNullException.ThrowIfNull(@event);

        Bindings.ReferenceEffectController.HandleEvent(Handle, @event.Handle);
    }

    /// <summary><c>RE::ReferenceEffectController::IsReadyForAttach()</c></summary>
    public bool IsReadyForAttach() =>
        Bindings.ReferenceEffectController.IsReadyForAttach(Handle);

    /// <summary><c>RE::ReferenceEffectController::LoadGame(RE::BGSLoadGameBuffer*)</c></summary>
    public void LoadGame(BGSLoadGameBuffer? buf) =>
        Bindings.ReferenceEffectController.LoadGame(Handle, buf?.Handle ?? 0);

    /// <summary><c>RE::ReferenceEffectController::RemoveHitEffect(RE::ReferenceEffect*)</c></summary>
    public void RemoveHitEffect(ReferenceEffect? refEffect) =>
        Bindings.ReferenceEffectController.RemoveHitEffect(Handle, refEffect?.Handle ?? 0);

    /// <summary><c>RE::ReferenceEffectController::SaveGame(RE::BGSSaveGameBuffer*)</c></summary>
    public void SaveGame(BGSSaveGameBuffer? buf) =>
        Bindings.ReferenceEffectController.SaveGame(Handle, buf?.Handle ?? 0);

    /// <summary><c>RE::ReferenceEffectController::SetWindPoint(const RE::NiPoint3&amp;)</c></summary>
    public void SetWindPoint(NiPoint3 point)
    {
        ArgumentNullException.ThrowIfNull(point);

        Bindings.ReferenceEffectController.SetWindPoint(Handle, point.Handle);
    }

    /// <summary><c>RE::ReferenceEffectController::SwitchAttachedRoot(RE::NiNode*, RE::NiNode*)</c></summary>
    public void SwitchAttachedRoot(NiNode? root, NiNode? attachRoot) =>
        Bindings.ReferenceEffectController.SwitchAttachedRoot(Handle, root?.Handle ?? 0, attachRoot?.Handle ?? 0);
}
