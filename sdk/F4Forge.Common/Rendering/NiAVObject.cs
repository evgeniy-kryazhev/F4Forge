namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Geometry;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::NiAVObject</c>.</summary>
public sealed class NiAVObject : CommonLibObject
{
    internal NiAVObject(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static NiAVObject? FromHandle(nint address) => address == 0 ? null : new NiAVObject(address);

    /// <summary>Views the same native address as its primary NiObjectNET base subobject.</summary>
    public NiObjectNET AsNiObjectNET() => ShareLifetime(new NiObjectNET(Handle));

    /// <summary>Views the same native address as its primary NiObject base subobject.</summary>
    public NiObject AsNiObject() => ShareLifetime(new NiObject(Handle));

    /// <summary>Views the same native address as its primary NiRefObject base subobject.</summary>
    public NiRefObject AsNiRefObject() => ShareLifetime(new NiRefObject(Handle));

    /// <summary><c>RE::NiAVObject::AttachProperty(RE::NiAlphaProperty*)</c></summary>
    public void AttachProperty(NiAlphaProperty? prop) =>
        Bindings.NiAVObject.AttachProperty(Handle, prop?.Handle ?? 0);

    /// <summary><c>RE::NiAVObject::CullGeometry(bool)</c></summary>
    public void CullGeometry(bool cull) =>
        Bindings.NiAVObject.CullGeometry(Handle, cull);

    /// <summary><c>RE::NiAVObject::CullNode(bool)</c></summary>
    public void CullNode(bool cull) =>
        Bindings.NiAVObject.CullNode(Handle, cull);

    /// <summary><c>RE::NiAVObject::GetAppCulled() const</c></summary>
    public bool GetAppCulled() =>
        Bindings.NiAVObject.GetAppCulled(Handle);

    /// <summary><c>RE::NiAVObject::GetCollisionObject() const</c></summary>
    public NativeValue GetCollisionObject() =>
        Bindings.NiAVObject.GetCollisionObject(Handle);

    /// <summary><c>RE::NiAVObject::GetFlags() const</c></summary>
    public ulong GetFlags() =>
        Bindings.NiAVObject.GetFlags(Handle);

    /// <summary><c>RE::NiAVObject::GetLocalRotate() const</c></summary>
    public NiMatrix3 GetLocalRotate()
    {
        var result = Bindings.NiAVObject.GetLocalRotate(Handle);
        return ShareLifetime(new NiMatrix3(result));
    }

    /// <summary><c>RE::NiAVObject::GetLocalScale() const</c></summary>
    public float GetLocalScale() =>
        Bindings.NiAVObject.GetLocalScale(Handle);

    /// <summary><c>RE::NiAVObject::GetLocalTransform() const</c></summary>
    public NiTransform GetLocalTransform()
    {
        var result = Bindings.NiAVObject.GetLocalTransform(Handle);
        return ShareLifetime(new NiTransform(result));
    }

    /// <summary><c>RE::NiAVObject::GetLocalTranslate() const</c></summary>
    public NiPoint3 GetLocalTranslate()
    {
        var result = Bindings.NiAVObject.GetLocalTranslate(Handle);
        return ShareLifetime(new NiPoint3(result));
    }

    /// <summary><c>RE::NiAVObject::GetObjectByName(const RE::detail::BSFixedString&lt;char, false&gt; &amp;)</c></summary>
    public NiAVObject? GetObjectByName(DetailBSFixedStringOfCharAndFalse name)
    {
        ArgumentNullException.ThrowIfNull(name);

        var result = Bindings.NiAVObject.GetObjectByName(Handle, name.Handle);
        return ShareLifetime(NiAVObject.FromHandle(result));
    }

    /// <summary><c>RE::NiAVObject::GetWorldRotate() const</c></summary>
    public NiMatrix3 GetWorldRotate()
    {
        var result = Bindings.NiAVObject.GetWorldRotate(Handle);
        return ShareLifetime(new NiMatrix3(result));
    }

    /// <summary><c>RE::NiAVObject::GetWorldScale() const</c></summary>
    public float GetWorldScale() =>
        Bindings.NiAVObject.GetWorldScale(Handle);

    /// <summary><c>RE::NiAVObject::GetWorldTransform() const</c></summary>
    public NiTransform GetWorldTransform()
    {
        var result = Bindings.NiAVObject.GetWorldTransform(Handle);
        return ShareLifetime(new NiTransform(result));
    }

    /// <summary><c>RE::NiAVObject::GetWorldTranslate() const</c></summary>
    public NiPoint3 GetWorldTranslate()
    {
        var result = Bindings.NiAVObject.GetWorldTranslate(Handle);
        return ShareLifetime(new NiPoint3(result));
    }

    /// <summary><c>RE::NiAVObject::OnVisible(RE::NiCullingProcess&amp;)</c></summary>
    public void OnVisible(NiCullingProcess culler)
    {
        ArgumentNullException.ThrowIfNull(culler);

        Bindings.NiAVObject.OnVisible(Handle, culler.Handle);
    }

    /// <summary><c>RE::NiAVObject::PerformOp(RE::PerformOpFunc&amp;)</c></summary>
    public void PerformOp(nint operation) =>
        Bindings.NiAVObject.PerformOp(Handle, operation);

    /// <summary><c>RE::NiAVObject::PostAttachUpdate()</c></summary>
    public void PostAttachUpdate() =>
        Bindings.NiAVObject.PostAttachUpdate(Handle);

    /// <summary><c>RE::NiAVObject::PreAttachUpdate(RE::NiNode*, RE::NiUpdateData&amp;)</c></summary>
    public void PreAttachUpdate(NiNode? eventualParent, nint data) =>
        Bindings.NiAVObject.PreAttachUpdate(Handle, eventualParent?.Handle ?? 0, data);

    /// <summary><c>RE::NiAVObject::SetAppCulled(bool)</c></summary>
    public void SetAppCulled(bool appCulled) =>
        Bindings.NiAVObject.SetAppCulled(Handle, appCulled);

    /// <summary><c>RE::NiAVObject::SetDefaultMaterialNeedsUpdateFlag(bool)</c></summary>
    public void SetDefaultMaterialNeedsUpdateFlag(bool arg0) =>
        Bindings.NiAVObject.SetDefaultMaterialNeedsUpdateFlag(Handle, arg0);

    /// <summary><c>RE::NiAVObject::SetLocalRotate(const RE::NiMatrix3&amp;)</c></summary>
    public void SetLocalRotate(NiMatrix3 rotate)
    {
        ArgumentNullException.ThrowIfNull(rotate);

        Bindings.NiAVObject.SetLocalRotate(Handle, rotate.Handle);
    }

    /// <summary><c>RE::NiAVObject::SetLocalScale(float)</c></summary>
    public void SetLocalScale(float scale) =>
        Bindings.NiAVObject.SetLocalScale(Handle, scale);

    /// <summary><c>RE::NiAVObject::SetLocalTransform(const RE::NiTransform&amp;)</c></summary>
    public void SetLocalTransform(NiTransform transform)
    {
        ArgumentNullException.ThrowIfNull(transform);

        Bindings.NiAVObject.SetLocalTransform(Handle, transform.Handle);
    }

    /// <summary><c>RE::NiAVObject::SetLocalTranslate(const RE::NiPoint3&amp;)</c></summary>
    public void SetLocalTranslate(NiPoint3 translate)
    {
        ArgumentNullException.ThrowIfNull(translate);

        Bindings.NiAVObject.SetLocalTranslate(Handle, translate.Handle);
    }

    /// <summary><c>RE::NiAVObject::SetMaterialNeedsUpdate(bool)</c></summary>
    public void SetMaterialNeedsUpdate(bool arg0) =>
        Bindings.NiAVObject.SetMaterialNeedsUpdate(Handle, arg0);

    /// <summary><c>RE::NiAVObject::SetSelectiveUpdateFlags(bool &amp;, bool, bool &amp;)</c></summary>
    public unsafe void SetSelectiveUpdateFlags(ref bool selectiveUpdate, bool selectiveUpdateTransforms, ref bool rigid)
    {
        fixed (bool* selectiveUpdatePointer = &selectiveUpdate)
        fixed (bool* rigidPointer = &rigid)
        {
            Bindings.NiAVObject.SetSelectiveUpdateFlags(
                Handle,
                (nint)selectiveUpdatePointer,
                selectiveUpdateTransforms,
                (nint)rigidPointer);
        }
    }

    /// <summary><c>RE::NiAVObject::SetWorldRotate(const RE::NiMatrix3&amp;)</c></summary>
    public void SetWorldRotate(NiMatrix3 rotate)
    {
        ArgumentNullException.ThrowIfNull(rotate);

        Bindings.NiAVObject.SetWorldRotate(Handle, rotate.Handle);
    }

    /// <summary><c>RE::NiAVObject::SetWorldScale(float)</c></summary>
    public void SetWorldScale(float scale) =>
        Bindings.NiAVObject.SetWorldScale(Handle, scale);

    /// <summary><c>RE::NiAVObject::SetWorldTransform(const RE::NiTransform&amp;)</c></summary>
    public void SetWorldTransform(NiTransform transform)
    {
        ArgumentNullException.ThrowIfNull(transform);

        Bindings.NiAVObject.SetWorldTransform(Handle, transform.Handle);
    }

    /// <summary><c>RE::NiAVObject::SetWorldTranslate(const RE::NiPoint3&amp;)</c></summary>
    public void SetWorldTranslate(NiPoint3 translate)
    {
        ArgumentNullException.ThrowIfNull(translate);

        Bindings.NiAVObject.SetWorldTranslate(Handle, translate.Handle);
    }

    /// <summary><c>RE::NiAVObject::ShadowCaster() const</c></summary>
    public bool ShadowCaster() =>
        Bindings.NiAVObject.ShadowCaster(Handle);

    /// <summary><c>RE::NiAVObject::Update(RE::NiUpdateData&amp;)</c></summary>
    public void Update(nint data) =>
        Bindings.NiAVObject.Update(Handle, data);

    /// <summary><c>RE::NiAVObject::UpdateControllers(RE::NiUpdateData&amp;)</c></summary>
    public void UpdateControllers(nint data) =>
        Bindings.NiAVObject.UpdateControllers(Handle, data);

    /// <summary><c>RE::NiAVObject::UpdateDownwardPass(RE::NiUpdateData&amp;, unsigned int)</c></summary>
    public void UpdateDownwardPass(nint data, uint flags) =>
        Bindings.NiAVObject.UpdateDownwardPass(Handle, data, flags);

    /// <summary><c>RE::NiAVObject::UpdateRigidDownwardPass(RE::NiUpdateData&amp;, unsigned int)</c></summary>
    public void UpdateRigidDownwardPass(nint data, uint flags) =>
        Bindings.NiAVObject.UpdateRigidDownwardPass(Handle, data, flags);

    /// <summary><c>RE::NiAVObject::UpdateSelectedDownwardPass(RE::NiUpdateData&amp;, unsigned int)</c></summary>
    public void UpdateSelectedDownwardPass(nint data, uint flags) =>
        Bindings.NiAVObject.UpdateSelectedDownwardPass(Handle, data, flags);

    /// <summary><c>RE::NiAVObject::UpdateTransformAndBounds(RE::NiUpdateData&amp;)</c></summary>
    public void UpdateTransformAndBounds(nint data) =>
        Bindings.NiAVObject.UpdateTransformAndBounds(Handle, data);

    /// <summary><c>RE::NiAVObject::UpdateTransforms(RE::NiUpdateData&amp;)</c></summary>
    public void UpdateTransforms(nint data) =>
        Bindings.NiAVObject.UpdateTransforms(Handle, data);

    /// <summary><c>RE::NiAVObject::UpdateWorldBound()</c></summary>
    public void UpdateWorldBound() =>
        Bindings.NiAVObject.UpdateWorldBound(Handle);

    /// <summary><c>RE::NiAVObject::UpdateWorldData(RE::NiUpdateData*)</c></summary>
    public void UpdateWorldData(nint data) =>
        Bindings.NiAVObject.UpdateWorldData(Handle, data);

    /// <summary><c>RE::NiAVObject::operator delete(void *)</c></summary>
    public static void OperatorDelete(nint ptr) =>
        Bindings.NiAVObject.OperatorDeleteOverload45fc243cc92ebfa7(ptr);

    /// <summary><c>RE::NiAVObject::operator delete(void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteOverloadd8154ca0065e750(nint ptr, ulong arg1) =>
        Bindings.NiAVObject.OperatorDeleteOverload4a7e6a55f8a1960c(ptr, arg1);

    /// <summary><c>RE::NiAVObject::operator delete(void *, unsigned long long)</c></summary>
    public static void OperatorDelete(nint ptr, ulong arg1) =>
        Bindings.NiAVObject.OperatorDeleteOverloade6f4c2691fa4b8ca(ptr, arg1);

    /// <summary><c>RE::NiAVObject::operator delete(void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDelete(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.NiAVObject.OperatorDeleteOverloade3f846852f1073b1(ptr, arg1, arg2);

    /// <summary><c>RE::NiAVObject::operator delete(void *, void *)</c></summary>
    public static void OperatorDelete(nint arg0, nint arg1) =>
        Bindings.NiAVObject.OperatorDeleteOverloadb734b4ae2fe1fd53(arg0, arg1);

    /// <summary><c>RE::NiAVObject::operator delete[](void *)</c></summary>
    public static void OperatorDeleteArray(nint ptr) =>
        Bindings.NiAVObject.OperatorDeleteArrayOverloadde365fbfb80ded43(ptr);

    /// <summary><c>RE::NiAVObject::operator delete[](void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteArray(nint ptr, ulong arg1) =>
        Bindings.NiAVObject.OperatorDeleteArrayOverload3be7dd94d976d110(ptr, arg1);

    /// <summary><c>RE::NiAVObject::operator delete[](void *, unsigned long long)</c></summary>
    public static void OperatorDeleteArrayOverloadce0e2d3c3df1c3a(nint ptr, ulong arg1) =>
        Bindings.NiAVObject.OperatorDeleteArrayOverload8bbb5cf785efd0ee(ptr, arg1);

    /// <summary><c>RE::NiAVObject::operator delete[](void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteArray(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.NiAVObject.OperatorDeleteArrayOverloadd8b4320dacc8a03d(ptr, arg1, arg2);

    /// <summary><c>RE::NiAVObject::operator delete[](void *, void *)</c></summary>
    public static void OperatorDeleteArray(nint arg0, nint arg1) =>
        Bindings.NiAVObject.OperatorDeleteArrayOverloadd43a87d32312337(arg0, arg1);

    /// <summary><c>RE::NiAVObject::operator new(unsigned long long)</c></summary>
    public static nint OperatorNew(ulong count) =>
        Bindings.NiAVObject.OperatorNewOverload9e2b500f5a1fc2a9(count);

    /// <summary><c>RE::NiAVObject::operator new(unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNew(ulong count, ulong alignment) =>
        Bindings.NiAVObject.OperatorNewOverload61886106a91b9ac6(count, alignment);

    /// <summary><c>RE::NiAVObject::operator new(unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.NiAVObject.OperatorNewOverload18c66cb282861ce8(arg0, arg1, ptr);

    /// <summary><c>RE::NiAVObject::operator new(unsigned long long, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, nint ptr) =>
        Bindings.NiAVObject.OperatorNewOverload6fea696c0231eaed(arg0, ptr);

    /// <summary><c>RE::NiAVObject::operator new[](unsigned long long)</c></summary>
    public static nint OperatorNewArray(ulong count) =>
        Bindings.NiAVObject.OperatorNewArrayOverload14132b8dc0adfc9d(count);

    /// <summary><c>RE::NiAVObject::operator new[](unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNewArrayOverloadc73f3b117395952(ulong count, ulong alignment) =>
        Bindings.NiAVObject.OperatorNewArrayOverloadc73f3b117395952(count, alignment);

    /// <summary><c>RE::NiAVObject::operator new[](unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.NiAVObject.OperatorNewArrayOverload4a6eb9bf5d50f3ec(arg0, arg1, ptr);

    /// <summary><c>RE::NiAVObject::operator new[](unsigned long long, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, nint ptr) =>
        Bindings.NiAVObject.OperatorNewArrayOverload4758b8726211c8f9(arg0, ptr);
}
