namespace F4Forge.Scripting;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::BSScript::IVMObjectBindInterface</c>.</summary>
public sealed class BSScriptIVMObjectBindInterface : CommonLibObject
{
    internal BSScriptIVMObjectBindInterface(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSScriptIVMObjectBindInterface? FromHandle(nint address) => address == 0 ? null : new BSScriptIVMObjectBindInterface(address);

    /// <summary><c>RE::BSScript::IVMObjectBindInterface::BindObject(RE::BSTSmartPointer&lt;RE::BSScript::Object, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;, unsigned long long, bool)</c></summary>
    public void BindObject(nint objPtr, ulong handle, bool conditional) =>
        Bindings.BSScriptIVMObjectBindInterface.BindObject(Handle, objPtr, handle, conditional);

    /// <summary><c>RE::BSScript::IVMObjectBindInterface::CreateObjectWithProperties(const RE::detail::BSFixedString&lt;char, false&gt; &amp;, unsigned int, RE::BSTSmartPointer&lt;RE::BSScript::Object, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public bool CreateObjectWithProperties(DetailBSFixedStringOfCharAndFalse className, uint numProperties, nint objPtr)
    {
        ArgumentNullException.ThrowIfNull(className);

        return Bindings.BSScriptIVMObjectBindInterface.CreateObjectWithProperties(Handle, className.Handle, numProperties, objPtr);
    }

    /// <summary><c>RE::BSScript::IVMObjectBindInterface::GetBoundHandle(const RE::BSTSmartPointer&lt;RE::BSScript::Object, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;) const</c></summary>
    public ulong GetBoundHandle(nint objPtr) =>
        Bindings.BSScriptIVMObjectBindInterface.GetBoundHandle(Handle, objPtr);

    /// <summary><c>RE::BSScript::IVMObjectBindInterface::HandleCObjectDeletion(unsigned long long)</c></summary>
    public void HandleCObjectDeletion(ulong handle) =>
        Bindings.BSScriptIVMObjectBindInterface.HandleCObjectDeletion(Handle, handle);

    /// <summary><c>RE::BSScript::IVMObjectBindInterface::HandleLoadedBinding(RE::BSTSmartPointer&lt;RE::BSScript::Object, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;, unsigned long long, bool)</c></summary>
    public void HandleLoadedBinding(nint objPtr, ulong handle, bool conditional) =>
        Bindings.BSScriptIVMObjectBindInterface.HandleLoadedBinding(Handle, objPtr, handle, conditional);

    /// <summary><c>RE::BSScript::IVMObjectBindInterface::InitObjectProperties(RE::BSTSmartPointer&lt;RE::BSScript::Object, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;, void *, bool)</c></summary>
    public bool InitObjectProperties(nint objPtr, nint property, bool arg3) =>
        Bindings.BSScriptIVMObjectBindInterface.InitObjectProperties(Handle, objPtr, property, arg3);

    /// <summary><c>RE::BSScript::IVMObjectBindInterface::RemoveAllBoundObjects(unsigned long long)</c></summary>
    public void RemoveAllBoundObjects(ulong handle) =>
        Bindings.BSScriptIVMObjectBindInterface.RemoveAllBoundObjects(Handle, handle);

    /// <summary><c>RE::BSScript::IVMObjectBindInterface::RemoveAllDiskLoadedBoundObjects(unsigned long long)</c></summary>
    public void RemoveAllDiskLoadedBoundObjects(ulong handle) =>
        Bindings.BSScriptIVMObjectBindInterface.RemoveAllDiskLoadedBoundObjects(Handle, handle);

    /// <summary><c>RE::BSScript::IVMObjectBindInterface::TypeCanBeBound(const RE::detail::BSFixedString&lt;char, false&gt; &amp;, unsigned long long)</c></summary>
    public void TypeCanBeBound(DetailBSFixedStringOfCharAndFalse className, ulong handle)
    {
        ArgumentNullException.ThrowIfNull(className);

        Bindings.BSScriptIVMObjectBindInterface.TypeCanBeBound(Handle, className.Handle, handle);
    }

    /// <summary><c>RE::BSScript::IVMObjectBindInterface::UnbindObject(const RE::BSTSmartPointer&lt;RE::BSScript::Object, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public void UnbindObject(nint objPtr) =>
        Bindings.BSScriptIVMObjectBindInterface.UnbindObject(Handle, objPtr);
}
