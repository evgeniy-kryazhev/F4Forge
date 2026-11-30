namespace F4Forge.Scripting;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::BSScript::IVirtualMachine</c>.</summary>
public sealed class BSScriptIVirtualMachine : CommonLibObject
{
    internal BSScriptIVirtualMachine(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSScriptIVirtualMachine? FromHandle(nint address) => address == 0 ? null : new BSScriptIVirtualMachine(address);

    /// <summary><c>RE::BSScript::IVirtualMachine::AddEventRelay(unsigned long long, const RE::detail::BSFixedString&lt;char, false&gt; &amp;, const RE::BSTSmartPointer&lt;RE::BSScript::Object, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public bool AddEventRelay(ulong sourceObject, DetailBSFixedStringOfCharAndFalse eventName, nint destObj)
    {
        ArgumentNullException.ThrowIfNull(eventName);

        return Bindings.BSScriptIVirtualMachine.AddEventRelay(Handle, sourceObject, eventName.Handle, destObj);
    }

    /// <summary><c>RE::BSScript::IVirtualMachine::BindNativeMethod(RE::BSScript::IFunction *)</c></summary>
    public bool BindNativeMethod(BSScriptIFunction? function) =>
        Bindings.BSScriptIVirtualMachine.BindNativeMethod(Handle, function?.Handle ?? 0);

    /// <summary><c>RE::BSScript::IVirtualMachine::CalculateFullReloadList(const RE::BSTScatterTable&lt;RE::BSCRC32&lt;RE::detail::BSFixedString&lt;char, false&gt;&gt;, std::equal_to&lt;RE::detail::BSFixedString&lt;char, false&gt;&gt;, RE::BSTSetTraits&lt;RE::detail::BSFixedString&lt;char, false&gt;&gt;, RE::BSTScatterTableHeapAllocator&gt; &amp;, RE::BSTObjectArena&lt;RE::detail::BSFixedString&lt;char, false&gt;, RE::BSTObjectArenaScrapAlloc, 32&gt; &amp;) const</c></summary>
    public void CalculateFullReloadList(nint scriptSet, nint scriptList) =>
        Bindings.BSScriptIVirtualMachine.CalculateFullReloadList(Handle, scriptSet, scriptList);

    /// <summary><c>RE::BSScript::IVirtualMachine::CastObject(const RE::BSTSmartPointer&lt;RE::BSScript::Object, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;, const RE::BSTSmartPointer&lt;RE::BSScript::ObjectTypeInfo, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;, RE::BSTSmartPointer&lt;RE::BSScript::Object, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public bool CastObject(nint sourceObj, nint targetType, nint castedObj) =>
        Bindings.BSScriptIVirtualMachine.CastObject(Handle, sourceObj, targetType, castedObj);

    /// <summary><c>RE::BSScript::IVirtualMachine::CreateArray(RE::BSScript::TypeInfo::RawType, const RE::detail::BSFixedString&lt;char, false&gt; &amp;, unsigned int, RE::BSTSmartPointer&lt;RE::BSScript::Array, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public bool CreateArray(
        uint elementType,
        DetailBSFixedStringOfCharAndFalse elementObjectTypeName,
        uint elementCount,
        nint newArray)
    {
        ArgumentNullException.ThrowIfNull(elementObjectTypeName);

        return Bindings.BSScriptIVirtualMachine.CreateArrayOverload37cca6c4e1c937b2(
            Handle,
            elementType,
            elementObjectTypeName.Handle,
            elementCount,
            newArray);
    }

    /// <summary><c>RE::BSScript::IVirtualMachine::CreateArray(const RE::BSScript::TypeInfo &amp;, unsigned int, RE::BSTSmartPointer&lt;RE::BSScript::Array, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public bool CreateArray(BSScriptTypeInfo type, uint elementCount, nint newArray)
    {
        ArgumentNullException.ThrowIfNull(type);

        return Bindings.BSScriptIVirtualMachine.CreateArrayOverloadfca5673c730cc0a5(Handle, type.Handle, elementCount, newArray);
    }

