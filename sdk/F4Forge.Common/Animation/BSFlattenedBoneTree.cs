namespace F4Forge.Animation;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Rendering;

/// <summary>Typed view of <c>RE::BSFlattenedBoneTree</c>.</summary>
public sealed class BSFlattenedBoneTree : CommonLibObject
{
    internal BSFlattenedBoneTree(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSFlattenedBoneTree? FromHandle(nint address) => address == 0 ? null : new BSFlattenedBoneTree(address);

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

    /// <summary><c>RE::BSFlattenedBoneTree::BSFlattenedBoneTree(unsigned int)</c></summary>
    public static OwnedValue<BSFlattenedBoneTree> Create(uint numChildren)
    {
        var result = Bindings.BSFlattenedBoneTree.CreateOverloadd2d0118244c13d15(numChildren);
        return OwnedValue<BSFlattenedBoneTree>.Create(result, static address => new BSFlattenedBoneTree(address));
    }

    /// <summary><c>RE::BSFlattenedBoneTree::operator delete(void *)</c></summary>
    public static void OperatorDelete(nint ptr) =>
        Bindings.BSFlattenedBoneTree.OperatorDeleteOverload7a3ecddbaa491816(ptr);

    /// <summary><c>RE::BSFlattenedBoneTree::operator delete(void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteOverloade04874173699db6f(nint ptr, ulong arg1) =>
        Bindings.BSFlattenedBoneTree.OperatorDeleteOverloadbf95d297342b7955(ptr, arg1);

    /// <summary><c>RE::BSFlattenedBoneTree::operator delete(void *, unsigned long long)</c></summary>
    public static void OperatorDeleteOverload3d8cc4eb56537fd9(nint ptr, ulong arg1) =>
        Bindings.BSFlattenedBoneTree.OperatorDeleteOverloadba5ef58bcc33304f(ptr, arg1);

    /// <summary><c>RE::BSFlattenedBoneTree::operator delete(void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDelete(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.BSFlattenedBoneTree.OperatorDeleteOverloadf1c7439ceb95744(ptr, arg1, arg2);

    /// <summary><c>RE::BSFlattenedBoneTree::operator delete(void *, void *)</c></summary>
    public static void OperatorDelete(nint arg0, nint arg1) =>
        Bindings.BSFlattenedBoneTree.OperatorDeleteOverload3fb3868d42d2ca38(arg0, arg1);

    /// <summary><c>RE::BSFlattenedBoneTree::operator delete[](void *)</c></summary>
    public static void OperatorDeleteArrayOverload57528e741f037f4(nint ptr) =>
        Bindings.BSFlattenedBoneTree.OperatorDeleteArrayOverloadcf5b187f0f570162(ptr);

    /// <summary><c>RE::BSFlattenedBoneTree::operator delete[](void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteArrayOverload860b07e16d47780b(nint ptr, ulong arg1) =>
        Bindings.BSFlattenedBoneTree.OperatorDeleteArrayOverload13456e755d4a6139(ptr, arg1);

    /// <summary><c>RE::BSFlattenedBoneTree::operator delete[](void *, unsigned long long)</c></summary>
    public static void OperatorDeleteArrayOverload6205f8a9ba1e5ea5(nint ptr, ulong arg1) =>
        Bindings.BSFlattenedBoneTree.OperatorDeleteArrayOverloadd3b98873ac591bc3(ptr, arg1);

    /// <summary><c>RE::BSFlattenedBoneTree::operator delete[](void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteArray(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.BSFlattenedBoneTree.OperatorDeleteArrayOverload862a7d0c5756390(ptr, arg1, arg2);

    /// <summary><c>RE::BSFlattenedBoneTree::operator delete[](void *, void *)</c></summary>
    public static void OperatorDeleteArray(nint arg0, nint arg1) =>
        Bindings.BSFlattenedBoneTree.OperatorDeleteArrayOverload82dfea6a9e7c997c(arg0, arg1);

    /// <summary><c>RE::BSFlattenedBoneTree::operator new(unsigned long long)</c></summary>
    public static nint OperatorNew(ulong count) =>
        Bindings.BSFlattenedBoneTree.OperatorNewOverloadb7bcc18b93280a70(count);

    /// <summary><c>RE::BSFlattenedBoneTree::operator new(unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNew(ulong count, ulong alignment) =>
        Bindings.BSFlattenedBoneTree.OperatorNewOverload17199890346d9a6f(count, alignment);

    /// <summary><c>RE::BSFlattenedBoneTree::operator new(unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.BSFlattenedBoneTree.OperatorNewOverloadb7774e562c81df4b(arg0, arg1, ptr);

    /// <summary><c>RE::BSFlattenedBoneTree::operator new(unsigned long long, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, nint ptr) =>
        Bindings.BSFlattenedBoneTree.OperatorNewOverload60b0dc55eb82b52a(arg0, ptr);

    /// <summary><c>RE::BSFlattenedBoneTree::operator new[](unsigned long long)</c></summary>
    public static nint OperatorNewArray(ulong count) =>
        Bindings.BSFlattenedBoneTree.OperatorNewArrayOverload6db2f8574718cc28(count);

    /// <summary><c>RE::BSFlattenedBoneTree::operator new[](unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNewArray(ulong count, ulong alignment) =>
        Bindings.BSFlattenedBoneTree.OperatorNewArrayOverload5ef8a8d3aff92957(count, alignment);

    /// <summary><c>RE::BSFlattenedBoneTree::operator new[](unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.BSFlattenedBoneTree.OperatorNewArrayOverloadab9eff284e83e283(arg0, arg1, ptr);

    /// <summary><c>RE::BSFlattenedBoneTree::operator new[](unsigned long long, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, nint ptr) =>
        Bindings.BSFlattenedBoneTree.OperatorNewArrayOverloadec5683c600760292(arg0, ptr);
}
