namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::NiCullingProcess</c>.</summary>
public sealed class NiCullingProcess : CommonLibObject
{
    internal NiCullingProcess(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static NiCullingProcess? FromHandle(nint address) => address == 0 ? null : new NiCullingProcess(address);

    /// <summary><c>RE::NiCullingProcess::AppendVirtual(RE::BSGeometry*)</c></summary>
    public void AppendVirtual(BSGeometry? visible) =>
        Bindings.NiCullingProcess.AppendVirtual(Handle, visible?.Handle ?? 0);

    /// <summary><c>RE::NiCullingProcess::GetRTTI() const</c></summary>
    public NiRTTI? GetRTTI()
    {
        var result = Bindings.NiCullingProcess.GetRTTI(Handle);
        return ShareLifetime(NiRTTI.FromHandle(result));
    }

    /// <summary><c>RE::NiCullingProcess::IsBhkNiCollisionObject()</c></summary>
    public nint IsBhkNiCollisionObject() =>
        Bindings.NiCullingProcess.IsBhkNiCollisionObject(Handle);

    /// <summary><c>RE::NiCullingProcess::IsDynamicTriShape()</c></summary>
    public nint IsDynamicTriShape() =>
        Bindings.NiCullingProcess.IsDynamicTriShape(Handle);

    /// <summary><c>RE::NiCullingProcess::IsFadeNode()</c></summary>
    public nint IsFadeNode() =>
        Bindings.NiCullingProcess.IsFadeNode(Handle);

    /// <summary><c>RE::NiCullingProcess::IsGeometry()</c></summary>
    public BSGeometry? IsGeometry()
    {
        var result = Bindings.NiCullingProcess.IsGeometry(Handle);
        return ShareLifetime(BSGeometry.FromHandle(result));
    }

    /// <summary><c>RE::NiCullingProcess::IsLight()</c></summary>
    public nint IsLight() =>
        Bindings.NiCullingProcess.IsLight(Handle);

    /// <summary><c>RE::NiCullingProcess::IsLinesGeom()</c></summary>
    public nint IsLinesGeom() =>
        Bindings.NiCullingProcess.IsLinesGeom(Handle);

    /// <summary><c>RE::NiCullingProcess::IsMultiBoundNode()</c></summary>
    public BSMultiBoundNode? IsMultiBoundNode()
    {
        var result = Bindings.NiCullingProcess.IsMultiBoundNode(Handle);
        return ShareLifetime(BSMultiBoundNode.FromHandle(result));
    }

    /// <summary><c>RE::NiCullingProcess::IsNiGeometry()</c></summary>
    public nint IsNiGeometry() =>
        Bindings.NiCullingProcess.IsNiGeometry(Handle);

    /// <summary><c>RE::NiCullingProcess::IsNiTriBasedGeom()</c></summary>
    public nint IsNiTriBasedGeom() =>
        Bindings.NiCullingProcess.IsNiTriBasedGeom(Handle);

    /// <summary><c>RE::NiCullingProcess::IsNiTriShape()</c></summary>
    public nint IsNiTriShape() =>
        Bindings.NiCullingProcess.IsNiTriShape(Handle);

    /// <summary><c>RE::NiCullingProcess::IsNode()</c></summary>
    public NiNode? IsNode()
    {
        var result = Bindings.NiCullingProcess.IsNodeOverloadac202115f221f19b(Handle);
        return ShareLifetime(NiNode.FromHandle(result));
    }

    /// <summary><c>RE::NiCullingProcess::IsNode() const</c></summary>
    public NiNode? IsNodeReadOnly()
    {
        var result = Bindings.NiCullingProcess.IsNodeOverloadc100d1576991e770(Handle);
        return ShareLifetime(NiNode.FromHandle(result));
    }

    /// <summary><c>RE::NiCullingProcess::IsParticleSystem()</c></summary>
    public nint IsParticleSystem() =>
        Bindings.NiCullingProcess.IsParticleSystem(Handle);

    /// <summary><c>RE::NiCullingProcess::IsParticlesGeom()</c></summary>
    public nint IsParticlesGeom() =>
        Bindings.NiCullingProcess.IsParticlesGeom(Handle);

    /// <summary><c>RE::NiCullingProcess::IsSegmentedTriShape()</c></summary>
    public nint IsSegmentedTriShape() =>
        Bindings.NiCullingProcess.IsSegmentedTriShape(Handle);

    /// <summary><c>RE::NiCullingProcess::IsSubIndexTriShape()</c></summary>
    public nint IsSubIndexTriShape() =>
        Bindings.NiCullingProcess.IsSubIndexTriShape(Handle);

    /// <summary><c>RE::NiCullingProcess::IsSwitchNode()</c></summary>
    public nint IsSwitchNode() =>
        Bindings.NiCullingProcess.IsSwitchNode(Handle);

    /// <summary><c>RE::NiCullingProcess::IsTriShape()</c></summary>
    public BSTriShape? IsTriShape()
    {
        var result = Bindings.NiCullingProcess.IsTriShape(Handle);
        return ShareLifetime(BSTriShape.FromHandle(result));
    }

    /// <summary><c>RE::NiCullingProcess::IsTriStrips()</c></summary>
    public nint IsTriStrips() =>
        Bindings.NiCullingProcess.IsTriStrips(Handle);

    /// <summary><c>RE::NiCullingProcess::Process(RE::NiAVObject*)</c></summary>
    public void Process(NiAVObject? @object) =>
        Bindings.NiCullingProcess.ProcessOverloadae117981ed10186a(Handle, @object?.Handle ?? 0);

    /// <summary><c>RE::NiCullingProcess::Process(const RE::NiCamera*, RE::NiAVObject*, RE::NiVisibleArray*)</c></summary>
    public void Process(NiCamera? camera, NiAVObject? scene, nint visibleSet) =>
        Bindings.NiCullingProcess.ProcessOverload224da9d1b0cad95b(Handle, camera?.Handle ?? 0, scene?.Handle ?? 0, visibleSet);

    /// <summary><c>RE::NiCullingProcess::SetFrustum(const RE::NiFrustum*)</c></summary>
    public void SetFrustum(nint frustum) =>
        Bindings.NiCullingProcess.SetFrustum(Handle, frustum);
}
