namespace F4Forge.Forms;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BaseFormComponent</c>.</summary>
public sealed class BaseFormComponent : CommonLibObject
{
    internal BaseFormComponent(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BaseFormComponent? FromHandle(nint address) => address == 0 ? null : new BaseFormComponent(address);

    /// <summary><c>RE::BaseFormComponent::ClearDataComponent()</c></summary>
    public void ClearDataComponent() =>
        Bindings.BaseFormComponent.ClearDataComponent(Handle);

    /// <summary><c>RE::BaseFormComponent::CopyComponent(RE::BaseFormComponent*)</c></summary>
    public void CopyComponent(BaseFormComponent? copy) =>
        Bindings.BaseFormComponent.CopyComponentOverload924ed2e9474b8ee2(Handle, copy?.Handle ?? 0);

    /// <summary><c>RE::BaseFormComponent::CopyComponent(RE::BaseFormComponent*, RE::TESForm*)</c></summary>
    public void CopyComponent(BaseFormComponent? copy, TESForm? owner) =>
        Bindings.BaseFormComponent.CopyComponentOverload23f198242de49165(Handle, copy?.Handle ?? 0, owner?.Handle ?? 0);

    /// <summary><c>RE::BaseFormComponent::GetFormComponentType() const</c></summary>
    public uint GetFormComponentType() =>
        Bindings.BaseFormComponent.GetFormComponentType(Handle);

    /// <summary><c>RE::BaseFormComponent::InitComponent()</c></summary>
    public void InitComponent() =>
        Bindings.BaseFormComponent.InitComponent(Handle);

    /// <summary><c>RE::BaseFormComponent::InitializeDataComponent()</c></summary>
    public void InitializeDataComponent() =>
        Bindings.BaseFormComponent.InitializeDataComponent(Handle);

    /// <summary><c>RE::BaseFormComponent::operator delete(void *)</c></summary>
    public static void OperatorDeleteOverloade99a850813467a2(nint ptr) =>
        Bindings.BaseFormComponent.OperatorDeleteOverloade99a850813467a2(ptr);

    /// <summary><c>RE::BaseFormComponent::operator delete(void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteOverload9db83c69c3392f79(nint ptr, ulong arg1) =>
        Bindings.BaseFormComponent.OperatorDeleteOverload9db83c69c3392f79(ptr, arg1);

    /// <summary><c>RE::BaseFormComponent::operator delete(void *, unsigned long long)</c></summary>
    public static void OperatorDeleteOverload69f22866584c1b03(nint ptr, ulong arg1) =>
        Bindings.BaseFormComponent.OperatorDeleteOverload69f22866584c1b03(ptr, arg1);

    /// <summary><c>RE::BaseFormComponent::operator delete(void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDelete(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.BaseFormComponent.OperatorDeleteOverload7f60b555be4606d0(ptr, arg1, arg2);

    /// <summary><c>RE::BaseFormComponent::operator delete(void *, void *)</c></summary>
    public static void OperatorDelete(nint arg0, nint arg1) =>
        Bindings.BaseFormComponent.OperatorDeleteOverloadf70d4b0f64de6472(arg0, arg1);

    /// <summary><c>RE::BaseFormComponent::operator delete[](void *)</c></summary>
    public static void OperatorDeleteArrayOverloada7fdd6749d8a7a(nint ptr) =>
        Bindings.BaseFormComponent.OperatorDeleteArrayOverloada7fdd6749d8a7a(ptr);

    /// <summary><c>RE::BaseFormComponent::operator delete[](void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteArrayOverloade432e1850e532321(nint ptr, ulong arg1) =>
        Bindings.BaseFormComponent.OperatorDeleteArrayOverloade432e1850e532321(ptr, arg1);

    /// <summary><c>RE::BaseFormComponent::operator delete[](void *, unsigned long long)</c></summary>
    public static void OperatorDeleteArrayOverloadff95d77e1f9c68bb(nint ptr, ulong arg1) =>
        Bindings.BaseFormComponent.OperatorDeleteArrayOverloadff95d77e1f9c68bb(ptr, arg1);

    /// <summary><c>RE::BaseFormComponent::operator delete[](void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteArray(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.BaseFormComponent.OperatorDeleteArrayOverloaded8fd415e0ad17d8(ptr, arg1, arg2);

    /// <summary><c>RE::BaseFormComponent::operator delete[](void *, void *)</c></summary>
    public static void OperatorDeleteArray(nint arg0, nint arg1) =>
        Bindings.BaseFormComponent.OperatorDeleteArrayOverload8275465cc25cb10a(arg0, arg1);

    /// <summary><c>RE::BaseFormComponent::operator new(unsigned long long)</c></summary>
    public static nint OperatorNew(ulong count) =>
        Bindings.BaseFormComponent.OperatorNewOverload2c5644cc8c944a0a(count);

    /// <summary><c>RE::BaseFormComponent::operator new(unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNew(ulong count, ulong alignment) =>
        Bindings.BaseFormComponent.OperatorNewOverloadc84c8b82bc097bf1(count, alignment);

    /// <summary><c>RE::BaseFormComponent::operator new(unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.BaseFormComponent.OperatorNewOverload79232b2207100525(arg0, arg1, ptr);

    /// <summary><c>RE::BaseFormComponent::operator new(unsigned long long, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, nint ptr) =>
        Bindings.BaseFormComponent.OperatorNewOverload7c453ad3015b1bba(arg0, ptr);

    /// <summary><c>RE::BaseFormComponent::operator new[](unsigned long long)</c></summary>
    public static nint OperatorNewArray(ulong count) =>
        Bindings.BaseFormComponent.OperatorNewArrayOverloada92880ce7e23ca2e(count);

    /// <summary><c>RE::BaseFormComponent::operator new[](unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNewArray(ulong count, ulong alignment) =>
        Bindings.BaseFormComponent.OperatorNewArrayOverload5e586ce75f48287d(count, alignment);

    /// <summary><c>RE::BaseFormComponent::operator new[](unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.BaseFormComponent.OperatorNewArrayOverloadf6700a8e2c93a7a1(arg0, arg1, ptr);

    /// <summary><c>RE::BaseFormComponent::operator new[](unsigned long long, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, nint ptr) =>
        Bindings.BaseFormComponent.OperatorNewArrayOverload4123377fa49b19be(arg0, ptr);
}
