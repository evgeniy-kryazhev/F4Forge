namespace F4Forge.Scaleform.Movies;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Scaleform.Memory;
using F4Forge.Scaleform.Runtime;
using F4Forge.Scaleform.Values;

/// <summary>Borrowed view of <c>Scaleform::GFx::ASMovieRootBase</c>.</summary>
public sealed class GFxASMovieRootBase : CommonLibObject
{
    internal GFxASMovieRootBase(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static GFxASMovieRootBase? FromHandle(nint address) => address == 0 ? null : new GFxASMovieRootBase(address);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::AdvanceFrame(bool)</c></summary>
    public void AdvanceFrame(bool nextFrame) =>
        Bindings.Scaleform.GFxASMovieRootBase.AdvanceFrame(Handle, nextFrame);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::BroadcastGeolocationStatusEvent(const Scaleform::GFx::EventId *)</c></summary>
    public void BroadcastGeolocationStatusEvent(nint id) =>
        Bindings.Scaleform.GFxASMovieRootBase.BroadcastGeolocationStatusEvent(Handle, id);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::ChangeMouseCursorType(unsigned int, unsigned int)</c></summary>
    public void ChangeMouseCursorType(uint mouseIdx, uint newCursorType) =>
        Bindings.Scaleform.GFxASMovieRootBase.ChangeMouseCursorType(Handle, mouseIdx, newCursorType);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::CheckAvm()</c></summary>
    public bool CheckAvm() =>
        Bindings.Scaleform.GFxASMovieRootBase.CheckAvm(Handle);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::ClearDisplayList()</c></summary>
    public void ClearDisplayList() =>
        Bindings.Scaleform.GFxASMovieRootBase.ClearDisplayList(Handle);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::CreateArray(Scaleform::GFx::Value *)</c></summary>
    public void CreateArray(GFxValue? value) =>
        Bindings.Scaleform.GFxASMovieRootBase.CreateArray(Handle, value?.Handle ?? 0);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::CreateFunction(Scaleform::GFx::Value *, Scaleform::GFx::FunctionHandler *, void *)</c></summary>
    public void CreateFunction(GFxValue? value, GFxFunctionHandler? fc, nint userData) =>
        Bindings.Scaleform.GFxASMovieRootBase.CreateFunction(Handle, value?.Handle ?? 0, fc?.Handle ?? 0, userData);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::CreateMovieDefRootNode(Scaleform::MemoryHeap *, Scaleform::GFx::MovieDefImpl *, bool)</c></summary>
    public nint CreateMovieDefRootNode(MemoryHeap? heap, nint defImpl, bool importFlag) =>
        Bindings.Scaleform.GFxASMovieRootBase.CreateMovieDefRootNode(Handle, heap?.Handle ?? 0, defImpl, importFlag);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::CreateObject(Scaleform::GFx::Value *, const char *, const Scaleform::GFx::Value *, unsigned int)</c></summary>
    /// <remarks>Pass the address of a contiguous array of numArgs native GFx values, or zero for an empty array.</remarks>
    public void CreateObject(GFxValue? value, nint className, nint arguments, uint numArgs) =>
        Bindings.Scaleform.GFxASMovieRootBase.CreateObject(Handle, value?.Handle ?? 0, className, arguments, numArgs);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::CreateString(Scaleform::GFx::Value *, const char *)</c></summary>
    public void CreateString(GFxValue? value, nint @string) =>
        Bindings.Scaleform.GFxASMovieRootBase.CreateString(Handle, value?.Handle ?? 0, @string);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::CreateStringW(Scaleform::GFx::Value *, const wchar_t *)</c></summary>
    public void CreateStringW(GFxValue? value, nint @string) =>
        Bindings.Scaleform.GFxASMovieRootBase.CreateStringW(Handle, value?.Handle ?? 0, @string);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::DoActions()</c></summary>
    public void DoActions() =>
        Bindings.Scaleform.GFxASMovieRootBase.DoActions(Handle);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::FindTarget(const Scaleform::GFx::ASString &amp;) const</c></summary>
    public nint FindTarget(nint path) =>
        Bindings.Scaleform.GFxASMovieRootBase.FindTarget(Handle, path);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::ForceCollect()</c></summary>
    public void ForceCollect() =>
        Bindings.Scaleform.GFxASMovieRootBase.ForceCollect(Handle);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::ForceEmergencyCollect()</c></summary>
    public void ForceEmergencyCollect() =>
        Bindings.Scaleform.GFxASMovieRootBase.ForceEmergencyCollect(Handle);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::GenerateGestureEvents(Scaleform::GFx::InteractiveObject *, unsigned int, const Scaleform::Render::Point&lt;float&gt; &amp;, const Scaleform::Render::Point&lt;float&gt; &amp;, const Scaleform::Render::Point&lt;float&gt; &amp;, float, unsigned int)</c></summary>
    public void GenerateGestureEvents(nint topmost, uint phase, nint pos, nint offset, nint scale, float rotation, uint gestureMask) =>
        Bindings.Scaleform.GFxASMovieRootBase.GenerateGestureEvents(Handle, topmost, phase, pos, offset, scale, rotation, gestureMask);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::GenerateMouseEvents(unsigned int)</c></summary>
    public void GenerateMouseEvents(uint mouseIndex) =>
        Bindings.Scaleform.GFxASMovieRootBase.GenerateMouseEvents(Handle, mouseIndex);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::GenerateTouchEvents(unsigned int)</c></summary>
    public void GenerateTouchEvents(uint mouseStateIndex) =>
        Bindings.Scaleform.GFxASMovieRootBase.GenerateTouchEvents(Handle, mouseStateIndex);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::GetDisplayObjectsTree(Scaleform::MemoryHeap *)</c></summary>
    public nint GetDisplayObjectsTree(MemoryHeap? heap) =>
        Bindings.Scaleform.GFxASMovieRootBase.GetDisplayObjectsTree(Handle, heap?.Handle ?? 0);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::GetMemoryContext() const</c></summary>
    public nint GetMemoryContext() =>
        Bindings.Scaleform.GFxASMovieRootBase.GetMemoryContext(Handle);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::GetObjectsTree(Scaleform::Array&lt;Scaleform::Ptr&lt;Scaleform::GFx::AmpMovieObjectDesc&gt;, 2, Scaleform::ArrayDefaultPolicy&gt; *, Scaleform::MemoryHeap *)</c></summary>
    public void GetObjectsTree(nint rootObjects, MemoryHeap? heap) =>
        Bindings.Scaleform.GFxASMovieRootBase.GetObjectsTree(Handle, rootObjects, heap?.Handle ?? 0);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::GetRootMovie(Scaleform::GFx::DisplayObject *) const</c></summary>
    public nint GetRootMovie(nint dobj) =>
        Bindings.Scaleform.GFxASMovieRootBase.GetRootMovie(Handle, dobj);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::GetStringManager() const</c></summary>
    public GFxASStringManager? GetStringManager() =>
        ShareLifetime(GFxASStringManager.FromHandle(Bindings.Scaleform.GFxASMovieRootBase.GetStringManager(Handle)));

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::GetTextAllocator()</c></summary>
    public nint GetTextAllocator() =>
        Bindings.Scaleform.GFxASMovieRootBase.GetTextAllocator(Handle);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::GetVariable(Scaleform::GFx::Value *, const char *) const</c></summary>
    public bool GetVariable(GFxValue? val, nint pathToVar) =>
        Bindings.Scaleform.GFxASMovieRootBase.GetVariable(Handle, val?.Handle ?? 0, pathToVar);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::GetVariableArray(Scaleform::GFx::Movie::SetArrayType, const char *, unsigned int, void *, unsigned int)</c></summary>
    public bool GetVariableArray(NativeEnums.Scaleform__GFx__Movie__SetArrayType type, nint pathToVar, uint index, nint data, uint count) =>
        Bindings.Scaleform.GFxASMovieRootBase.GetVariableArray(Handle, (int)type, pathToVar, index, data, count);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::GetVariableArraySize(const char *)</c></summary>
    public uint GetVariableArraySize(nint pathToVar) =>
        Bindings.Scaleform.GFxASMovieRootBase.GetVariableArraySize(Handle, pathToVar);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::Init(Scaleform::GFx::MovieDefImpl *)</c></summary>
    public bool Init(nint movieDef) =>
        Bindings.Scaleform.GFxASMovieRootBase.Init(Handle, movieDef);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::Invoke(const char *, Scaleform::GFx::Value *, const Scaleform::GFx::Value *, unsigned int)</c></summary>
    /// <remarks>Pass the address of a contiguous array of numArgs native GFx values, or zero for an empty array.</remarks>
    public bool Invoke(nint pathToMethod, GFxValue? result, nint arguments, uint numArgs) =>
        Bindings.Scaleform.GFxASMovieRootBase.InvokeOverloadbeca6d13eceee6bc(Handle, pathToMethod, result?.Handle ?? 0, arguments, numArgs);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::Invoke(const char *, Scaleform::GFx::Value *, const char *, ...)</c></summary>
    public bool Invoke(nint pathToMethod, GFxValue? result, nint argFmt, params System.ReadOnlySpan<BridgeArgument> variableArguments) =>
        Bindings.Scaleform.GFxASMovieRootBase.InvokeOverload2643246d1a907f8c(Handle, pathToMethod, result?.Handle ?? 0, argFmt, variableArguments);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::InvokeArgs(const char *, Scaleform::GFx::Value *, const char *, char *)</c></summary>
    public bool InvokeArgs(nint pathToMethod, GFxValue? result, nint argFmt, nint args) =>
        Bindings.Scaleform.GFxASMovieRootBase.InvokeArgs(Handle, pathToMethod, result?.Handle ?? 0, argFmt, args);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::IsAvailable(const char *) const</c></summary>
    public bool IsAvailable(nint ppathToVar) =>
        Bindings.Scaleform.GFxASMovieRootBase.IsAvailable(Handle, ppathToVar);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::NotifyAccelerometerEvent(const Scaleform::GFx::EventId *, int)</c></summary>
    public void NotifyAccelerometerEvent(nint id, int evtIDAcc) =>
        Bindings.Scaleform.GFxASMovieRootBase.NotifyAccelerometerEvent(Handle, id, evtIDAcc);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::NotifyGamePadAnalogEvent(const Scaleform::GFx::EventId *)</c></summary>
    public void NotifyGamePadAnalogEvent(nint id) =>
        Bindings.Scaleform.GFxASMovieRootBase.NotifyGamePadAnalogEvent(Handle, id);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::NotifyGeolocationEvent(const Scaleform::GFx::EventId *, int)</c></summary>
    public void NotifyGeolocationEvent(nint id, int evtIDGeo) =>
        Bindings.Scaleform.GFxASMovieRootBase.NotifyGeolocationEvent(Handle, id, evtIDGeo);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::NotifyMouseEvent(const Scaleform::GFx::InputEventsQueueEntry *, const Scaleform::GFx::MouseState &amp;, int)</c></summary>
    public void NotifyMouseEvent(nint qe, nint ms, int mi) =>
        Bindings.Scaleform.GFxASMovieRootBase.NotifyMouseEvent(Handle, qe, ms, mi);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::NotifyOnFocusChange(Scaleform::GFx::InteractiveObject *, Scaleform::GFx::InteractiveObject *, unsigned int, Scaleform::GFx::FocusMovedType, Scaleform::GFx::ProcessFocusKeyInfo *)</c></summary>
    public bool NotifyOnFocusChange(nint curFocused, nint toBeFocused, uint controllerIdx, NativeEnums.Scaleform__GFx__FocusMovedType fmt, nint focusKeyInfo) =>
        Bindings.Scaleform.GFxASMovieRootBase.NotifyOnFocusChange(Handle, curFocused, toBeFocused, controllerIdx, (int)fmt, focusKeyInfo);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::NotifyOnResize()</c></summary>
    public void NotifyOnResize() =>
        Bindings.Scaleform.GFxASMovieRootBase.NotifyOnResize(Handle);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::NotifyQueueSetFocus(Scaleform::GFx::InteractiveObject *, unsigned int, Scaleform::GFx::FocusMovedType)</c></summary>
    public void NotifyQueueSetFocus(nint ch, uint controllerIdx, NativeEnums.Scaleform__GFx__FocusMovedType fmt) =>
        Bindings.Scaleform.GFxASMovieRootBase.NotifyQueueSetFocus(Handle, ch, controllerIdx, (int)fmt);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::NotifyStatusEvent(const Scaleform::GFx::EventId *)</c></summary>
    public void NotifyStatusEvent(nint id) =>
        Bindings.Scaleform.GFxASMovieRootBase.NotifyStatusEvent(Handle, id);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::NotifyTransferFocus(Scaleform::GFx::InteractiveObject *, Scaleform::GFx::InteractiveObject *, unsigned int)</c></summary>
    public void NotifyTransferFocus(nint curFocused, nint newFocus, uint controllerIdx) =>
        Bindings.Scaleform.GFxASMovieRootBase.NotifyTransferFocus(Handle, curFocused, newFocus, controllerIdx);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::OnAccelerometerEvent(const Scaleform::GFx::AccelerometerEvent &amp;)</c></summary>
    public void OnAccelerometerEvent(nint arg0) =>
        Bindings.Scaleform.GFxASMovieRootBase.OnAccelerometerEvent(Handle, arg0);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::OnAppLifecycleEvent(const Scaleform::GFx::AppLifecycleEvent &amp;)</c></summary>
    public void OnAppLifecycleEvent(nint arg0) =>
        Bindings.Scaleform.GFxASMovieRootBase.OnAppLifecycleEvent(Handle, arg0);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::OnDeviceOrientationChanged(const Scaleform::GFx::OrientationEvent &amp;)</c></summary>
    public void OnDeviceOrientationChanged(nint arg0) =>
        Bindings.Scaleform.GFxASMovieRootBase.OnDeviceOrientationChanged(Handle, arg0);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::OnGeolocationEvent(const Scaleform::GFx::GeolocationEvent &amp;)</c></summary>
    public void OnGeolocationEvent(nint arg0) =>
        Bindings.Scaleform.GFxASMovieRootBase.OnGeolocationEvent(Handle, arg0);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::OnMovieFocus(bool)</c></summary>
    public void OnMovieFocus(bool set) =>
        Bindings.Scaleform.GFxASMovieRootBase.OnMovieFocus(Handle, set);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::OnNextFrame()</c></summary>
    public void OnNextFrame() =>
        Bindings.Scaleform.GFxASMovieRootBase.OnNextFrame(Handle);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::PrintObjectsReport(unsigned int, Scaleform::GFx::Log *, const char *)</c></summary>
    public void PrintObjectsReport(uint flags, nint log, nint swfName) =>
        Bindings.Scaleform.GFxASMovieRootBase.PrintObjectsReport(Handle, flags, log, swfName);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::ProcessLoadBinaryMT(Scaleform::GFx::LoadQueueEntry *, Scaleform::GFx::LoadStates *, const Scaleform::ArrayPOD&lt;std::byte, 2, Scaleform::ArrayDefaultPolicy&gt; &amp;, unsigned long long, bool)</c></summary>
    public void ProcessLoadBinaryMT(nint entry, nint ls, nint data, ulong fileLen, bool succeeded) =>
        Bindings.Scaleform.GFxASMovieRootBase.ProcessLoadBinaryMT(Handle, entry, ls, data, fileLen, succeeded);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::ProcessLoadQueueEntry(Scaleform::GFx::LoadQueueEntry *, Scaleform::GFx::LoadStates *)</c></summary>
    public void ProcessLoadQueueEntry(nint entry, nint ls) =>
        Bindings.Scaleform.GFxASMovieRootBase.ProcessLoadQueueEntry(Handle, entry, ls);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::ProcessLoadVarsMT(Scaleform::GFx::LoadQueueEntry *, Scaleform::GFx::LoadStates *, const Scaleform::String &amp;, unsigned long long, bool)</c></summary>
    public void ProcessLoadVarsMT(nint entry, nint ls, ScaleformString data, ulong fileLen, bool succeeded)
    {
        ArgumentNullException.ThrowIfNull(data);
        Bindings.Scaleform.GFxASMovieRootBase.ProcessLoadVarsMT(Handle, entry, ls, data.Handle, fileLen, succeeded);
    }

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::RegisterAuxASClasses()</c></summary>
    public void RegisterAuxASClasses() =>
        Bindings.Scaleform.GFxASMovieRootBase.RegisterAuxASClasses(Handle);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::ResolveStickyVariables(Scaleform::GFx::InteractiveObject *)</c></summary>
    public void ResolveStickyVariables(nint character) =>
        Bindings.Scaleform.GFxASMovieRootBase.ResolveStickyVariables(Handle, character);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::ScheduleGC()</c></summary>
    public void ScheduleGC() =>
        Bindings.Scaleform.GFxASMovieRootBase.ScheduleGC(Handle);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::SetExternalInterfaceRetVal(const Scaleform::GFx::Value &amp;)</c></summary>
    public void SetExternalInterfaceRetVal(GFxValue arg0)
    {
        ArgumentNullException.ThrowIfNull(arg0);
        Bindings.Scaleform.GFxASMovieRootBase.SetExternalInterfaceRetVal(Handle, arg0.Handle);
    }

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::SetMemoryParams(unsigned int, unsigned int)</c></summary>
    public void SetMemoryParams(uint frameBetweenCollections, uint maxRootCount) =>
        Bindings.Scaleform.GFxASMovieRootBase.SetMemoryParams(Handle, frameBetweenCollections, maxRootCount);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::SetMovie(Scaleform::GFx::MovieImpl *)</c></summary>
    public void SetMovie(nint movie) =>
        Bindings.Scaleform.GFxASMovieRootBase.SetMovie(Handle, movie);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::SetVariable(const char *, const Scaleform::GFx::Value &amp;, Scaleform::GFx::Movie::SetVarType)</c></summary>
    public bool SetVariable(nint pathToVar, GFxValue value, NativeEnums.Scaleform__GFx__Movie__SetVarType setType)
    {
        ArgumentNullException.ThrowIfNull(value);
        return Bindings.Scaleform.GFxASMovieRootBase.SetVariable(Handle, pathToVar, value.Handle, (int)setType);
    }

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::SetVariableArray(Scaleform::GFx::Movie::SetArrayType, const char *, unsigned int, const void *, unsigned int, Scaleform::GFx::Movie::SetVarType)</c></summary>
    public bool SetVariableArray(NativeEnums.Scaleform__GFx__Movie__SetArrayType type, nint pathToVar, uint index, nint data, uint count, NativeEnums.Scaleform__GFx__Movie__SetVarType setType) =>
        Bindings.Scaleform.GFxASMovieRootBase.SetVariableArray(Handle, (int)type, pathToVar, index, data, count, (int)setType);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::SetVariableArraySize(const char *, unsigned int, Scaleform::GFx::Movie::SetVarType)</c></summary>
    public bool SetVariableArraySize(nint pathToVar, uint count, NativeEnums.Scaleform__GFx__Movie__SetVarType setType) =>
        Bindings.Scaleform.GFxASMovieRootBase.SetVariableArraySize(Handle, pathToVar, count, (int)setType);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::Shutdown()</c></summary>
    public void Shutdown() =>
        Bindings.Scaleform.GFxASMovieRootBase.Shutdown(Handle);

    /// <summary><c>Scaleform::GFx::ASMovieRootBase::SuspendGC(bool)</c></summary>
    public void SuspendGC(bool suspend) =>
        Bindings.Scaleform.GFxASMovieRootBase.SuspendGC(Handle, suspend);
}
