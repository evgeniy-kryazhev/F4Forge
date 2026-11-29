namespace F4Forge.Magic;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Geometry;
using F4Forge.Rendering;
using F4Forge.SaveGames;
using F4Forge.Strings;
using F4Forge.World;

/// <summary>Typed view of <c>RE::ActiveEffectReferenceEffectController</c>.</summary>
public sealed class ActiveEffectReferenceEffectController : CommonLibObject
{
    internal ActiveEffectReferenceEffectController(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ActiveEffectReferenceEffectController? FromHandle(nint address) => address == 0 ? null : new ActiveEffectReferenceEffectController(address);

    /// <summary>Views the same native address as its primary ReferenceEffectController base subobject.</summary>
    public ReferenceEffectController AsReferenceEffectController() => ShareLifetime(new ReferenceEffectController(Handle));

    /// <summary><c>RE::ActiveEffectReferenceEffectController::EffectShouldFaceTarget()</c></summary>
    public bool EffectShouldFaceTarget() =>
        Bindings.ActiveEffectReferenceEffectController.EffectShouldFaceTarget(Handle);

    /// <summary><c>RE::ActiveEffectReferenceEffectController::GetAllowNo3D()</c></summary>
    public bool GetAllowNo3D() =>
        Bindings.ActiveEffectReferenceEffectController.GetAllowNo3D(Handle);

    /// <summary><c>RE::ActiveEffectReferenceEffectController::GetEffectPersists()</c></summary>
    public bool GetEffectPersists() =>
        Bindings.ActiveEffectReferenceEffectController.GetEffectPersists(Handle);

    /// <summary><c>RE::ActiveEffectReferenceEffectController::GetElapsedTime()</c></summary>
    public float GetElapsedTime() =>
        Bindings.ActiveEffectReferenceEffectController.GetElapsedTime(Handle);

    /// <summary><c>RE::ActiveEffectReferenceEffectController::GetFacingTarget()</c></summary>
    public TESObjectREFR? GetFacingTarget()
    {
        var result = Bindings.ActiveEffectReferenceEffectController.GetFacingTarget(Handle);
        return ShareLifetime(TESObjectREFR.FromHandle(result));
    }

    /// <summary><c>RE::ActiveEffectReferenceEffectController::GetGoryVisuals()</c></summary>
    public bool GetGoryVisuals() =>
        Bindings.ActiveEffectReferenceEffectController.GetGoryVisuals(Handle);

    /// <summary><c>RE::ActiveEffectReferenceEffectController::GetHitEffectArt()</c></summary>
    public BGSArtObject? GetHitEffectArt()
    {
        var result = Bindings.ActiveEffectReferenceEffectController.GetHitEffectArt(Handle);
        return ShareLifetime(BGSArtObject.FromHandle(result));
    }

    /// <summary><c>RE::ActiveEffectReferenceEffectController::GetHitEffectShader()</c></summary>
    public TESEffectShader? GetHitEffectShader()
    {
        var result = Bindings.ActiveEffectReferenceEffectController.GetHitEffectShader(Handle);
        return ShareLifetime(TESEffectShader.FromHandle(result));
    }

    /// <summary><c>RE::ActiveEffectReferenceEffectController::GetManagerHandlesSaveLoad()</c></summary>
    public bool GetManagerHandlesSaveLoad() =>
        Bindings.ActiveEffectReferenceEffectController.GetManagerHandlesSaveLoad(Handle);

    /// <summary><c>RE::ActiveEffectReferenceEffectController::GetNoInitialFlare()</c></summary>
    public bool GetNoInitialFlare() =>
        Bindings.ActiveEffectReferenceEffectController.GetNoInitialFlare(Handle);

    /// <summary><c>RE::ActiveEffectReferenceEffectController::GetScale()</c></summary>
    public float GetScale() =>
        Bindings.ActiveEffectReferenceEffectController.GetScale(Handle);

    /// <summary><c>RE::ActiveEffectReferenceEffectController::GetSourcePosition()</c></summary>
    public NiPoint3 GetSourcePosition()
    {
        var result = Bindings.ActiveEffectReferenceEffectController.GetSourcePosition(Handle);
        return ShareLifetime(new NiPoint3(result));
    }

    /// <summary><c>RE::ActiveEffectReferenceEffectController::GetTargetReference()</c></summary>
    public TESObjectREFR? GetTargetReference()
    {
        var result = Bindings.ActiveEffectReferenceEffectController.GetTargetReference(Handle);
        return ShareLifetime(TESObjectREFR.FromHandle(result));
    }

    /// <summary><c>RE::ActiveEffectReferenceEffectController::GetUseSourcePosition()</c></summary>
    public bool GetUseSourcePosition() =>
        Bindings.ActiveEffectReferenceEffectController.GetUseSourcePosition(Handle);

    /// <summary><c>RE::ActiveEffectReferenceEffectController::GetWindPoint()</c></summary>
    public NiPoint3 GetWindPoint()
    {
        var result = Bindings.ActiveEffectReferenceEffectController.GetWindPoint(Handle);
        return ShareLifetime(new NiPoint3(result));
    }

    /// <summary><c>RE::ActiveEffectReferenceEffectController::HandleEvent(const RE::detail::BSFixedString&lt;char, false&gt; &amp;)</c></summary>
    public void HandleEvent(DetailBSFixedStringOfCharAndFalse @event)
    {
        ArgumentNullException.ThrowIfNull(@event);

        Bindings.ActiveEffectReferenceEffectController.HandleEvent(Handle, @event.Handle);
    }

    /// <summary><c>RE::ActiveEffectReferenceEffectController::LoadGame(RE::BGSLoadGameBuffer*)</c></summary>
    public void LoadGame(BGSLoadGameBuffer? buf) =>
        Bindings.ActiveEffectReferenceEffectController.LoadGame(Handle, buf?.Handle ?? 0);

    /// <summary><c>RE::ActiveEffectReferenceEffectController::RemoveHitEffect(RE::ReferenceEffect*)</c></summary>
    public void RemoveHitEffect(ReferenceEffect? refEffect) =>
        Bindings.ActiveEffectReferenceEffectController.RemoveHitEffect(Handle, refEffect?.Handle ?? 0);

    /// <summary><c>RE::ActiveEffectReferenceEffectController::SaveGame(RE::BGSSaveGameBuffer*)</c></summary>
    public void SaveGame(BGSSaveGameBuffer? buf) =>
        Bindings.ActiveEffectReferenceEffectController.SaveGame(Handle, buf?.Handle ?? 0);

    /// <summary><c>RE::ActiveEffectReferenceEffectController::SetWindPoint(const RE::NiPoint3&amp;)</c></summary>
    public void SetWindPoint(NiPoint3 point)
    {
        ArgumentNullException.ThrowIfNull(point);

        Bindings.ActiveEffectReferenceEffectController.SetWindPoint(Handle, point.Handle);
    }

    /// <summary><c>RE::ActiveEffectReferenceEffectController::SwitchAttachedRoot(RE::NiNode*, RE::NiNode*)</c></summary>
    public void SwitchAttachedRoot(NiNode? root, NiNode? attachRoot) =>
        Bindings.ActiveEffectReferenceEffectController.SwitchAttachedRoot(Handle, root?.Handle ?? 0, attachRoot?.Handle ?? 0);
}
