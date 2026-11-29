namespace F4Forge.Scripting;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Resources;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::BSScript::Internal::VirtualMachine</c>.</summary>
public sealed class BSScriptInternalVirtualMachine : CommonLibObject
{
    internal BSScriptInternalVirtualMachine(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSScriptInternalVirtualMachine? FromHandle(nint address) => address == 0 ? null : new BSScriptInternalVirtualMachine(address);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::AddEventRelay(unsigned long long, const RE::detail::BSFixedString&lt;char, false&gt; &amp;, const RE::BSTSmartPointer&lt;RE::BSScript::Object, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public bool AddEventRelay(ulong sourceObject, DetailBSFixedStringOfCharAndFalse eventName, nint destObj)
    {
        ArgumentNullException.ThrowIfNull(eventName);

        return Bindings.BSScriptInternalVirtualMachine.AddEventRelay(Handle, sourceObject, eventName.Handle, destObj);
    }

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::BindNativeMethod(RE::BSScript::IFunction *)</c></summary>
    public bool BindNativeMethod(BSScriptIFunction? function) =>
        Bindings.BSScriptInternalVirtualMachine.BindNativeMethod(Handle, function?.Handle ?? 0);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::BindObject(RE::BSTSmartPointer&lt;RE::BSScript::Object, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;, unsigned long long, bool)</c></summary>
    public void BindObject(nint objPtr, ulong handle, bool conditional) =>
        Bindings.BSScriptInternalVirtualMachine.BindObject(Handle, objPtr, handle, conditional);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::CalculateFullReloadList(const RE::BSTScatterTable&lt;RE::BSCRC32&lt;RE::detail::BSFixedString&lt;char, false&gt;&gt;, std::equal_to&lt;RE::detail::BSFixedString&lt;char, false&gt;&gt;, RE::BSTSetTraits&lt;RE::detail::BSFixedString&lt;char, false&gt;&gt;, RE::BSTScatterTableHeapAllocator&gt; &amp;, RE::BSTObjectArena&lt;RE::detail::BSFixedString&lt;char, false&gt;, RE::BSTObjectArenaScrapAlloc, 32&gt; &amp;) const</c></summary>
    public void CalculateFullReloadList(nint scriptSet, nint scriptList) =>
        Bindings.BSScriptInternalVirtualMachine.CalculateFullReloadList(Handle, scriptSet, scriptList);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::CastObject(const RE::BSTSmartPointer&lt;RE::BSScript::Object, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;, const RE::BSTSmartPointer&lt;RE::BSScript::ObjectTypeInfo, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;, RE::BSTSmartPointer&lt;RE::BSScript::Object, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public bool CastObject(nint sourceObj, nint targetType, nint castedObj) =>
        Bindings.BSScriptInternalVirtualMachine.CastObject(Handle, sourceObj, targetType, castedObj);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::CleanupLoad()</c></summary>
    public void CleanupLoad() =>
        Bindings.BSScriptInternalVirtualMachine.CleanupLoad(Handle);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::CleanupSave()</c></summary>
    public void CleanupSave() =>
        Bindings.BSScriptInternalVirtualMachine.CleanupSave(Handle);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::CreateArray(RE::BSScript::TypeInfo::RawType, const RE::detail::BSFixedString&lt;char, false&gt; &amp;, unsigned int, RE::BSTSmartPointer&lt;RE::BSScript::Array, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public bool CreateArray(
        uint elementType,
        DetailBSFixedStringOfCharAndFalse elementObjectTypeName,
        uint elementCount,
        nint newArray)
    {
        ArgumentNullException.ThrowIfNull(elementObjectTypeName);

        return Bindings.BSScriptInternalVirtualMachine.CreateArrayOverload10d41a0661bf0eb5(
            Handle,
            elementType,
            elementObjectTypeName.Handle,
            elementCount,
            newArray);
    }

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::CreateArray(const RE::BSScript::TypeInfo &amp;, unsigned int, RE::BSTSmartPointer&lt;RE::BSScript::Array, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public bool CreateArray(BSScriptTypeInfo type, uint elementCount, nint newArray)
    {
        ArgumentNullException.ThrowIfNull(type);

        return Bindings.BSScriptInternalVirtualMachine.CreateArrayOverloadcccfa4aae2eb6816(Handle, type.Handle, elementCount, newArray);
    }

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::CreateEmptyTasklet(RE::BSScript::Stack *, RE::BSTSmartPointer&lt;RE::BSScript::Internal::CodeTasklet, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public bool CreateEmptyTasklet(BSScriptStack? Stack, nint taskletPointer) =>
        Bindings.BSScriptInternalVirtualMachine.CreateEmptyTasklet(Handle, Stack?.Handle ?? 0, taskletPointer);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::CreateObject(const RE::detail::BSFixedString&lt;char, false&gt; &amp;, RE::BSTSmartPointer&lt;RE::BSScript::Object, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public bool CreateObject(DetailBSFixedStringOfCharAndFalse objectTypeName, nint newObj)
    {
        ArgumentNullException.ThrowIfNull(objectTypeName);

        return Bindings.BSScriptInternalVirtualMachine.CreateObjectOverloadb05fb4ddaf23faf8(Handle, objectTypeName.Handle, newObj);
    }

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::CreateObject(const RE::detail::BSFixedString&lt;char, false&gt; &amp;, const RE::BSTScatterTable&lt;RE::BSCRC32&lt;RE::detail::BSFixedString&lt;char, false&gt;&gt;, std::equal_to&lt;RE::detail::BSFixedString&lt;char, false&gt;&gt;, RE::BSTScatterTableTraits&lt;RE::detail::BSFixedString&lt;char, false&gt;, RE::BSScript::Variable&gt;, RE::BSTScatterTableScrapAllocator&gt; &amp;, RE::BSTSmartPointer&lt;RE::BSScript::Object, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public bool CreateObject(DetailBSFixedStringOfCharAndFalse objectTypeName, nint properties, nint newObj)
    {
        ArgumentNullException.ThrowIfNull(objectTypeName);

        return Bindings.BSScriptInternalVirtualMachine.CreateObjectOverloadac3692d9058e4e8e(
            Handle,
            objectTypeName.Handle,
            properties,
            newObj);
    }

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::CreateObjectWithProperties(const RE::detail::BSFixedString&lt;char, false&gt; &amp;, unsigned int, RE::BSTSmartPointer&lt;RE::BSScript::Object, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public bool CreateObjectWithProperties(DetailBSFixedStringOfCharAndFalse className, uint numProperties, nint objPtr)
    {
        ArgumentNullException.ThrowIfNull(className);

        return Bindings.BSScriptInternalVirtualMachine.CreateObjectWithProperties(Handle, className.Handle, numProperties, objPtr);
    }

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::CreateStruct(const RE::detail::BSFixedString&lt;char, false&gt; &amp;, RE::BSTSmartPointer&lt;RE::BSScript::Struct, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public bool CreateStruct(DetailBSFixedStringOfCharAndFalse structTypeName, nint newStruct)
    {
        ArgumentNullException.ThrowIfNull(structTypeName);

        return Bindings.BSScriptInternalVirtualMachine.CreateStruct(Handle, structTypeName.Handle, newStruct);
    }

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::DispatchMethodCall(const RE::BSTSmartPointer&lt;RE::BSScript::Object, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;, const RE::detail::BSFixedString&lt;char, false&gt; &amp;, const std::function&lt;bool (RE::BSTArray&lt;RE::BSScript::Variable, RE::BSScrapArrayAllocator&gt; &amp;)&gt; &amp;, const RE::BSTSmartPointer&lt;RE::BSScript::IStackCallbackFunctor, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public bool DispatchMethodCall(nint self2, DetailBSFixedStringOfCharAndFalse funcName, nint arguments, nint callback)
    {
        ArgumentNullException.ThrowIfNull(funcName);

        return Bindings.BSScriptInternalVirtualMachine.DispatchMethodCallOverloade1ec8eae039027b9(
            Handle,
            self2,
            funcName.Handle,
            arguments,
            callback);
    }

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::DispatchMethodCall(unsigned long long, const RE::detail::BSFixedString&lt;char, false&gt; &amp;, const RE::detail::BSFixedString&lt;char, false&gt; &amp;, const std::function&lt;bool (RE::BSTArray&lt;RE::BSScript::Variable, RE::BSScrapArrayAllocator&gt; &amp;)&gt; &amp;, const RE::BSTSmartPointer&lt;RE::BSScript::IStackCallbackFunctor, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public bool DispatchMethodCall(
        ulong objHandle,
        DetailBSFixedStringOfCharAndFalse objName,
        DetailBSFixedStringOfCharAndFalse funcName,
        nint arguments,
        nint callback)
    {
        ArgumentNullException.ThrowIfNull(objName);
        ArgumentNullException.ThrowIfNull(funcName);

        return Bindings.BSScriptInternalVirtualMachine.DispatchMethodCallOverload3a43e67f87b265f6(
            Handle,
            objHandle,
            objName.Handle,
            funcName.Handle,
            arguments,
            callback);
    }

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::DispatchStaticCall(const RE::detail::BSFixedString&lt;char, false&gt; &amp;, const RE::detail::BSFixedString&lt;char, false&gt; &amp;, const std::function&lt;bool (RE::BSTArray&lt;RE::BSScript::Variable, RE::BSScrapArrayAllocator&gt; &amp;)&gt; &amp;, const RE::BSTSmartPointer&lt;RE::BSScript::IStackCallbackFunctor, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public bool DispatchStaticCall(
        DetailBSFixedStringOfCharAndFalse objName,
        DetailBSFixedStringOfCharAndFalse funcName,
        nint arguments,
        nint callback)
    {
        ArgumentNullException.ThrowIfNull(objName);
        ArgumentNullException.ThrowIfNull(funcName);

        return Bindings.BSScriptInternalVirtualMachine.DispatchStaticCall(Handle, objName.Handle, funcName.Handle, arguments, callback);
    }

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::DispatchUnboundMethodCall(unsigned long long, const RE::BSTSmartPointer&lt;RE::BSScript::BoundScript, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;, const RE::detail::BSFixedString&lt;char, false&gt; &amp;, const std::function&lt;bool (RE::BSTArray&lt;RE::BSScript::Variable, RE::BSScrapArrayAllocator&gt; &amp;)&gt; &amp;, const RE::BSTSmartPointer&lt;RE::BSScript::IStackCallbackFunctor, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public bool DispatchUnboundMethodCall(
        ulong objHandle,
        nint script,
        DetailBSFixedStringOfCharAndFalse funcName,
        nint arguments,
        nint callback)
    {
        ArgumentNullException.ThrowIfNull(funcName);

        return Bindings.BSScriptInternalVirtualMachine.DispatchUnboundMethodCall(
            Handle,
            objHandle,
            script,
            funcName.Handle,
            arguments,
            callback);
    }

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::DropAllRunningData()</c></summary>
    public void DropAllRunningData() =>
        Bindings.BSScriptInternalVirtualMachine.DropAllRunningData(Handle);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::DumpEventRelayInformationToLog(const char *, unsigned long long, const RE::detail::BSFixedString&lt;char, false&gt; &amp;) const</c></summary>
    public void DumpEventRelayInformationToLog(nint logfile, ulong v, DetailBSFixedStringOfCharAndFalse @string)
    {
        ArgumentNullException.ThrowIfNull(@string);

        Bindings.BSScriptInternalVirtualMachine.DumpEventRelayInformationToLog(Handle, logfile, v, @string.Handle);
    }

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::DumpPersistenceInformationToLog(const char *, unsigned long long) const</c></summary>
    public void DumpPersistenceInformationToLog(nint logfile, ulong v) =>
        Bindings.BSScriptInternalVirtualMachine.DumpPersistenceInformationToLog(Handle, logfile, v);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::DumpRunningStacksToLog()</c></summary>
    public void DumpRunningStacksToLog() =>
        Bindings.BSScriptInternalVirtualMachine.DumpRunningStacksToLog(Handle);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::DumpStackFrameToLog(unsigned int, unsigned int, bool)</c></summary>
    public void DumpStackFrameToLog(uint v, uint bV, bool flag) =>
        Bindings.BSScriptInternalVirtualMachine.DumpStackFrameToLog(Handle, v, bV, flag);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::FindBoundObject(unsigned long long, const char *, bool, RE::BSTSmartPointer&lt;RE::BSScript::Object, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;, bool) const</c></summary>
    public bool FindBoundObject(ulong objHandle, nint objectTypeName, bool allowConst, nint attachedObj, bool exactMatch) =>
        Bindings.BSScriptInternalVirtualMachine.FindBoundObject(Handle, objHandle, objectTypeName, allowConst, attachedObj, exactMatch);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::ForEachBoundObject(unsigned long long, const std::function&lt;RE::BSContainer::ForEachResult (RE::BSScript::Object *)&gt; &amp;)</c></summary>
    public void ForEachBoundObject(ulong objHandle, nint functor) =>
        Bindings.BSScriptInternalVirtualMachine.ForEachBoundObject(Handle, objHandle, functor);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::GetArrayBySaveHandle(unsigned long long, RE::BSTSmartPointer&lt;RE::BSScript::Array, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;) const</c></summary>
    public bool GetArrayBySaveHandle(ulong handle, nint arrayPointer) =>
        Bindings.BSScriptInternalVirtualMachine.GetArrayBySaveHandle(Handle, handle, arrayPointer);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::GetBoundHandle(const RE::BSTSmartPointer&lt;RE::BSScript::Object, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;) const</c></summary>
    public ulong GetBoundHandle(nint objPtr) =>
        Bindings.BSScriptInternalVirtualMachine.GetBoundHandle(Handle, objPtr);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::GetChildStructTypes(const RE::detail::BSFixedString&lt;char, false&gt; &amp;, RE::BSTObjectArena&lt;RE::detail::BSFixedString&lt;char, false&gt;, RE::BSTObjectArenaScrapAlloc, 32&gt; &amp;) const</c></summary>
    public bool GetChildStructTypes(DetailBSFixedStringOfCharAndFalse parentObjectName, nint structTypes)
    {
        ArgumentNullException.ThrowIfNull(parentObjectName);

        return Bindings.BSScriptInternalVirtualMachine.GetChildStructTypes(Handle, parentObjectName.Handle, structTypes);
    }

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::GetErrorLogger() const</c></summary>
    public BSScriptErrorLogger GetErrorLogger()
    {
        var result = Bindings.BSScriptInternalVirtualMachine.GetErrorLogger(Handle);
        return ShareLifetime(new BSScriptErrorLogger(result));
    }

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::GetObjectBindPolicy()</c></summary>
    public BSScriptObjectBindPolicy GetObjectBindPolicy()
    {
        var result = Bindings.BSScriptInternalVirtualMachine.GetObjectBindPolicyOverload9911433672cf506a(Handle);
        return ShareLifetime(new BSScriptObjectBindPolicy(result));
    }

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::GetObjectBindPolicy() const</c></summary>
    public BSScriptObjectBindPolicy GetObjectBindPolicyReadOnly()
    {
        var result = Bindings.BSScriptInternalVirtualMachine.GetObjectBindPolicyOverload543bb62d6a9e5655(Handle);
        return ShareLifetime(new BSScriptObjectBindPolicy(result));
    }

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::GetObjectBySaveHandle(unsigned long long, RE::BSTSmartPointer&lt;RE::BSScript::Object, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;) const</c></summary>
    public bool GetObjectBySaveHandle(ulong arg0, nint objectPointer) =>
        Bindings.BSScriptInternalVirtualMachine.GetObjectBySaveHandleOverload9c84f88c6d779a0a(Handle, arg0, objectPointer);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::GetObjectBySaveHandle(unsigned long long, const RE::BSScript::TypeInfo &amp;, RE::BSTSmartPointer&lt;RE::BSScript::Object, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;) const</c></summary>
    public bool GetObjectBySaveHandle(ulong arg0, BSScriptTypeInfo TypeInfo, nint objectPointer)
    {
        ArgumentNullException.ThrowIfNull(TypeInfo);

        return Bindings.BSScriptInternalVirtualMachine.GetObjectBySaveHandleOverload182006cbfe9285fc(
            Handle,
            arg0,
            TypeInfo.Handle,
            objectPointer);
    }

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::GetObjectHandlePolicy()</c></summary>
    public BSScriptIObjectHandlePolicy GetObjectHandlePolicy()
    {
        var result = Bindings.BSScriptInternalVirtualMachine.GetObjectHandlePolicyOverload94ae50c0ac6459c7(Handle);
        return ShareLifetime(new BSScriptIObjectHandlePolicy(result));
    }

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::GetObjectHandlePolicy() const</c></summary>
    public BSScriptIObjectHandlePolicy GetObjectHandlePolicyReadOnly()
    {
        var result = Bindings.BSScriptInternalVirtualMachine.GetObjectHandlePolicyOverload38fa6b788e109014(Handle);
        return ShareLifetime(new BSScriptIObjectHandlePolicy(result));
    }

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::GetParentNativeType(const RE::detail::BSFixedString&lt;char, false&gt; &amp;, RE::BSTSmartPointer&lt;RE::BSScript::ObjectTypeInfo, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public bool GetParentNativeType(DetailBSFixedStringOfCharAndFalse childTypeName, nint parentType)
    {
        ArgumentNullException.ThrowIfNull(childTypeName);

        return Bindings.BSScriptInternalVirtualMachine.GetParentNativeType(Handle, childTypeName.Handle, parentType);
    }

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::GetPropertyValue(const RE::BSTSmartPointer&lt;RE::BSScript::Object, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;, const char *, const RE::BSTSmartPointer&lt;RE::BSScript::IStackCallbackFunctor, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public bool GetPropertyValue(nint self2, nint propName, nint callback) =>
        Bindings.BSScriptInternalVirtualMachine.GetPropertyValue(Handle, self2, propName, callback);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::GetReadableStringTable() const</c></summary>
    public nint GetReadableStringTable() =>
        Bindings.BSScriptInternalVirtualMachine.GetReadableStringTable(Handle);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::GetReadableTypeTable() const</c></summary>
    public nint GetReadableTypeTable() =>
        Bindings.BSScriptInternalVirtualMachine.GetReadableTypeTable(Handle);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::GetSaveGameVersion() const</c></summary>
    public ushort GetSaveGameVersion() =>
        Bindings.BSScriptInternalVirtualMachine.GetSaveGameVersion(Handle);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::GetSaveHandleForArray(const RE::BSScript::Array *) const</c></summary>
    public ulong GetSaveHandleForArray(BSScriptArray? Array) =>
        Bindings.BSScriptInternalVirtualMachine.GetSaveHandleForArray(Handle, Array?.Handle ?? 0);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::GetSaveHandleForObject(const RE::BSScript::Object *) const</c></summary>
    public ulong GetSaveHandleForObject(BSScriptObject? Object) =>
        Bindings.BSScriptInternalVirtualMachine.GetSaveHandleForObject(Handle, Object?.Handle ?? 0);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::GetSaveHandleForStruct(const RE::BSScript::Struct *) const</c></summary>
    public ulong GetSaveHandleForStruct(nint Struct) =>
        Bindings.BSScriptInternalVirtualMachine.GetSaveHandleForStruct(Handle, Struct);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::GetSavePatcherInterface()</c></summary>
    public BSScriptISavePatcherInterface GetSavePatcherInterface()
    {
        var result = Bindings.BSScriptInternalVirtualMachine.GetSavePatcherInterface(Handle);
        return ShareLifetime(new BSScriptISavePatcherInterface(result));
    }

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::GetScriptObjectType(const RE::detail::BSFixedString&lt;char, false&gt; &amp;, RE::BSTSmartPointer&lt;RE::BSScript::ObjectTypeInfo, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public bool GetScriptObjectType(DetailBSFixedStringOfCharAndFalse name, nint objType)
    {
        ArgumentNullException.ThrowIfNull(name);

        return Bindings.BSScriptInternalVirtualMachine.GetScriptObjectTypeOverload34f311e965a85d7b(Handle, name.Handle, objType);
    }

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::GetScriptObjectType(unsigned int, RE::BSTSmartPointer&lt;RE::BSScript::ObjectTypeInfo, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public bool GetScriptObjectType(uint typeID, nint objType) =>
        Bindings.BSScriptInternalVirtualMachine.GetScriptObjectTypeOverloadc3130d6a4cebc857(Handle, typeID, objType);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::GetScriptObjectTypeNoLoad(const RE::detail::BSFixedString&lt;char, false&gt; &amp;, RE::BSTSmartPointer&lt;RE::BSScript::ObjectTypeInfo, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;) const</c></summary>
    public bool GetScriptObjectTypeNoLoad(DetailBSFixedStringOfCharAndFalse objectTypeName, nint objType)
    {
        ArgumentNullException.ThrowIfNull(objectTypeName);

        return Bindings.BSScriptInternalVirtualMachine.GetScriptObjectTypeNoLoadOverload73799661f8a11ae5(
            Handle,
            objectTypeName.Handle,
            objType);
    }

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::GetScriptObjectTypeNoLoad(unsigned int, RE::BSTSmartPointer&lt;RE::BSScript::ObjectTypeInfo, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;) const</c></summary>
    public bool GetScriptObjectTypeNoLoad(uint typeID, nint objType) =>
        Bindings.BSScriptInternalVirtualMachine.GetScriptObjectTypeNoLoadOverloade4cfcb18e0e4085d(Handle, typeID, objType);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::GetScriptObjectsWithATypeID(RE::BSTArray&lt;RE::detail::BSFixedString&lt;char, false&gt;, RE::BSScrapArrayAllocator&gt; &amp;) const</c></summary>
    public void GetScriptObjectsWithATypeID(nint objectTypeList) =>
        Bindings.BSScriptInternalVirtualMachine.GetScriptObjectsWithATypeID(Handle, objectTypeList);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::GetScriptStructType(const RE::detail::BSFixedString&lt;char, false&gt; &amp;, RE::BSTSmartPointer&lt;RE::BSScript::StructTypeInfo, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public bool GetScriptStructType(DetailBSFixedStringOfCharAndFalse structTypeName, nint structType)
    {
        ArgumentNullException.ThrowIfNull(structTypeName);

        return Bindings.BSScriptInternalVirtualMachine.GetScriptStructType(Handle, structTypeName.Handle, structType);
    }

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::GetScriptStructTypeNoLoad(const RE::detail::BSFixedString&lt;char, false&gt; &amp;, RE::BSTSmartPointer&lt;RE::BSScript::StructTypeInfo, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;) const</c></summary>
    public bool GetScriptStructTypeNoLoad(DetailBSFixedStringOfCharAndFalse structTypeName, nint structType)
    {
        ArgumentNullException.ThrowIfNull(structTypeName);

        return Bindings.BSScriptInternalVirtualMachine.GetScriptStructTypeNoLoad(Handle, structTypeName.Handle, structType);
    }

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::GetSingleton()</c></summary>
    public static BSScriptInternalVirtualMachine? GetSingleton()
    {
        var result = Bindings.BSScriptInternalVirtualMachine.GetSingleton();
        return BSScriptInternalVirtualMachine.FromHandle(result);
    }

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::GetStackByID(unsigned int, RE::BSTSmartPointer&lt;RE::BSScript::Stack, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;) const</c></summary>
    public bool GetStackByID(uint arg0, nint stackPointer) =>
        Bindings.BSScriptInternalVirtualMachine.GetStackByID(Handle, arg0, stackPointer);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::GetStackFrame(unsigned int, unsigned int, bool, RE::detail::BSFixedString&lt;char, false&gt; &amp;)</c></summary>
    public void GetStackFrame(uint v, uint bV, bool flag, DetailBSFixedStringOfCharAndFalse identifier)
    {
        ArgumentNullException.ThrowIfNull(identifier);

        Bindings.BSScriptInternalVirtualMachine.GetStackFrame(Handle, v, bV, flag, identifier.Handle);
    }

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::GetStructBySaveHandle(unsigned long long, RE::BSTSmartPointer&lt;RE::BSScript::Struct, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;) const</c></summary>
    public bool GetStructBySaveHandle(ulong arg0, nint objectPointer) =>
        Bindings.BSScriptInternalVirtualMachine.GetStructBySaveHandle(Handle, arg0, objectPointer);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::GetTypeIDForScriptObject(const RE::detail::BSFixedString&lt;char, false&gt; &amp;, unsigned int &amp;) const</c></summary>
    public unsafe bool GetTypeIDForScriptObject(DetailBSFixedStringOfCharAndFalse objectTypeName, ref uint typeID)
    {
        ArgumentNullException.ThrowIfNull(objectTypeName);

        fixed (uint* typeIDPointer = &typeID)
        {
            return Bindings.BSScriptInternalVirtualMachine.GetTypeIDForScriptObject(Handle, objectTypeName.Handle, (nint)typeIDPointer);
        }
    }

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::GetVariableValue(const RE::BSTSmartPointer&lt;RE::BSScript::Object, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;, unsigned int, RE::BSScript::Variable &amp;) const</c></summary>
    public bool GetVariableValue(nint obj, uint varIndex, BSScriptVariable @var)
    {
        ArgumentNullException.ThrowIfNull(@var);

        return Bindings.BSScriptInternalVirtualMachine.GetVariableValueOverloade84baddb603e5941(Handle, obj, varIndex, @var.Handle);
    }

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::GetVariableValue(unsigned long long, const RE::detail::BSFixedString&lt;char, false&gt; &amp;, unsigned int, RE::BSScript::Variable &amp;) const</c></summary>
    public bool GetVariableValue(
        ulong objHandle,
        DetailBSFixedStringOfCharAndFalse scriptName,
        uint varIndex,
        BSScriptVariable @var)
    {
        ArgumentNullException.ThrowIfNull(scriptName);
        ArgumentNullException.ThrowIfNull(@var);

        return Bindings.BSScriptInternalVirtualMachine.GetVariableValueOverloada09ac70ca0b346f0(
            Handle,
            objHandle,
            scriptName.Handle,
            varIndex,
            @var.Handle);
    }

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::GetWritableStringTable()</c></summary>
    public nint GetWritableStringTable() =>
        Bindings.BSScriptInternalVirtualMachine.GetWritableStringTableOverloadf62f0da324203d81(Handle);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::GetWritableStringTable() const</c></summary>
    public nint GetWritableStringTableReadOnly() =>
        Bindings.BSScriptInternalVirtualMachine.GetWritableStringTableOverload17ce3e017ed216be(Handle);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::GetWritableTypeTable()</c></summary>
    public nint GetWritableTypeTable() =>
        Bindings.BSScriptInternalVirtualMachine.GetWritableTypeTableOverload714a41a6b8f320ee(Handle);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::GetWritableTypeTable() const</c></summary>
    public nint GetWritableTypeTableReadOnly() =>
        Bindings.BSScriptInternalVirtualMachine.GetWritableTypeTableOverload13813110d4091801(Handle);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::HandleCObjectDeletion(unsigned long long)</c></summary>
    public void HandleCObjectDeletion(ulong handle) =>
        Bindings.BSScriptInternalVirtualMachine.HandleCObjectDeletion(Handle, handle);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::HandleImplementsEvent(unsigned long long, const RE::detail::BSFixedString&lt;char, false&gt; &amp;) const</c></summary>
    public bool HandleImplementsEvent(ulong @object, DetailBSFixedStringOfCharAndFalse eventName)
    {
        ArgumentNullException.ThrowIfNull(eventName);

        return Bindings.BSScriptInternalVirtualMachine.HandleImplementsEvent(Handle, @object, eventName.Handle);
    }

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::HandleLoadedBinding(RE::BSTSmartPointer&lt;RE::BSScript::Object, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;, unsigned long long, bool)</c></summary>
    public void HandleLoadedBinding(nint objPtr, ulong handle, bool conditional) =>
        Bindings.BSScriptInternalVirtualMachine.HandleLoadedBinding(Handle, objPtr, handle, conditional);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::InitObjectProperties(RE::BSTSmartPointer&lt;RE::BSScript::Object, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;, void *, bool)</c></summary>
    public bool InitObjectProperties(nint objPtr, nint property, bool arg3) =>
        Bindings.BSScriptInternalVirtualMachine.InitObjectProperties(Handle, objPtr, property, arg3);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::IsCompletelyFrozen() const</c></summary>
    public bool IsCompletelyFrozen() =>
        Bindings.BSScriptInternalVirtualMachine.IsCompletelyFrozen(Handle);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::IsWaitingOnLatent(unsigned int) const</c></summary>
    public bool IsWaitingOnLatent(uint stackID) =>
        Bindings.BSScriptInternalVirtualMachine.IsWaitingOnLatent(Handle, stackID);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::LoadGame(const RE::BSStorage&amp;, const RE::BSScript::IHandleReaderWriter &amp;, bool &amp;, bool &amp;)</c></summary>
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
            return Bindings.BSScriptInternalVirtualMachine.LoadGame(
                Handle,
                storage.Handle,
                HandleReaderWriter.Handle,
                (nint)flagPointer,
                (nint)bFlagPointer);
        }
    }

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::MarkSaveInvalid(RE::BSStorage&amp;)</c></summary>
    public void MarkSaveInvalid(BSStorage storage)
    {
        ArgumentNullException.ThrowIfNull(storage);

        Bindings.BSScriptInternalVirtualMachine.MarkSaveInvalid(Handle, storage.Handle);
    }

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::MoveBoundObjects(unsigned long long, unsigned long long)</c></summary>
    public void MoveBoundObjects(ulong sourceHandle, ulong destHandle) =>
        Bindings.BSScriptInternalVirtualMachine.MoveBoundObjects(Handle, sourceHandle, destHandle);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::PostCachedErrorToLogger(const RE::BSScript::ICachedErrorMessage &amp;, RE::BSScript::ErrorLogger::Severity) const</c></summary>
    public void PostCachedErrorToLogger(BSScriptICachedErrorMessage errorFunctor, int severity)
    {
        ArgumentNullException.ThrowIfNull(errorFunctor);

        Bindings.BSScriptInternalVirtualMachine.PostCachedErrorToLoggerOverloaddad7f8e9505fa310(Handle, errorFunctor.Handle, severity);
    }

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::PostCachedErrorToLogger(const RE::BSScript::ICachedErrorMessage &amp;, unsigned int, RE::BSScript::ErrorLogger::Severity) const</c></summary>
    public void PostCachedErrorToLogger(BSScriptICachedErrorMessage errorFunctor, uint stackID, int severity)
    {
        ArgumentNullException.ThrowIfNull(errorFunctor);

        Bindings.BSScriptInternalVirtualMachine.PostCachedErrorToLoggerOverloadf88a40dda81017aa(
            Handle,
            errorFunctor.Handle,
            stackID,
            severity);
    }

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::RegisterForLogEvent(RE::BSTEventSink&lt;RE::BSScript::LogEvent&gt; *)</c></summary>
    public void RegisterForLogEvent(nint sink) =>
        Bindings.BSScriptInternalVirtualMachine.RegisterForLogEvent(Handle, sink);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::RegisterForStatsEvent(RE::BSTEventSink&lt;RE::BSScript::StatsEvent&gt; *)</c></summary>
    public void RegisterForStatsEvent(nint sink) =>
        Bindings.BSScriptInternalVirtualMachine.RegisterForStatsEvent(Handle, sink);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::RegisterObjectType(unsigned int, const char *)</c></summary>
    public bool RegisterObjectType(uint typeID, nint objectTypeName) =>
        Bindings.BSScriptInternalVirtualMachine.RegisterObjectType(Handle, typeID, objectTypeName);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::ReloadType(const char *)</c></summary>
    public bool ReloadType(nint objectTypeName) =>
        Bindings.BSScriptInternalVirtualMachine.ReloadType(Handle, objectTypeName);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::RemoveAllBoundObjects(unsigned long long)</c></summary>
    public void RemoveAllBoundObjects(ulong handle) =>
        Bindings.BSScriptInternalVirtualMachine.RemoveAllBoundObjects(Handle, handle);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::RemoveAllDiskLoadedBoundObjects(unsigned long long)</c></summary>
    public void RemoveAllDiskLoadedBoundObjects(ulong handle) =>
        Bindings.BSScriptInternalVirtualMachine.RemoveAllDiskLoadedBoundObjects(Handle, handle);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::RemoveAllEventRelays(const RE::BSTSmartPointer&lt;RE::BSScript::Object, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public void RemoveAllEventRelays(nint destObj) =>
        Bindings.BSScriptInternalVirtualMachine.RemoveAllEventRelays(Handle, destObj);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::RemoveEventRelay(unsigned long long, const RE::detail::BSFixedString&lt;char, false&gt; &amp;, const RE::BSTSmartPointer&lt;RE::BSScript::Object, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public void RemoveEventRelay(ulong sourceObject, DetailBSFixedStringOfCharAndFalse eventName, nint destObj)
    {
        ArgumentNullException.ThrowIfNull(eventName);

        Bindings.BSScriptInternalVirtualMachine.RemoveEventRelay(Handle, sourceObject, eventName.Handle, destObj);
    }

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::ResetAllBoundObjects(unsigned long long)</c></summary>
    public void ResetAllBoundObjects(ulong objHandle) =>
        Bindings.BSScriptInternalVirtualMachine.ResetAllBoundObjects(Handle, objHandle);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::ReturnFromLatent(unsigned int, const RE::BSScript::Variable &amp;)</c></summary>
    public void ReturnFromLatent(uint stackID, BSScriptVariable retValue)
    {
        ArgumentNullException.ThrowIfNull(retValue);

        Bindings.BSScriptInternalVirtualMachine.ReturnFromLatent(Handle, stackID, retValue.Handle);
    }

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::SaveGame(RE::BSStorage&amp;, const RE::BSScript::IHandleReaderWriter &amp;, bool)</c></summary>
    public bool SaveGame(BSStorage storage, BSScriptIHandleReaderWriter HandleReaderWriter, bool flag)
    {
        ArgumentNullException.ThrowIfNull(storage);
        ArgumentNullException.ThrowIfNull(HandleReaderWriter);

        return Bindings.BSScriptInternalVirtualMachine.SaveGame(Handle, storage.Handle, HandleReaderWriter.Handle, flag);
    }

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::SendEvent(unsigned long long, const RE::detail::BSFixedString&lt;char, false&gt; &amp;, const std::function&lt;bool (RE::BSTArray&lt;RE::BSScript::Variable, RE::BSScrapArrayAllocator&gt; &amp;)&gt; &amp;, const std::function&lt;bool (const RE::BSTSmartPointer&lt;RE::BSScript::Object&gt; &amp;)&gt; &amp;, const RE::BSTSmartPointer&lt;RE::BSScript::IStackCallbackFunctor, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public void SendEvent(
        ulong objHandle,
        DetailBSFixedStringOfCharAndFalse eventName,
        nint arguments,
        nint filter,
        nint callback)
    {
        ArgumentNullException.ThrowIfNull(eventName);

        Bindings.BSScriptInternalVirtualMachine.SendEvent(Handle, objHandle, eventName.Handle, arguments, filter, callback);
    }

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::SetCallableFromTasklets(const char *, const char *, bool)</c></summary>
    public void SetCallableFromTasklets(nint objectName, nint functionName, bool taskletCallable) =>
        Bindings.BSScriptInternalVirtualMachine.SetCallableFromTaskletsOverloadf09aaab957990ccb(
            Handle,
            objectName,
            functionName,
            taskletCallable);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::SetCallableFromTasklets(const char *, const char *, const char *, bool)</c></summary>
    public void SetCallableFromTasklets(nint objectName, nint stateName, nint functionName, bool taskletCallable) =>
        Bindings.BSScriptInternalVirtualMachine.SetCallableFromTaskletsOverload14a71f91613db1b6(
            Handle,
            objectName,
            stateName,
            functionName,
            taskletCallable);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::SetLinkedCallback(RE::BSScript::ITypeLinkedCallback *)</c></summary>
    public void SetLinkedCallback(nint typeLinkedCallback) =>
        Bindings.BSScriptInternalVirtualMachine.SetLinkedCallback(Handle, typeLinkedCallback);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::SetLoader(RE::BSScript::ILoader *)</c></summary>
    public void SetLoader(BSScriptILoader? newLoader) =>
        Bindings.BSScriptInternalVirtualMachine.SetLoader(Handle, newLoader?.Handle ?? 0);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::SetOverstressed(bool)</c></summary>
    public void SetOverstressed(bool overstressed) =>
        Bindings.BSScriptInternalVirtualMachine.SetOverstressed(Handle, overstressed);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::SetPropertyValue(const RE::BSTSmartPointer&lt;RE::BSScript::Object, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;, const char *, const RE::BSScript::Variable &amp;, const RE::BSTSmartPointer&lt;RE::BSScript::IStackCallbackFunctor, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public bool SetPropertyValue(nint self2, nint propName, BSScriptVariable newValue, nint callback)
    {
        ArgumentNullException.ThrowIfNull(newValue);

        return Bindings.BSScriptInternalVirtualMachine.SetPropertyValue(Handle, self2, propName, newValue.Handle, callback);
    }

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::SetSaveHandleForArray(const RE::BSScript::Array *, unsigned long long)</c></summary>
    public void SetSaveHandleForArray(BSScriptArray? Array, ulong arg1) =>
        Bindings.BSScriptInternalVirtualMachine.SetSaveHandleForArray(Handle, Array?.Handle ?? 0, arg1);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::SetSaveHandleForObject(const RE::BSScript::Object *, unsigned long long)</c></summary>
    public void SetSaveHandleForObject(BSScriptObject? Object, ulong arg1) =>
        Bindings.BSScriptInternalVirtualMachine.SetSaveHandleForObject(Handle, Object?.Handle ?? 0, arg1);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::SetSaveHandleForStruct(const RE::BSScript::Struct *, unsigned long long)</c></summary>
    public void SetSaveHandleForStruct(nint Struct, ulong arg1) =>
        Bindings.BSScriptInternalVirtualMachine.SetSaveHandleForStruct(Handle, Struct, arg1);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::TasksToJobs(RE::BSScript::JobList &amp;)</c></summary>
    public void TasksToJobs(nint jobList) =>
        Bindings.BSScriptInternalVirtualMachine.TasksToJobs(Handle, jobList);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::TypeCanBeBound(const RE::detail::BSFixedString&lt;char, false&gt; &amp;, unsigned long long)</c></summary>
    public void TypeCanBeBound(DetailBSFixedStringOfCharAndFalse className, ulong handle)
    {
        ArgumentNullException.ThrowIfNull(className);

        Bindings.BSScriptInternalVirtualMachine.TypeCanBeBound(Handle, className.Handle, handle);
    }

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::TypeIsValid(const RE::detail::BSFixedString&lt;char, false&gt; &amp;)</c></summary>
    public bool TypeIsValid(DetailBSFixedStringOfCharAndFalse objectTypeName)
    {
        ArgumentNullException.ThrowIfNull(objectTypeName);

        return Bindings.BSScriptInternalVirtualMachine.TypeIsValid(Handle, objectTypeName.Handle);
    }

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::UnbindObject(const RE::BSTSmartPointer&lt;RE::BSScript::Object, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public void UnbindObject(nint objPtr) =>
        Bindings.BSScriptInternalVirtualMachine.UnbindObject(Handle, objPtr);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::UnregisterForLogEvent(RE::BSTEventSink&lt;RE::BSScript::LogEvent&gt; *)</c></summary>
    public void UnregisterForLogEvent(nint sink) =>
        Bindings.BSScriptInternalVirtualMachine.UnregisterForLogEvent(Handle, sink);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::UnregisterForStatsEvent(RE::BSTEventSink&lt;RE::BSScript::StatsEvent&gt; *)</c></summary>
    public void UnregisterForStatsEvent(nint sink) =>
        Bindings.BSScriptInternalVirtualMachine.UnregisterForStatsEvent(Handle, sink);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::Update(float)</c></summary>
    public void Update(float updateBudget) =>
        Bindings.BSScriptInternalVirtualMachine.Update(Handle, updateBudget);

    /// <summary><c>RE::BSScript::Internal::VirtualMachine::UpdateTasklets(float)</c></summary>
    public void UpdateTasklets(float updateBudget) =>
        Bindings.BSScriptInternalVirtualMachine.UpdateTasklets(Handle, updateBudget);

    /// <summary>Enables SDK notifications from this live source. Call on its notifying thread.</summary>
    public void ObserveBSScriptStatsEvent() =>
        Events.BSScriptStatsEvent.ObserveBSScriptInternalVirtualMachine(Handle);
}
