namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::NiNode</c>.</summary>
public sealed class NiNode : CommonLibObject
{
    internal NiNode(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static NiNode? FromHandle(nint address) => address == 0 ? null : new NiNode(address);

    /// <summary>Views the same native address as its primary NiAVObject base subobject.</summary>
    public NiAVObject AsNiAVObject() => ShareLifetime(new NiAVObject(Handle));

    /// <summary>Views the same native address as its primary NiObjectNET base subobject.</summary>
    public NiObjectNET AsNiObjectNET() => ShareLifetime(new NiObjectNET(Handle));

    /// <summary>Views the same native address as its primary NiObject base subobject.</summary>
    public NiObject AsNiObject() => ShareLifetime(new NiObject(Handle));

    /// <summary>Views the same native address as its primary NiRefObject base subobject.</summary>
    public NiRefObject AsNiRefObject() => ShareLifetime(new NiRefObject(Handle));

    /// <summary><c>RE::NiNode::AttachChild(RE::NiAVObject*, bool)</c></summary>
    public void AttachChild(NiAVObject? child, bool firstAvail) =>
        Bindings.NiNode.AttachChild(Handle, child?.Handle ?? 0, firstAvail);

    /// <summary><c>RE::NiNode::DetachChild(RE::NiAVObject*)</c></summary>
    public void DetachChild(NiAVObject? child) =>
        Bindings.NiNode.DetachChildOverload9e8cc3bce28a4255(Handle, child?.Handle ?? 0);

    /// <summary><c>RE::NiNode::DetachChild(RE::NiAVObject*, RE::NiPointer&lt;RE::NiAVObject&gt; &amp;)</c></summary>
    public void DetachChild(NiAVObject? child, nint avObject) =>
        Bindings.NiNode.DetachChildOverloadc37451f92564968(Handle, child?.Handle ?? 0, avObject);

    /// <summary><c>RE::NiNode::DetachChildAt(unsigned int)</c></summary>
    public void DetachChildAt(uint idx) =>
        Bindings.NiNode.DetachChildAtOverload52d3e2fad3d5a1c0(Handle, idx);

    /// <summary><c>RE::NiNode::DetachChildAt(unsigned int, RE::NiPointer&lt;RE::NiAVObject&gt; &amp;)</c></summary>
    public void DetachChildAt(uint idx, nint avObject) =>
        Bindings.NiNode.DetachChildAtOverloada2bb42f0b0a12b11(Handle, idx, avObject);

    /// <summary><c>RE::NiNode::InsertChildAt(unsigned int, RE::NiAVObject*)</c></summary>
    public void InsertChildAt(uint idx, NiAVObject? child) =>
        Bindings.NiNode.InsertChildAt(Handle, idx, child?.Handle ?? 0);

    /// <summary><c>RE::NiNode::NiNode()</c></summary>
    public static OwnedValue<NiNode> Create()
    {
        var result = Bindings.NiNode.CreateOverload51c6f8a06ea04a37();
        return OwnedValue<NiNode>.Create(result, static address => new NiNode(address));
    }

    /// <summary><c>RE::NiNode::NiNode(unsigned int)</c></summary>
    public static OwnedValue<NiNode> Create(uint numChildren)
    {
        var result = Bindings.NiNode.CreateOverload2260c1f63e4ed3f9(numChildren);
        return OwnedValue<NiNode>.Create(result, static address => new NiNode(address));
    }

    /// <summary><c>RE::NiNode::SetAt(unsigned int, RE::NiAVObject*)</c></summary>
    public void SetAt(uint idx, NiAVObject? child) =>
        Bindings.NiNode.SetAtOverload4d3f6dd7fe3dfe3d(Handle, idx, child?.Handle ?? 0);

    /// <summary><c>RE::NiNode::SetAt(unsigned int, RE::NiAVObject*, RE::NiPointer&lt;RE::NiAVObject&gt; &amp;)</c></summary>
    public void SetAtOverload14b3f42b78874b6(uint idx, NiAVObject? child, nint avObject) =>
        Bindings.NiNode.SetAtOverloadab0159a32b5bc930(Handle, idx, child?.Handle ?? 0, avObject);

    /// <summary><c>RE::NiNode::UpdateUpwardPass(RE::NiUpdateData&amp;)</c></summary>
    public void UpdateUpwardPass(nint data) =>
        Bindings.NiNode.UpdateUpwardPass(Handle, data);

    /// <summary><c>RE::NiNode::operator delete(void *)</c></summary>
    public static void OperatorDelete(nint ptr) =>
        Bindings.NiNode.OperatorDeleteOverload4c775fbb5d1918e7(ptr);

    /// <summary><c>RE::NiNode::operator delete(void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteOverload8e27de98ae04c310(nint ptr, ulong arg1) =>
        Bindings.NiNode.OperatorDeleteOverload6b79908de133c44c(ptr, arg1);

    /// <summary><c>RE::NiNode::operator delete(void *, unsigned long long)</c></summary>
    public static void OperatorDeleteOverloaddf55952a524192ee(nint ptr, ulong arg1) =>
        Bindings.NiNode.OperatorDeleteOverload9c0f01996a6a9b0a(ptr, arg1);

    /// <summary><c>RE::NiNode::operator delete(void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDelete(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.NiNode.OperatorDeleteOverload7d1da164b505b4f1(ptr, arg1, arg2);

    /// <summary><c>RE::NiNode::operator delete(void *, void *)</c></summary>
    public static void OperatorDelete(nint arg0, nint arg1) =>
        Bindings.NiNode.OperatorDeleteOverloadf9985c2704028a13(arg0, arg1);

    /// <summary><c>RE::NiNode::operator delete[](void *)</c></summary>
    public static void OperatorDeleteArray(nint ptr) =>
        Bindings.NiNode.OperatorDeleteArrayOverloadc3cca94a65ee3b83(ptr);

    /// <summary><c>RE::NiNode::operator delete[](void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteArrayOverload788be8cd73e2c6fc(nint ptr, ulong arg1) =>
        Bindings.NiNode.OperatorDeleteArrayOverload66f95622c2a7db50(ptr, arg1);

    /// <summary><c>RE::NiNode::operator delete[](void *, unsigned long long)</c></summary>
    public static void OperatorDeleteArrayOverload496e18310cf94ffa(nint ptr, ulong arg1) =>
        Bindings.NiNode.OperatorDeleteArrayOverload9635bd3d1aab682e(ptr, arg1);

    /// <summary><c>RE::NiNode::operator delete[](void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteArray(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.NiNode.OperatorDeleteArrayOverload9b454d8bbffdf67d(ptr, arg1, arg2);

    /// <summary><c>RE::NiNode::operator delete[](void *, void *)</c></summary>
    public static void OperatorDeleteArray(nint arg0, nint arg1) =>
        Bindings.NiNode.OperatorDeleteArrayOverload17c55901808ea7f7(arg0, arg1);

    /// <summary><c>RE::NiNode::operator new(unsigned long long)</c></summary>
    public static nint OperatorNew(ulong count) =>
        Bindings.NiNode.OperatorNewOverload74a6c87cbf430d69(count);

    /// <summary><c>RE::NiNode::operator new(unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNew(ulong count, ulong alignment) =>
        Bindings.NiNode.OperatorNewOverloadfb6ec910309e7686(count, alignment);

    /// <summary><c>RE::NiNode::operator new(unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.NiNode.OperatorNewOverloadf3e70bdae4ab4d28(arg0, arg1, ptr);

    /// <summary><c>RE::NiNode::operator new(unsigned long long, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, nint ptr) =>
        Bindings.NiNode.OperatorNewOverloada29635d4dee77f2d(arg0, ptr);

    /// <summary><c>RE::NiNode::operator new[](unsigned long long)</c></summary>
    public static nint OperatorNewArray(ulong count) =>
        Bindings.NiNode.OperatorNewArrayOverload9fbe26855a2d955d(count);

    /// <summary><c>RE::NiNode::operator new[](unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNewArray(ulong count, ulong alignment) =>
        Bindings.NiNode.OperatorNewArrayOverload22fd1af50bce1912(count, alignment);

    /// <summary><c>RE::NiNode::operator new[](unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNewArrayOverload56e8482e8333d02(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.NiNode.OperatorNewArrayOverload9885caa61295b2c(arg0, arg1, ptr);

    /// <summary><c>RE::NiNode::operator new[](unsigned long long, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, nint ptr) =>
        Bindings.NiNode.OperatorNewArrayOverloadead92bb9fd805039(arg0, ptr);
}
