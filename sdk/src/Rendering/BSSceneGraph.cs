namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSSceneGraph</c>.</summary>
public sealed class BSSceneGraph : CommonLibObject
{
    internal BSSceneGraph(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSSceneGraph? FromHandle(nint address) => address == 0 ? null : new BSSceneGraph(address);

    /// <summary>Views the same native address as its primary NiNode base subobject.</summary>
    public NiNode AsNiNode() => ShareLifetime(new NiNode(Handle));

    /// <summary>Views the same native address as its primary NiAVObject base subobject.</summary>
    public NiAVObject AsNiAVObject() => ShareLifetime(new NiAVObject(Handle));

    /// <summary>Views the same native address as its primary NiObjectNET base subobject.</summary>
    public NiObjectNET AsNiObjectNET() => ShareLifetime(new NiObjectNET(Handle));

    /// <summary>Views the same native address as its primary NiObject base subobject.</summary>
    public NiObject AsNiObject() => ShareLifetime(new NiObject(Handle));

    /// <summary>Views the same native address as its primary NiRefObject base subobject.</summary>
    public NiRefObject AsNiRefObject() => ShareLifetime(new NiRefObject(Handle));

    /// <summary><c>RE::BSSceneGraph::GetFarDistance()</c></summary>
    public float GetFarDistance() =>
        Bindings.BSSceneGraph.GetFarDistance(Handle);

    /// <summary><c>RE::BSSceneGraph::GetNearDistance()</c></summary>
    public float GetNearDistance() =>
        Bindings.BSSceneGraph.GetNearDistance(Handle);

    /// <summary><c>RE::BSSceneGraph::SetViewDistanceBasedOnFrameRate(float)</c></summary>
    public void SetViewDistanceBasedOnFrameRate(float time) =>
        Bindings.BSSceneGraph.SetViewDistanceBasedOnFrameRate(Handle, time);
}