    /// <summary><c>RE::BSScript::IVirtualMachine::CreateObject(const RE::detail::BSFixedString&lt;char, false&gt; &amp;, RE::BSTSmartPointer&lt;RE::BSScript::Object, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public bool CreateObject(DetailBSFixedStringOfCharAndFalse objectTypeName, nint newObj)
    {
        ArgumentNullException.ThrowIfNull(objectTypeName);

        return Bindings.BSScriptIVirtualMachine.CreateObjectOverloadd963443fb4cc5eb1(Handle, objectTypeName.Handle, newObj);
    }

    /// <summary><c>RE::BSScript::IVirtualMachine::CreateObject(const RE::detail::BSFixedString&lt;char, false&gt; &amp;, const RE::BSTScatterTable&lt;RE::BSCRC32&lt;RE::detail::BSFixedString&lt;char, false&gt;&gt;, std::equal_to&lt;RE::detail::BSFixedString&lt;char, false&gt;&gt;, RE::BSTScatterTableTraits&lt;RE::detail::BSFixedString&lt;char, false&gt;, RE::BSScript::Variable&gt;, RE::BSTScatterTableScrapAllocator&gt; &amp;, RE::BSTSmartPointer&lt;RE::BSScript::Object, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public bool CreateObject(DetailBSFixedStringOfCharAndFalse objectTypeName, nint properties, nint newObj)
    {
        ArgumentNullException.ThrowIfNull(objectTypeName);

        return Bindings.BSScriptIVirtualMachine.CreateObjectOverload188e4196d977ded9(Handle, objectTypeName.Handle, properties, newObj);
    }

    /// <summary><c>RE::BSScript::IVirtualMachine::CreateStruct(const RE::detail::BSFixedString&lt;char, false&gt; &amp;, RE::BSTSmartPointer&lt;RE::BSScript::Struct, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public bool CreateStruct(DetailBSFixedStringOfCharAndFalse structTypeName, nint newStruct)
    {
        ArgumentNullException.ThrowIfNull(structTypeName);

        return Bindings.BSScriptIVirtualMachine.CreateStruct(Handle, structTypeName.Handle, newStruct);
    }

