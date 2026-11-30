namespace F4Forge.Rendering;

using F4Forge.Animation;
using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Physics;

/// <summary>Typed view of <c>RE::NiObject</c>.</summary>
public sealed class NiObject : CommonLibObject
{
    internal NiObject(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static NiObject? FromHandle(nint address) => address == 0 ? null : new NiObject(address);

    /// <summary>Views the same native address as its primary NiRefObject base subobject.</summary>
    public NiRefObject AsNiRefObject() => ShareLifetime(new NiRefObject(Handle));

    /// <summary><c>RE::NiObject::CreateClone(RE::NiCloningProcess&amp;)</c></summary>
    public NiObject? CreateClone(nint cloneData)
    {
        var result = Bindings.NiObject.CreateClone(Handle, cloneData);
        return ShareLifetime(NiObject.FromHandle(result));
    }

    /// <summary><c>RE::NiObject::GetBlockAllocationSize() const</c></summary>
    public uint GetBlockAllocationSize() =>
        Bindings.NiObject.GetBlockAllocationSize(Handle);

    /// <summary><c>RE::NiObject::GetGroup() const</c></summary>
    public nint GetGroup() =>
        Bindings.NiObject.GetGroup(Handle);

    /// <summary><c>RE::NiObject::GetRTTI() const</c></summary>
    public NiRTTI? GetRTTI()
    {
        var result = Bindings.NiObject.GetRTTI(Handle);
        return ShareLifetime(NiRTTI.FromHandle(result));
    }

    /// <summary><c>RE::NiObject::GetStreamableRTTI()</c></summary>
    public NiRTTI? GetStreamableRTTI()
    {
        var result = Bindings.NiObject.GetStreamableRTTI(Handle);
        return ShareLifetime(NiRTTI.FromHandle(result));
    }

    /// <summary><c>RE::NiObject::IsBhkBlendCollisionObject()</c></summary>
    public nint IsBhkBlendCollisionObject() =>
        Bindings.NiObject.IsBhkBlendCollisionObject(Handle);

    /// <summary><c>RE::NiObject::IsBhkLimitedHingeConstraint()</c></summary>
    public nint IsBhkLimitedHingeConstraint() =>
        Bindings.NiObject.IsBhkLimitedHingeConstraint(Handle);

    /// <summary><c>RE::NiObject::IsBhkNiCollisionObject()</c></summary>
    public nint IsBhkNiCollisionObject() =>
        Bindings.NiObject.IsBhkNiCollisionObject(Handle);

    /// <summary><c>RE::NiObject::IsBhkRigidBody()</c></summary>
    public nint IsBhkRigidBody() =>
        Bindings.NiObject.IsBhkRigidBody(Handle);

    /// <summary><c>RE::NiObject::IsDynamicTriShape()</c></summary>
    public nint IsDynamicTriShape() =>
        Bindings.NiObject.IsDynamicTriShape(Handle);

    /// <summary><c>RE::NiObject::IsEqual(RE::NiObject*)</c></summary>
    public bool IsEqual(NiObject? @object) =>
        Bindings.NiObject.IsEqual(Handle, @object?.Handle ?? 0);

    /// <summary><c>RE::NiObject::IsFadeNode()</c></summary>
    public nint IsFadeNode() =>
        Bindings.NiObject.IsFadeNode(Handle);

    /// <summary><c>RE::NiObject::IsGeometry()</c></summary>
    public BSGeometry? IsGeometry()
    {
        var result = Bindings.NiObject.IsGeometry(Handle);
        return ShareLifetime(BSGeometry.FromHandle(result));
    }

    /// <summary><c>RE::NiObject::IsLight()</c></summary>
    public nint IsLight() =>
        Bindings.NiObject.IsLight(Handle);

    /// <summary><c>RE::NiObject::IsLinesGeom()</c></summary>
    public nint IsLinesGeom() =>
        Bindings.NiObject.IsLinesGeom(Handle);

    /// <summary><c>RE::NiObject::IsMultiBoundNode()</c></summary>
    public BSMultiBoundNode? IsMultiBoundNode()
    {
        var result = Bindings.NiObject.IsMultiBoundNode(Handle);
        return ShareLifetime(BSMultiBoundNode.FromHandle(result));
    }

    /// <summary><c>RE::NiObject::IsNiControllerManager()</c></summary>
    public NiControllerManager? IsNiControllerManager()
    {
        var result = Bindings.NiObject.IsNiControllerManager(Handle);
        return ShareLifetime(NiControllerManager.FromHandle(result));
    }

    /// <summary><c>RE::NiObject::IsNiGeometry()</c></summary>
    public nint IsNiGeometry() =>
        Bindings.NiObject.IsNiGeometry(Handle);

    /// <summary><c>RE::NiObject::IsNiTriBasedGeom()</c></summary>
    public nint IsNiTriBasedGeom() =>
        Bindings.NiObject.IsNiTriBasedGeom(Handle);

    /// <summary><c>RE::NiObject::IsNiTriShape()</c></summary>
    public nint IsNiTriShape() =>
        Bindings.NiObject.IsNiTriShape(Handle);

    /// <summary><c>RE::NiObject::IsNode()</c></summary>
    public NiNode? IsNode()
    {
        var result = Bindings.NiObject.IsNodeOverload4bdfb6589f93f679(Handle);
        return ShareLifetime(NiNode.FromHandle(result));
    }

    /// <summary><c>RE::NiObject::IsNode() const</c></summary>
    public NiNode? IsNodeReadOnly()
    {
        var result = Bindings.NiObject.IsNodeOverloadad0602cf6b1b5876(Handle);
        return ShareLifetime(NiNode.FromHandle(result));
    }

    /// <summary><c>RE::NiObject::IsParticleSystem()</c></summary>
    public nint IsParticleSystem() =>
        Bindings.NiObject.IsParticleSystem(Handle);

    /// <summary><c>RE::NiObject::IsParticlesGeom()</c></summary>
    public nint IsParticlesGeom() =>
        Bindings.NiObject.IsParticlesGeom(Handle);

    /// <summary><c>RE::NiObject::IsSegmentedTriShape()</c></summary>
    public nint IsSegmentedTriShape() =>
        Bindings.NiObject.IsSegmentedTriShape(Handle);

    /// <summary><c>RE::NiObject::IsSubIndexTriShape()</c></summary>
    public nint IsSubIndexTriShape() =>
        Bindings.NiObject.IsSubIndexTriShape(Handle);

    /// <summary><c>RE::NiObject::IsSwitchNode()</c></summary>
    public nint IsSwitchNode() =>
        Bindings.NiObject.IsSwitchNode(Handle);

    /// <summary><c>RE::NiObject::IsTriShape()</c></summary>
    public BSTriShape? IsTriShape()
    {
        var result = Bindings.NiObject.IsTriShape(Handle);
        return ShareLifetime(BSTriShape.FromHandle(result));
    }

    /// <summary><c>RE::NiObject::IsTriStrips()</c></summary>
    public nint IsTriStrips() =>
        Bindings.NiObject.IsTriStrips(Handle);

    /// <summary><c>RE::NiObject::IsbhkNPCollisionObject()</c></summary>
    public BhkNPCollisionObject? IsbhkNPCollisionObject()
    {
        var result = Bindings.NiObject.IsbhkNPCollisionObject(Handle);
        return ShareLifetime(BhkNPCollisionObject.FromHandle(result));
    }

    /// <summary><c>RE::NiObject::LinkObject(RE::NiStream&amp;)</c></summary>
    public void LinkObject(NiStream stream)
    {
        ArgumentNullException.ThrowIfNull(stream);

        Bindings.NiObject.LinkObject(Handle, stream.Handle);
    }

    /// <summary><c>RE::NiObject::LoadBinary(RE::NiStream&amp;)</c></summary>
    public void LoadBinary(NiStream stream)
    {
        ArgumentNullException.ThrowIfNull(stream);

        Bindings.NiObject.LoadBinary(Handle, stream.Handle);
    }

    /// <summary><c>RE::NiObject::NiObject()</c></summary>
    public static OwnedValue<NiObject> Create()
    {
        var result = Bindings.NiObject.Create();
        return OwnedValue<NiObject>.Create(result, static address => new NiObject(address));
    }

    /// <summary><c>RE::NiObject::PostLinkObject(RE::NiStream&amp;)</c></summary>
    public void PostLinkObject(NiStream stream)
    {
        ArgumentNullException.ThrowIfNull(stream);

        Bindings.NiObject.PostLinkObject(Handle, stream.Handle);
    }

    /// <summary><c>RE::NiObject::ProcessClone(RE::NiCloningProcess&amp;)</c></summary>
    public void ProcessClone(nint cloning) =>
        Bindings.NiObject.ProcessClone(Handle, cloning);

    /// <summary><c>RE::NiObject::RegisterStreamables(RE::NiStream&amp;)</c></summary>
    public bool RegisterStreamables(NiStream stream)
    {
        ArgumentNullException.ThrowIfNull(stream);

        return Bindings.NiObject.RegisterStreamables(Handle, stream.Handle);
    }

    /// <summary><c>RE::NiObject::SaveBinary(RE::NiStream&amp;)</c></summary>
    public void SaveBinary(NiStream stream)
    {
        ArgumentNullException.ThrowIfNull(stream);

        Bindings.NiObject.SaveBinary(Handle, stream.Handle);
    }

    /// <summary><c>RE::NiObject::SetGroup(RE::NiObjectGroup*)</c></summary>
    public void SetGroup(nint arg0) =>
        Bindings.NiObject.SetGroup(Handle, arg0);

    /// <summary><c>RE::NiObject::StreamCanSkip()</c></summary>
    public bool StreamCanSkip() =>
        Bindings.NiObject.StreamCanSkip(Handle);

    /// <summary><c>RE::NiObject::operator delete(void *)</c></summary>
    public static void OperatorDelete(nint ptr) =>
        Bindings.NiObject.OperatorDeleteOverload9d5593743420c458(ptr);

    /// <summary><c>RE::NiObject::operator delete(void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteOverload17537657a9db4105(nint ptr, ulong arg1) =>
        Bindings.NiObject.OperatorDeleteOverload9a86d73f3c8c9807(ptr, arg1);

    /// <summary><c>RE::NiObject::operator delete(void *, unsigned long long)</c></summary>
    public static void OperatorDeleteOverloadd03fa37b2c39c2ff(nint ptr, ulong arg1) =>
        Bindings.NiObject.OperatorDeleteOverloada770daf8d3916721(ptr, arg1);

    /// <summary><c>RE::NiObject::operator delete(void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDelete(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.NiObject.OperatorDeleteOverloadc066b9420f2e110e(ptr, arg1, arg2);

    /// <summary><c>RE::NiObject::operator delete(void *, void *)</c></summary>
    public static void OperatorDelete(nint arg0, nint arg1) =>
        Bindings.NiObject.OperatorDeleteOverload291f1e70a42f7742(arg0, arg1);

    /// <summary><c>RE::NiObject::operator delete[](void *)</c></summary>
    public static void OperatorDeleteArrayOverload75e89a7b0bf9806(nint ptr) =>
        Bindings.NiObject.OperatorDeleteArrayOverload51c615839f6a6a18(ptr);

    /// <summary><c>RE::NiObject::operator delete[](void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteArrayOverload3ab823f43a051545(nint ptr, ulong arg1) =>
        Bindings.NiObject.OperatorDeleteArrayOverload3ca230d655dab8c7(ptr, arg1);

    /// <summary><c>RE::NiObject::operator delete[](void *, unsigned long long)</c></summary>
    public static void OperatorDeleteArrayOverload93a1d8cf0886693f(nint ptr, ulong arg1) =>
        Bindings.NiObject.OperatorDeleteArrayOverload7a1e8e4acfb6dbe1(ptr, arg1);

    /// <summary><c>RE::NiObject::operator delete[](void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteArray(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.NiObject.OperatorDeleteArrayOverloade65348bf84fae0ce(ptr, arg1, arg2);

    /// <summary><c>RE::NiObject::operator delete[](void *, void *)</c></summary>
    public static void OperatorDeleteArray(nint arg0, nint arg1) =>
        Bindings.NiObject.OperatorDeleteArrayOverloada8655c398918ca82(arg0, arg1);

    /// <summary><c>RE::NiObject::operator new(unsigned long long)</c></summary>
    public static nint OperatorNew(ulong count) =>
        Bindings.NiObject.OperatorNewOverload37095ea15640b156(count);

    /// <summary><c>RE::NiObject::operator new(unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNew(ulong count, ulong alignment) =>
        Bindings.NiObject.OperatorNewOverload5116d76c5ceb0895(count, alignment);

    /// <summary><c>RE::NiObject::operator new(unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.NiObject.OperatorNewOverloadc32ccff2a5ccd061(arg0, arg1, ptr);

    /// <summary><c>RE::NiObject::operator new(unsigned long long, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, nint ptr) =>
        Bindings.NiObject.OperatorNewOverload7f73c4eac3a222f8(arg0, ptr);

    /// <summary><c>RE::NiObject::operator new[](unsigned long long)</c></summary>
    public static nint OperatorNewArray(ulong count) =>
        Bindings.NiObject.OperatorNewArrayOverload7702131c4ba85ab2(count);

    /// <summary><c>RE::NiObject::operator new[](unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNewArray(ulong count, ulong alignment) =>
        Bindings.NiObject.OperatorNewArrayOverloadbeeeade196197209(count, alignment);

    /// <summary><c>RE::NiObject::operator new[](unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.NiObject.OperatorNewArrayOverload7fb2761a0952c9cd(arg0, arg1, ptr);

    /// <summary><c>RE::NiObject::operator new[](unsigned long long, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, nint ptr) =>
        Bindings.NiObject.OperatorNewArrayOverloade23a51ae8613f3cc(arg0, ptr);
}
