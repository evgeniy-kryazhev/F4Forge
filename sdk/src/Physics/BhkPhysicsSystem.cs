namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::bhkPhysicsSystem</c>.</summary>
public sealed class BhkPhysicsSystem : CommonLibObject
{
    internal BhkPhysicsSystem(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BhkPhysicsSystem? FromHandle(nint address) => address == 0 ? null : new BhkPhysicsSystem(address);

    /// <summary><c>RE::bhkPhysicsSystem::AddToWorld()</c></summary>
    public void AddToWorld() =>
        Bindings.BhkPhysicsSystem.AddToWorld(Handle);

    /// <summary><c>RE::bhkPhysicsSystem::CopyMembers(RE::bhkPhysicsSystem*, RE::NiCloningProcess&amp;)</c></summary>
    public void CopyMembers(BhkPhysicsSystem? dest, nint cloningProcess) =>
        Bindings.BhkPhysicsSystem.CopyMembers(Handle, dest?.Handle ?? 0, cloningProcess);

    /// <summary><c>RE::bhkPhysicsSystem::CreateInstanceImpl(RE::bhkWorld*, const RE::hkTransformf*)</c></summary>
    public BhkPhysicsSystem? CreateInstanceImpl(BhkWorld? world, HkTransformf? initialTransform)
    {
        var result = Bindings.BhkPhysicsSystem.CreateInstanceImpl(Handle, world?.Handle ?? 0, initialTransform?.Handle ?? 0);
        return ShareLifetime(BhkPhysicsSystem.FromHandle(result));
    }

    /// <summary><c>RE::bhkPhysicsSystem::CreateUniqueSystem(const RE::BSTArray&lt;unsigned int, RE::BSScrapArrayAllocator&gt; *)</c></summary>
    public BhkPhysicsSystem? CreateUniqueSystem(nint bodyIdxA)
    {
        var result = Bindings.BhkPhysicsSystem.CreateUniqueSystem(Handle, bodyIdxA);
        return ShareLifetime(BhkPhysicsSystem.FromHandle(result));
    }

    /// <summary><c>RE::bhkPhysicsSystem::RemoveSubSystemFromWorld(const RE::hkLocalArray&lt;RE::hknpBodyId&gt; *)</c></summary>
    public bool RemoveSubSystemFromWorld(nint bodyIdA) =>
        Bindings.BhkPhysicsSystem.RemoveSubSystemFromWorld(Handle, bodyIdA);

    /// <summary><c>RE::bhkPhysicsSystem::operator delete(void *)</c></summary>
    public static void OperatorDelete(nint ptr) =>
        Bindings.BhkPhysicsSystem.OperatorDeleteOverload4d0ec37b49a453db(ptr);

    /// <summary><c>RE::bhkPhysicsSystem::operator delete(void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteOverloadb77f95c909932078(nint ptr, ulong arg1) =>
        Bindings.BhkPhysicsSystem.OperatorDeleteOverloadb77f95c909932078(ptr, arg1);

    /// <summary><c>RE::bhkPhysicsSystem::operator delete(void *, unsigned long long)</c></summary>
    public static void OperatorDeleteOverload750040cc7a4677c6(nint ptr, ulong arg1) =>
        Bindings.BhkPhysicsSystem.OperatorDeleteOverload750040cc7a4677c6(ptr, arg1);

    /// <summary><c>RE::bhkPhysicsSystem::operator delete(void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDelete(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.BhkPhysicsSystem.OperatorDeleteOverloadb724dc046f4dce05(ptr, arg1, arg2);

    /// <summary><c>RE::bhkPhysicsSystem::operator delete(void *, void *)</c></summary>
    public static void OperatorDelete(nint arg0, nint arg1) =>
        Bindings.BhkPhysicsSystem.OperatorDeleteOverloadc3f43b434089578b(arg0, arg1);

    /// <summary><c>RE::bhkPhysicsSystem::operator delete[](void *)</c></summary>
    public static void OperatorDeleteArrayOverload9c34fd4f8a8dfcf(nint ptr) =>
        Bindings.BhkPhysicsSystem.OperatorDeleteArrayOverload9c34fd4f8a8dfcf(ptr);

    /// <summary><c>RE::bhkPhysicsSystem::operator delete[](void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteArrayOverloadeb9383e53d2bd2c4(nint ptr, ulong arg1) =>
        Bindings.BhkPhysicsSystem.OperatorDeleteArrayOverloadeb9383e53d2bd2c4(ptr, arg1);

    /// <summary><c>RE::bhkPhysicsSystem::operator delete[](void *, unsigned long long)</c></summary>
    public static void OperatorDeleteArrayOverloadb4c51599ade501f2(nint ptr, ulong arg1) =>
        Bindings.BhkPhysicsSystem.OperatorDeleteArrayOverloadb4c51599ade501f2(ptr, arg1);

    /// <summary><c>RE::bhkPhysicsSystem::operator delete[](void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteArray(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.BhkPhysicsSystem.OperatorDeleteArrayOverloadb682c21ba7bf2049(ptr, arg1, arg2);

    /// <summary><c>RE::bhkPhysicsSystem::operator delete[](void *, void *)</c></summary>
    public static void OperatorDeleteArray(nint arg0, nint arg1) =>
        Bindings.BhkPhysicsSystem.OperatorDeleteArrayOverload3a7e2538c8f16eaf(arg0, arg1);

    /// <summary><c>RE::bhkPhysicsSystem::operator new(unsigned long long)</c></summary>
    public static nint OperatorNew(ulong count) =>
        Bindings.BhkPhysicsSystem.OperatorNewOverloadbabe40155d300151(count);

    /// <summary><c>RE::bhkPhysicsSystem::operator new(unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNew(ulong count, ulong alignment) =>
        Bindings.BhkPhysicsSystem.OperatorNewOverloada9d9d90ac84a957e(count, alignment);

    /// <summary><c>RE::bhkPhysicsSystem::operator new(unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.BhkPhysicsSystem.OperatorNewOverloada7edc563506c802e(arg0, arg1, ptr);

    /// <summary><c>RE::bhkPhysicsSystem::operator new(unsigned long long, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, nint ptr) =>
        Bindings.BhkPhysicsSystem.OperatorNewOverload653568703660ef05(arg0, ptr);

    /// <summary><c>RE::bhkPhysicsSystem::operator new[](unsigned long long)</c></summary>
    public static nint OperatorNewArray(ulong count) =>
        Bindings.BhkPhysicsSystem.OperatorNewArrayOverload7ce656a2618777e5(count);

    /// <summary><c>RE::bhkPhysicsSystem::operator new[](unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNewArray(ulong count, ulong alignment) =>
        Bindings.BhkPhysicsSystem.OperatorNewArrayOverloadc7a1f9cc39d8f74a(count, alignment);

    /// <summary><c>RE::bhkPhysicsSystem::operator new[](unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.BhkPhysicsSystem.OperatorNewArrayOverloadcd40843af22cb6fa(arg0, arg1, ptr);

    /// <summary><c>RE::bhkPhysicsSystem::operator new[](unsigned long long, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, nint ptr) =>
        Bindings.BhkPhysicsSystem.OperatorNewArrayOverloade8ad79862fb1b669(arg0, ptr);
}