    /// <summary><c>RE::BSScript::IVirtualMachine::DispatchMethodCall(const RE::BSTSmartPointer&lt;RE::BSScript::Object, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;, const RE::detail::BSFixedString&lt;char, false&gt; &amp;, const std::function&lt;bool (RE::BSTArray&lt;RE::BSScript::Variable, RE::BSScrapArrayAllocator&gt; &amp;)&gt; &amp;, const RE::BSTSmartPointer&lt;RE::BSScript::IStackCallbackFunctor, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public bool DispatchMethodCallOverload9251c6eb7353bef(
        nint self2,
        DetailBSFixedStringOfCharAndFalse funcName,
        nint arguments,
        nint callback)
    {
        ArgumentNullException.ThrowIfNull(funcName);

        return Bindings.BSScriptIVirtualMachine.DispatchMethodCallOverloadb0751689ec8a7b3d(
            Handle,
            self2,
            funcName.Handle,
            arguments,
            callback);
    }

    /// <summary><c>RE::BSScript::IVirtualMachine::DispatchMethodCall(unsigned long long, const RE::detail::BSFixedString&lt;char, false&gt; &amp;, const RE::detail::BSFixedString&lt;char, false&gt; &amp;, const std::function&lt;bool (RE::BSTArray&lt;RE::BSScript::Variable, RE::BSScrapArrayAllocator&gt; &amp;)&gt; &amp;, const RE::BSTSmartPointer&lt;RE::BSScript::IStackCallbackFunctor, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public bool DispatchMethodCall(
        ulong objHandle,
        DetailBSFixedStringOfCharAndFalse objName,
        DetailBSFixedStringOfCharAndFalse funcName,
        nint arguments,
        nint callback)
    {
        ArgumentNullException.ThrowIfNull(objName);
        ArgumentNullException.ThrowIfNull(funcName);

        return Bindings.BSScriptIVirtualMachine.DispatchMethodCallOverload8cf94a85d22fdf9d(
            Handle,
            objHandle,
            objName.Handle,
            funcName.Handle,
            arguments,
            callback);
    }

    /// <summary><c>RE::BSScript::IVirtualMachine::DispatchStaticCall(const RE::detail::BSFixedString&lt;char, false&gt; &amp;, const RE::detail::BSFixedString&lt;char, false&gt; &amp;, const std::function&lt;bool (RE::BSTArray&lt;RE::BSScript::Variable, RE::BSScrapArrayAllocator&gt; &amp;)&gt; &amp;, const RE::BSTSmartPointer&lt;RE::BSScript::IStackCallbackFunctor, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public bool DispatchStaticCall(
        DetailBSFixedStringOfCharAndFalse objName,
        DetailBSFixedStringOfCharAndFalse funcName,
        nint arguments,
        nint callback)
    {
        ArgumentNullException.ThrowIfNull(objName);
        ArgumentNullException.ThrowIfNull(funcName);

        return Bindings.BSScriptIVirtualMachine.DispatchStaticCall(Handle, objName.Handle, funcName.Handle, arguments, callback);
    }

    /// <summary><c>RE::BSScript::IVirtualMachine::DispatchUnboundMethodCall(unsigned long long, const RE::BSTSmartPointer&lt;RE::BSScript::BoundScript, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;, const RE::detail::BSFixedString&lt;char, false&gt; &amp;, const std::function&lt;bool (RE::BSTArray&lt;RE::BSScript::Variable, RE::BSScrapArrayAllocator&gt; &amp;)&gt; &amp;, const RE::BSTSmartPointer&lt;RE::BSScript::IStackCallbackFunctor, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public bool DispatchUnboundMethodCall(
        ulong objHandle,
        nint script,
        DetailBSFixedStringOfCharAndFalse funcName,
        nint arguments,
        nint callback)
    {
        ArgumentNullException.ThrowIfNull(funcName);

        return Bindings.BSScriptIVirtualMachine.DispatchUnboundMethodCall(
            Handle,
            objHandle,
            script,
            funcName.Handle,
            arguments,
            callback);
    }

    /// <summary><c>RE::BSScript::IVirtualMachine::FindBoundObject(unsigned long long, const char *, bool, RE::BSTSmartPointer&lt;RE::BSScript::Object, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;, bool) const</c></summary>
    public bool FindBoundObject(ulong objHandle, nint objectTypeName, bool allowConst, nint attachedObj, bool exactMatch) =>
        Bindings.BSScriptIVirtualMachine.FindBoundObject(Handle, objHandle, objectTypeName, allowConst, attachedObj, exactMatch);

    /// <summary><c>RE::BSScript::IVirtualMachine::ForEachBoundObject(unsigned long long, const std::function&lt;RE::BSContainer::ForEachResult (RE::BSScript::Object *)&gt; &amp;)</c></summary>
    public void ForEachBoundObject(ulong objHandle, nint functor) =>
        Bindings.BSScriptIVirtualMachine.ForEachBoundObject(Handle, objHandle, functor);

    /// <summary><c>RE::BSScript::IVirtualMachine::GetChildStructTypes(const RE::detail::BSFixedString&lt;char, false&gt; &amp;, RE::BSTObjectArena&lt;RE::detail::BSFixedString&lt;char, false&gt;, RE::BSTObjectArenaScrapAlloc, 32&gt; &amp;) const</c></summary>
    public bool GetChildStructTypes(DetailBSFixedStringOfCharAndFalse parentObjectName, nint structTypes)
    {
        ArgumentNullException.ThrowIfNull(parentObjectName);

        return Bindings.BSScriptIVirtualMachine.GetChildStructTypes(Handle, parentObjectName.Handle, structTypes);
    }

    /// <summary><c>RE::BSScript::IVirtualMachine::GetErrorLogger() const</c></summary>
    public BSScriptErrorLogger GetErrorLogger()
    {
        var result = Bindings.BSScriptIVirtualMachine.GetErrorLogger(Handle);
        return ShareLifetime(new BSScriptErrorLogger(result));
    }

    /// <summary><c>RE::BSScript::IVirtualMachine::GetObjectBindPolicy()</c></summary>
    public BSScriptObjectBindPolicy GetObjectBindPolicy()
    {
        var result = Bindings.BSScriptIVirtualMachine.GetObjectBindPolicyOverload26ae274a26d28be4(Handle);
        return ShareLifetime(new BSScriptObjectBindPolicy(result));
    }

    /// <summary><c>RE::BSScript::IVirtualMachine::GetObjectBindPolicy() const</c></summary>
    public BSScriptObjectBindPolicy GetObjectBindPolicyReadOnly()
    {
        var result = Bindings.BSScriptIVirtualMachine.GetObjectBindPolicyOverload4860019f42291a4f(Handle);
        return ShareLifetime(new BSScriptObjectBindPolicy(result));
    }

    /// <summary><c>RE::BSScript::IVirtualMachine::GetObjectHandlePolicy()</c></summary>
    public BSScriptIObjectHandlePolicy GetObjectHandlePolicyOverload78e09e15c83132d()
    {
        var result = Bindings.BSScriptIVirtualMachine.GetObjectHandlePolicyOverload78e09e15c83132d(Handle);
        return ShareLifetime(new BSScriptIObjectHandlePolicy(result));
    }

    /// <summary><c>RE::BSScript::IVirtualMachine::GetObjectHandlePolicy() const</c></summary>
    public BSScriptIObjectHandlePolicy GetObjectHandlePolicy()
    {
        var result = Bindings.BSScriptIVirtualMachine.GetObjectHandlePolicyOverloadbc85de8fe290eee2(Handle);
        return ShareLifetime(new BSScriptIObjectHandlePolicy(result));
    }

    /// <summary><c>RE::BSScript::IVirtualMachine::GetParentNativeType(const RE::detail::BSFixedString&lt;char, false&gt; &amp;, RE::BSTSmartPointer&lt;RE::BSScript::ObjectTypeInfo, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public bool GetParentNativeType(DetailBSFixedStringOfCharAndFalse childTypeName, nint parentType)
    {
        ArgumentNullException.ThrowIfNull(childTypeName);

        return Bindings.BSScriptIVirtualMachine.GetParentNativeType(Handle, childTypeName.Handle, parentType);
    }

    /// <summary><c>RE::BSScript::IVirtualMachine::GetPropertyValue(const RE::BSTSmartPointer&lt;RE::BSScript::Object, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;, const char *, const RE::BSTSmartPointer&lt;RE::BSScript::IStackCallbackFunctor, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public bool GetPropertyValue(nint self2, nint propName, nint callback) =>
        Bindings.BSScriptIVirtualMachine.GetPropertyValue(Handle, self2, propName, callback);

    /// <summary><c>RE::BSScript::IVirtualMachine::GetSavePatcherInterface()</c></summary>
    public BSScriptISavePatcherInterface GetSavePatcherInterface()
    {
        var result = Bindings.BSScriptIVirtualMachine.GetSavePatcherInterface(Handle);
        return ShareLifetime(new BSScriptISavePatcherInterface(result));
    }

    /// <summary><c>RE::BSScript::IVirtualMachine::GetScriptObjectType(const RE::detail::BSFixedString&lt;char, false&gt; &amp;, RE::BSTSmartPointer&lt;RE::BSScript::ObjectTypeInfo, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public bool GetScriptObjectType(DetailBSFixedStringOfCharAndFalse name, nint objType)
    {
        ArgumentNullException.ThrowIfNull(name);

        return Bindings.BSScriptIVirtualMachine.GetScriptObjectTypeOverloadc7036441255c2274(Handle, name.Handle, objType);
    }

    /// <summary><c>RE::BSScript::IVirtualMachine::GetScriptObjectType(unsigned int, RE::BSTSmartPointer&lt;RE::BSScript::ObjectTypeInfo, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public bool GetScriptObjectType(uint typeID, nint objType) =>
        Bindings.BSScriptIVirtualMachine.GetScriptObjectTypeOverload8d1fd3474818ce26(Handle, typeID, objType);

    /// <summary><c>RE::BSScript::IVirtualMachine::GetScriptObjectTypeNoLoad(const RE::detail::BSFixedString&lt;char, false&gt; &amp;, RE::BSTSmartPointer&lt;RE::BSScript::ObjectTypeInfo, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;) const</c></summary>
    public bool GetScriptObjectTypeNoLoad(DetailBSFixedStringOfCharAndFalse objectTypeName, nint objType)
    {
        ArgumentNullException.ThrowIfNull(objectTypeName);

        return Bindings.BSScriptIVirtualMachine.GetScriptObjectTypeNoLoadOverload2f455a0b22ce9a14(
            Handle,
            objectTypeName.Handle,
            objType);
    }

    /// <summary><c>RE::BSScript::IVirtualMachine::GetScriptObjectTypeNoLoad(unsigned int, RE::BSTSmartPointer&lt;RE::BSScript::ObjectTypeInfo, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;) const</c></summary>
    public bool GetScriptObjectTypeNoLoadOverload89c8a3f0d493a0f(uint typeID, nint objType) =>
        Bindings.BSScriptIVirtualMachine.GetScriptObjectTypeNoLoadOverloadf341a5f388491d02(Handle, typeID, objType);

    /// <summary><c>RE::BSScript::IVirtualMachine::GetScriptObjectsWithATypeID(RE::BSTArray&lt;RE::detail::BSFixedString&lt;char, false&gt;, RE::BSScrapArrayAllocator&gt; &amp;) const</c></summary>
    public void GetScriptObjectsWithATypeID(nint objectTypeList) =>
        Bindings.BSScriptIVirtualMachine.GetScriptObjectsWithATypeID(Handle, objectTypeList);

    /// <summary><c>RE::BSScript::IVirtualMachine::GetScriptStructType(const RE::detail::BSFixedString&lt;char, false&gt; &amp;, RE::BSTSmartPointer&lt;RE::BSScript::StructTypeInfo, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public bool GetScriptStructType(DetailBSFixedStringOfCharAndFalse structTypeName, nint structType)
    {
        ArgumentNullException.ThrowIfNull(structTypeName);

        return Bindings.BSScriptIVirtualMachine.GetScriptStructType(Handle, structTypeName.Handle, structType);
    }

    /// <summary><c>RE::BSScript::IVirtualMachine::GetScriptStructTypeNoLoad(const RE::detail::BSFixedString&lt;char, false&gt; &amp;, RE::BSTSmartPointer&lt;RE::BSScript::StructTypeInfo, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;) const</c></summary>
    public bool GetScriptStructTypeNoLoad(DetailBSFixedStringOfCharAndFalse structTypeName, nint structType)
    {
        ArgumentNullException.ThrowIfNull(structTypeName);

        return Bindings.BSScriptIVirtualMachine.GetScriptStructTypeNoLoad(Handle, structTypeName.Handle, structType);
    }

    /// <summary><c>RE::BSScript::IVirtualMachine::GetTypeIDForScriptObject(const RE::detail::BSFixedString&lt;char, false&gt; &amp;, unsigned int &amp;) const</c></summary>
    public unsafe bool GetTypeIDForScriptObject(DetailBSFixedStringOfCharAndFalse objectTypeName, ref uint typeID)
    {
        ArgumentNullException.ThrowIfNull(objectTypeName);

        fixed (uint* typeIDPointer = &typeID)
        {
            return Bindings.BSScriptIVirtualMachine.GetTypeIDForScriptObject(Handle, objectTypeName.Handle, (nint)typeIDPointer);
        }
    }

    /// <summary><c>RE::BSScript::IVirtualMachine::GetVariableValue(const RE::BSTSmartPointer&lt;RE::BSScript::Object, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;, unsigned int, RE::BSScript::Variable &amp;) const</c></summary>
    public bool GetVariableValue(nint obj, uint varIndex, BSScriptVariable @var)
    {
        ArgumentNullException.ThrowIfNull(@var);

        return Bindings.BSScriptIVirtualMachine.GetVariableValueOverload854261accdb0e6d4(Handle, obj, varIndex, @var.Handle);
    }

    /// <summary><c>RE::BSScript::IVirtualMachine::GetVariableValue(unsigned long long, const RE::detail::BSFixedString&lt;char, false&gt; &amp;, unsigned int, RE::BSScript::Variable &amp;) const</c></summary>
    public bool GetVariableValue(
        ulong objHandle,
        DetailBSFixedStringOfCharAndFalse scriptName,
        uint varIndex,
        BSScriptVariable @var)
    {
        ArgumentNullException.ThrowIfNull(scriptName);
        ArgumentNullException.ThrowIfNull(@var);

        return Bindings.BSScriptIVirtualMachine.GetVariableValueOverload65ddff9930362028(
            Handle,
            objHandle,
            scriptName.Handle,
            varIndex,
            @var.Handle);
    }

    /// <summary><c>RE::BSScript::IVirtualMachine::HandleImplementsEvent(unsigned long long, const RE::detail::BSFixedString&lt;char, false&gt; &amp;) const</c></summary>
    public bool HandleImplementsEvent(ulong @object, DetailBSFixedStringOfCharAndFalse eventName)
    {
        ArgumentNullException.ThrowIfNull(eventName);

        return Bindings.BSScriptIVirtualMachine.HandleImplementsEvent(Handle, @object, eventName.Handle);
    }

    /// <summary><c>RE::BSScript::IVirtualMachine::IsCompletelyFrozen() const</c></summary>
    public bool IsCompletelyFrozen() =>
        Bindings.BSScriptIVirtualMachine.IsCompletelyFrozen(Handle);

    /// <summary><c>RE::BSScript::IVirtualMachine::IsWaitingOnLatent(unsigned int) const</c></summary>
    public bool IsWaitingOnLatent(uint stackID) =>
        Bindings.BSScriptIVirtualMachine.IsWaitingOnLatent(Handle, stackID);

    /// <summary><c>RE::BSScript::IVirtualMachine::MoveBoundObjects(unsigned long long, unsigned long long)</c></summary>
    public void MoveBoundObjects(ulong sourceHandle, ulong destHandle) =>
        Bindings.BSScriptIVirtualMachine.MoveBoundObjects(Handle, sourceHandle, destHandle);

    /// <summary><c>RE::BSScript::IVirtualMachine::PostCachedErrorToLogger(const RE::BSScript::ICachedErrorMessage &amp;, RE::BSScript::ErrorLogger::Severity) const</c></summary>
    public void PostCachedErrorToLogger(BSScriptICachedErrorMessage errorFunctor, int severity)
    {
        ArgumentNullException.ThrowIfNull(errorFunctor);

        Bindings.BSScriptIVirtualMachine.PostCachedErrorToLoggerOverload1866d4dac81ee72a(Handle, errorFunctor.Handle, severity);
    }

    /// <summary><c>RE::BSScript::IVirtualMachine::PostCachedErrorToLogger(const RE::BSScript::ICachedErrorMessage &amp;, unsigned int, RE::BSScript::ErrorLogger::Severity) const</c></summary>
    public void PostCachedErrorToLogger(BSScriptICachedErrorMessage errorFunctor, uint stackID, int severity)
    {
        ArgumentNullException.ThrowIfNull(errorFunctor);

        Bindings.BSScriptIVirtualMachine.PostCachedErrorToLoggerOverloadd792f1761c5fc6a8(
            Handle,
            errorFunctor.Handle,
            stackID,
            severity);
    }

    /// <summary><c>RE::BSScript::IVirtualMachine::PostError(std::basic_string_view&lt;char, std::char_traits&lt;char&gt;&gt;, unsigned int, RE::BSScript::ErrorLogger::Severity)</c></summary>
    public void PostError(nint msg, uint stackID, int severity) =>
        Bindings.BSScriptIVirtualMachine.PostError(Handle, msg, stackID, severity);

    /// <summary><c>RE::BSScript::IVirtualMachine::RegisterForLogEvent(RE::BSTEventSink&lt;RE::BSScript::LogEvent&gt; *)</c></summary>
    public void RegisterForLogEvent(nint sink) =>
        Bindings.BSScriptIVirtualMachine.RegisterForLogEvent(Handle, sink);

    /// <summary><c>RE::BSScript::IVirtualMachine::RegisterForStatsEvent(RE::BSTEventSink&lt;RE::BSScript::StatsEvent&gt; *)</c></summary>
    public void RegisterForStatsEvent(nint sink) =>
        Bindings.BSScriptIVirtualMachine.RegisterForStatsEvent(Handle, sink);

    /// <summary><c>RE::BSScript::IVirtualMachine::RegisterObjectType(unsigned int, const char *)</c></summary>
    public bool RegisterObjectType(uint typeID, nint objectTypeName) =>
        Bindings.BSScriptIVirtualMachine.RegisterObjectType(Handle, typeID, objectTypeName);

    /// <summary><c>RE::BSScript::IVirtualMachine::ReloadType(const char *)</c></summary>
    public bool ReloadType(nint objectTypeName) =>
        Bindings.BSScriptIVirtualMachine.ReloadType(Handle, objectTypeName);

    /// <summary><c>RE::BSScript::IVirtualMachine::RemoveAllEventRelays(const RE::BSTSmartPointer&lt;RE::BSScript::Object, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public void RemoveAllEventRelays(nint destObj) =>
        Bindings.BSScriptIVirtualMachine.RemoveAllEventRelays(Handle, destObj);

    /// <summary><c>RE::BSScript::IVirtualMachine::RemoveEventRelay(unsigned long long, const RE::detail::BSFixedString&lt;char, false&gt; &amp;, const RE::BSTSmartPointer&lt;RE::BSScript::Object, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public void RemoveEventRelay(ulong sourceObject, DetailBSFixedStringOfCharAndFalse eventName, nint destObj)
    {
        ArgumentNullException.ThrowIfNull(eventName);

        Bindings.BSScriptIVirtualMachine.RemoveEventRelay(Handle, sourceObject, eventName.Handle, destObj);
    }

    /// <summary><c>RE::BSScript::IVirtualMachine::ResetAllBoundObjects(unsigned long long)</c></summary>
    public void ResetAllBoundObjects(ulong objHandle) =>
        Bindings.BSScriptIVirtualMachine.ResetAllBoundObjects(Handle, objHandle);

    /// <summary><c>RE::BSScript::IVirtualMachine::ReturnFromLatent(unsigned int, const RE::BSScript::Variable &amp;)</c></summary>
    public void ReturnFromLatent(uint stackID, BSScriptVariable retValue)
    {
        ArgumentNullException.ThrowIfNull(retValue);

        Bindings.BSScriptIVirtualMachine.ReturnFromLatent(Handle, stackID, retValue.Handle);
    }

    /// <summary><c>RE::BSScript::IVirtualMachine::SendEvent(unsigned long long, const RE::detail::BSFixedString&lt;char, false&gt; &amp;, const std::function&lt;bool (RE::BSTArray&lt;RE::BSScript::Variable, RE::BSScrapArrayAllocator&gt; &amp;)&gt; &amp;, const std::function&lt;bool (const RE::BSTSmartPointer&lt;RE::BSScript::Object&gt; &amp;)&gt; &amp;, const RE::BSTSmartPointer&lt;RE::BSScript::IStackCallbackFunctor, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public void SendEvent(
        ulong objHandle,
        DetailBSFixedStringOfCharAndFalse eventName,
        nint arguments,
        nint filter,
        nint callback)
    {
        ArgumentNullException.ThrowIfNull(eventName);

        Bindings.BSScriptIVirtualMachine.SendEvent(Handle, objHandle, eventName.Handle, arguments, filter, callback);
    }

    /// <summary><c>RE::BSScript::IVirtualMachine::SetCallableFromTasklets(const char *, const char *, bool)</c></summary>
    public void SetCallableFromTasklets(nint objectName, nint functionName, bool taskletCallable) =>
        Bindings.BSScriptIVirtualMachine.SetCallableFromTaskletsOverload3f56d07ff2e992cb(
            Handle,
            objectName,
            functionName,
            taskletCallable);

    /// <summary><c>RE::BSScript::IVirtualMachine::SetCallableFromTasklets(const char *, const char *, const char *, bool)</c></summary>
    public void SetCallableFromTaskletsOverloada54b9743d28ef20(
        nint objectName,
        nint stateName,
        nint functionName,
        bool taskletCallable) =>
        Bindings.BSScriptIVirtualMachine.SetCallableFromTaskletsOverloadb9530935d1994c4c(
            Handle,
            objectName,
            stateName,
            functionName,
            taskletCallable);

    /// <summary><c>RE::BSScript::IVirtualMachine::SetLinkedCallback(RE::BSScript::ITypeLinkedCallback *)</c></summary>
    public void SetLinkedCallback(nint typeLinkedCallback) =>
        Bindings.BSScriptIVirtualMachine.SetLinkedCallback(Handle, typeLinkedCallback);

    /// <summary><c>RE::BSScript::IVirtualMachine::SetLoader(RE::BSScript::ILoader *)</c></summary>
    public void SetLoader(BSScriptILoader? newLoader) =>
        Bindings.BSScriptIVirtualMachine.SetLoader(Handle, newLoader?.Handle ?? 0);

    /// <summary><c>RE::BSScript::IVirtualMachine::SetOverstressed(bool)</c></summary>
    public void SetOverstressed(bool overstressed) =>
        Bindings.BSScriptIVirtualMachine.SetOverstressed(Handle, overstressed);

    /// <summary><c>RE::BSScript::IVirtualMachine::SetPropertyValue(const RE::BSTSmartPointer&lt;RE::BSScript::Object, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;, const char *, const RE::BSScript::Variable &amp;, const RE::BSTSmartPointer&lt;RE::BSScript::IStackCallbackFunctor, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public bool SetPropertyValue(nint self2, nint propName, BSScriptVariable newValue, nint callback)
    {
        ArgumentNullException.ThrowIfNull(newValue);

        return Bindings.BSScriptIVirtualMachine.SetPropertyValue(Handle, self2, propName, newValue.Handle, callback);
    }

    /// <summary><c>RE::BSScript::IVirtualMachine::TasksToJobs(RE::BSScript::JobList &amp;)</c></summary>
    public void TasksToJobs(nint jobList) =>
        Bindings.BSScriptIVirtualMachine.TasksToJobs(Handle, jobList);

    /// <summary><c>RE::BSScript::IVirtualMachine::TypeIsValid(const RE::detail::BSFixedString&lt;char, false&gt; &amp;)</c></summary>
    public bool TypeIsValid(DetailBSFixedStringOfCharAndFalse objectTypeName)
    {
        ArgumentNullException.ThrowIfNull(objectTypeName);

        return Bindings.BSScriptIVirtualMachine.TypeIsValid(Handle, objectTypeName.Handle);
    }

    /// <summary><c>RE::BSScript::IVirtualMachine::UnregisterForLogEvent(RE::BSTEventSink&lt;RE::BSScript::LogEvent&gt; *)</c></summary>
    public void UnregisterForLogEvent(nint sink) =>
        Bindings.BSScriptIVirtualMachine.UnregisterForLogEvent(Handle, sink);

    /// <summary><c>RE::BSScript::IVirtualMachine::UnregisterForStatsEvent(RE::BSTEventSink&lt;RE::BSScript::StatsEvent&gt; *)</c></summary>
    public void UnregisterForStatsEvent(nint sink) =>
        Bindings.BSScriptIVirtualMachine.UnregisterForStatsEvent(Handle, sink);

    /// <summary><c>RE::BSScript::IVirtualMachine::Update(float)</c></summary>
    public void Update(float updateBudget) =>
        Bindings.BSScriptIVirtualMachine.Update(Handle, updateBudget);

    /// <summary><c>RE::BSScript::IVirtualMachine::UpdateTasklets(float)</c></summary>
    public void UpdateTasklets(float updateBudget) =>
        Bindings.BSScriptIVirtualMachine.UpdateTasklets(Handle, updateBudget);
}
