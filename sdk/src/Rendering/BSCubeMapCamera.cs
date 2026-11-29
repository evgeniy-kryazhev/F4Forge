namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSCubeMapCamera</c>.</summary>
public sealed class BSCubeMapCamera : CommonLibObject
{
    internal BSCubeMapCamera(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSCubeMapCamera? FromHandle(nint address) => address == 0 ? null : new BSCubeMapCamera(address);

    /// <summary>Views the same native address as its primary NiCamera base subobject.</summary>
    public NiCamera AsNiCamera() => ShareLifetime(new NiCamera(Handle));

    /// <summary>Views the same native address as its primary NiAVObject base subobject.</summary>
    public NiAVObject AsNiAVObject() => ShareLifetime(new NiAVObject(Handle));

    /// <summary>Views the same native address as its primary NiObjectNET base subobject.</summary>
    public NiObjectNET AsNiObjectNET() => ShareLifetime(new NiObjectNET(Handle));

    /// <summary>Views the same native address as its primary NiObject base subobject.</summary>
    public NiObject AsNiObject() => ShareLifetime(new NiObject(Handle));

    /// <summary>Views the same native address as its primary NiRefObject base subobject.</summary>
    public NiRefObject AsNiRefObject() => ShareLifetime(new NiRefObject(Handle));

    /// <summary><c>RE::BSCubeMapCamera::Click(RE::BSCubeMapCamera::FaceEnableFlags, bool, bool, bool)</c></summary>
    public void Click(int faceEnableFlags, bool silhouette, bool clearScene, bool LODOnly) =>
        Bindings.BSCubeMapCamera.Click(Handle, faceEnableFlags, silhouette, clearScene, LODOnly);
}
