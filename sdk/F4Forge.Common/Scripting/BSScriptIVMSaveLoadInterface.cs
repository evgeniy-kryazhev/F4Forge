namespace F4Forge.Scripting;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Resources;

/// <summary>Typed view of <c>RE::BSScript::IVMSaveLoadInterface</c>.</summary>
public sealed class BSScriptIVMSaveLoadInterface : CommonLibObject
{
    internal BSScriptIVMSaveLoadInterface(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSScriptIVMSaveLoadInterface? FromHandle(nint address) => address == 0 ? null : new BSScriptIVMSaveLoadInterface(address);

    /// <summary><c>RE::BSScript::IVMSaveLoadInterface::CleanupLoad()</c></summary>
    public void CleanupLoad() =>
        Bindings.BSScriptIVMSaveLoadInterface.CleanupLoad(Handle);

    /// <summary><c>RE::BSScript::IVMSaveLoadInterface::CleanupSave()</c></summary>
    public void CleanupSave() =>
        Bindings.BSScriptIVMSaveLoadInterface.CleanupSave(Handle);

    /// <summary><c>RE::BSScript::IVMSaveLoadInterface::CreateEmptyTasklet(RE::BSScript::Stack *, RE::BSTSmartPointer&lt;RE::BSScript::Internal::CodeTasklet, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public bool CreateEmptyTasklet(BSScriptStack? Stack, nint taskletPointer) =>
        Bindings.BSScriptIVMSaveLoadInterface.CreateEmptyTasklet(Handle, Stack?.Handle ?? 0, taskletPointer);

    /// <summary><c>RE::BSScript::IVMSaveLoadInterface::DropAllRunningData()</c></summary>
    public void DropAllRunningData() =>
        Bindings.BSScriptIVMSaveLoadInterface.DropAllRunningData(Handle);

    /// <summary><c>RE::BSScript::IVMSaveLoadInterface::GetArrayBySaveHandle(unsigned long long, RE::BSTSmartPointer&lt;RE::BSScript::Array, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;) const</c></summary>
    public bool GetArrayBySaveHandle(ulong handle, nint arrayPointer) =>
        Bindings.BSScriptIVMSaveLoadInterface.GetArrayBySaveHandle(Handle, handle, arrayPointer);

    /// <summary><c>RE::BSScript::IVMSaveLoadInterface::GetObjectBySaveHandle(unsigned long long, RE::BSTSmartPointer&lt;RE::BSScript::Object, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;) const</c></summary>
    public bool GetObjectBySaveHandle(ulong arg0, nint objectPointer) =>
        Bindings.BSScriptIVMSaveLoadInterface.GetObjectBySaveHandleOverloadfeaa5513f1aa1c9c(Handle, arg0, objectPointer);

    /// <summary><c>RE::BSScript::IVMSaveLoadInterface::GetObjectBySaveHandle(unsigned long long, const RE::BSScript::TypeInfo &amp;, RE::BSTSmartPointer&lt;RE::BSScript::Object, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;) const</c></summary>
    public bool GetObjectBySaveHandle(ulong arg0, BSScriptTypeInfo TypeInfo, nint objectPointer)
    {
        ArgumentNullException.ThrowIfNull(TypeInfo);

        return Bindings.BSScriptIVMSaveLoadInterface.GetObjectBySaveHandleOverload1a036f7788f32e62(
            Handle,
            arg0,
            TypeInfo.Handle,
            objectPointer);
    }

    /// <summary><c>RE::BSScript::IVMSaveLoadInterface::GetReadableStringTable() const</c></summary>
    public nint GetReadableStringTable() =>
        Bindings.BSScriptIVMSaveLoadInterface.GetReadableStringTable(Handle);

    /// <summary><c>RE::BSScript::IVMSaveLoadInterface::GetReadableTypeTable() const</c></summary>
    public nint GetReadableTypeTable() =>
        Bindings.BSScriptIVMSaveLoadInterface.GetReadableTypeTable(Handle);

    /// <summary><c>RE::BSScript::IVMSaveLoadInterface::GetSaveGameVersion() const</c></summary>
    public ushort GetSaveGameVersion() =>
        Bindings.BSScriptIVMSaveLoadInterface.GetSaveGameVersion(Handle);

    /// <summary><c>RE::BSScript::IVMSaveLoadInterface::GetSaveHandleForArray(const RE::BSScript::Array *) const</c></summary>
    public ulong GetSaveHandleForArray(BSScriptArray? Array) =>
        Bindings.BSScriptIVMSaveLoadInterface.GetSaveHandleForArray(Handle, Array?.Handle ?? 0);

    /// <summary><c>RE::BSScript::IVMSaveLoadInterface::GetSaveHandleForObject(const RE::BSScript::Object *) const</c></summary>
    public ulong GetSaveHandleForObject(BSScriptObject? Object) =>
        Bindings.BSScriptIVMSaveLoadInterface.GetSaveHandleForObject(Handle, Object?.Handle ?? 0);

    /// <summary><c>RE::BSScript::IVMSaveLoadInterface::GetSaveHandleForStruct(const RE::BSScript::Struct *) const</c></summary>
    public ulong GetSaveHandleForStruct(nint Struct) =>
        Bindings.BSScriptIVMSaveLoadInterface.GetSaveHandleForStruct(Handle, Struct);

    /// <summary><c>RE::BSScript::IVMSaveLoadInterface::GetStackByID(unsigned int, RE::BSTSmartPointer&lt;RE::BSScript::Stack, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;) const</c></summary>
    public bool GetStackByID(uint arg0, nint stackPointer) =>
        Bindings.BSScriptIVMSaveLoadInterface.GetStackByID(Handle, arg0, stackPointer);

    /// <summary><c>RE::BSScript::IVMSaveLoadInterface::GetStructBySaveHandle(unsigned long long, RE::BSTSmartPointer&lt;RE::BSScript::Struct, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;) const</c></summary>
    public bool GetStructBySaveHandle(ulong arg0, nint objectPointer) =>
        Bindings.BSScriptIVMSaveLoadInterface.GetStructBySaveHandle(Handle, arg0, objectPointer);

    /// <summary><c>RE::BSScript::IVMSaveLoadInterface::GetWritableStringTable()</c></summary>
    public nint GetWritableStringTable() =>
        Bindings.BSScriptIVMSaveLoadInterface.GetWritableStringTableOverload4924e8c14887bdd6(Handle);

    /// <summary><c>RE::BSScript::IVMSaveLoadInterface::GetWritableStringTable() const</c></summary>
    public nint GetWritableStringTableReadOnly() =>
        Bindings.BSScriptIVMSaveLoadInterface.GetWritableStringTableOverload149f35d7be58fd69(Handle);

    /// <summary><c>RE::BSScript::IVMSaveLoadInterface::GetWritableTypeTable()</c></summary>
    public nint GetWritableTypeTableOverloadb61f9cb70bb9d35() =>
        Bindings.BSScriptIVMSaveLoadInterface.GetWritableTypeTableOverloadb61f9cb70bb9d35(Handle);

    /// <summary><c>RE::BSScript::IVMSaveLoadInterface::GetWritableTypeTable() const</c></summary>
    public nint GetWritableTypeTable() =>
        Bindings.BSScriptIVMSaveLoadInterface.GetWritableTypeTableOverload3d92cfb64976090a(Handle);

    /// <summary><c>RE::BSScript::IVMSaveLoadInterface::LoadGame(const RE::BSStorage&amp;, const RE::BSScript::IHandleReaderWriter &amp;, bool &amp;, bool &amp;)</c></summary>
    public unsafe bool LoadGame(
        BSStorage storage,
        BSScriptIHandleReaderWriter HandleReaderWriter,
        ref bool flag,
        ref bool bFlag)
    {
        ArgumentNullException.ThrowIfNull(storage);
        ArgumentNullException.ThrowIfNull(HandleReaderWriter);

        fixed (bool* flagPointer = &flag)
        fixed (bool* bFlagPointer = &bFlag)
        {
            return Bindings.BSScriptIVMSaveLoadInterface.LoadGame(
                Handle,
                storage.Handle,
                HandleReaderWriter.Handle,
                (nint)flagPointer,
                (nint)bFlagPointer);
        }
    }

    /// <summary><c>RE::BSScript::IVMSaveLoadInterface::MarkSaveInvalid(RE::BSStorage&amp;)</c></summary>
    public void MarkSaveInvalid(BSStorage storage)
    {
        ArgumentNullException.ThrowIfNull(storage);

        Bindings.BSScriptIVMSaveLoadInterface.MarkSaveInvalid(Handle, storage.Handle);
    }

    /// <summary><c>RE::BSScript::IVMSaveLoadInterface::SaveGame(RE::BSStorage&amp;, const RE::BSScript::IHandleReaderWriter &amp;, bool)</c></summary>
    public bool SaveGame(BSStorage storage, BSScriptIHandleReaderWriter HandleReaderWriter, bool flag)
    {
        ArgumentNullException.ThrowIfNull(storage);
        ArgumentNullException.ThrowIfNull(HandleReaderWriter);

        return Bindings.BSScriptIVMSaveLoadInterface.SaveGame(Handle, storage.Handle, HandleReaderWriter.Handle, flag);
    }

    /// <summary><c>RE::BSScript::IVMSaveLoadInterface::SetSaveHandleForArray(const RE::BSScript::Array *, unsigned long long)</c></summary>
    public void SetSaveHandleForArray(BSScriptArray? Array, ulong arg1) =>
        Bindings.BSScriptIVMSaveLoadInterface.SetSaveHandleForArray(Handle, Array?.Handle ?? 0, arg1);

    /// <summary><c>RE::BSScript::IVMSaveLoadInterface::SetSaveHandleForObject(const RE::BSScript::Object *, unsigned long long)</c></summary>
    public void SetSaveHandleForObject(BSScriptObject? Object, ulong arg1) =>
        Bindings.BSScriptIVMSaveLoadInterface.SetSaveHandleForObject(Handle, Object?.Handle ?? 0, arg1);

    /// <summary><c>RE::BSScript::IVMSaveLoadInterface::SetSaveHandleForStruct(const RE::BSScript::Struct *, unsigned long long)</c></summary>
    public void SetSaveHandleForStruct(nint Struct, ulong arg1) =>
        Bindings.BSScriptIVMSaveLoadInterface.SetSaveHandleForStruct(Handle, Struct, arg1);
}
