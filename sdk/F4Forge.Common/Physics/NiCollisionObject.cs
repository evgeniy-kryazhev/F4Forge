namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Rendering;

/// <summary>Typed view of <c>RE::NiCollisionObject</c>.</summary>
public sealed class NiCollisionObject : CommonLibObject
{
    internal NiCollisionObject(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static NiCollisionObject? FromHandle(nint address) => address == 0 ? null : new NiCollisionObject(address);

    /// <summary>Views the same native address as its primary NiObject base subobject.</summary>
    public NiObject AsNiObject() => ShareLifetime(new NiObject(Handle));

    /// <summary>Views the same native address as its primary NiRefObject base subobject.</summary>
    public NiRefObject AsNiRefObject() => ShareLifetime(new NiRefObject(Handle));

    /// <summary><c>RE::NiCollisionObject::Convert(unsigned int, void *)</c></summary>
    public void Convert(uint version, nint data) =>
        Bindings.NiCollisionObject.Convert(Handle, version, data);

    /// <summary><c>RE::NiCollisionObject::GetSceneGraphObject() const</c></summary>
    public NiAVObject? GetSceneGraphObject()
    {
        var result = Bindings.NiCollisionObject.GetSceneGraphObject(Handle);
        return ShareLifetime(NiAVObject.FromHandle(result));
    }

    /// <summary><c>RE::NiCollisionObject::Initialize(void *)</c></summary>
    public void Initialize(nint data) =>
        Bindings.NiCollisionObject.Initialize(Handle, data);

    /// <summary><c>RE::NiCollisionObject::SetSceneGraphObject(RE::NiAVObject*)</c></summary>
    public void SetSceneGraphObject(NiAVObject? sceneObject) =>
        Bindings.NiCollisionObject.SetSceneGraphObject(Handle, sceneObject?.Handle ?? 0);

    /// <summary><c>RE::NiCollisionObject::UpdateWorldData(RE::NiUpdateData&amp;)</c></summary>
    public void UpdateWorldData(nint updateData) =>
        Bindings.NiCollisionObject.UpdateWorldData(Handle, updateData);
}
