namespace F4Forge.Scaleform.Movies;

using System.Runtime.InteropServices;
using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Scaleform.Memory;
using F4Forge.Scaleform.Resources;
using F4Forge.Scaleform.Values;

/// <summary>Borrowed view of <c>Scaleform::GFx::Movie</c>.</summary>
public sealed class GFxMovie : CommonLibObject
{
    internal GFxMovie(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static GFxMovie? FromHandle(nint address) => address == 0 ? null : new GFxMovie(address);

    /// <summary><c>Scaleform::GFx::Movie::Advance(float, unsigned int, bool)</c></summary>
    public float Advance(float deltaT, uint frameCatchUpCount, bool capture) =>
        Bindings.Scaleform.GFxMovie.Advance(Handle, deltaT, frameCatchUpCount, capture);

    /// <summary><c>Scaleform::GFx::Movie::Capture(bool)</c></summary>
    public void Capture(bool onChangeOnly) =>
        Bindings.Scaleform.GFxMovie.Capture(Handle, onChangeOnly);

    /// <summary><c>Scaleform::GFx::Movie::CreateArray(Scaleform::GFx::Value *)</c></summary>
    public void CreateArray(GFxValue? value) =>
        Bindings.Scaleform.GFxMovie.CreateArray(Handle, value?.Handle ?? 0);

    /// <summary><c>Scaleform::GFx::Movie::CreateFunction(Scaleform::GFx::Value *, Scaleform::GFx::FunctionHandler *, void *)</c></summary>
    public void CreateFunction(GFxValue? value, GFxFunctionHandler? function, nint userData) =>
        Bindings.Scaleform.GFxMovie.CreateFunction(Handle, value?.Handle ?? 0, function?.Handle ?? 0, userData);

    /// <summary><c>Scaleform::GFx::Movie::CreateObject(Scaleform::GFx::Value *, const char *, const Scaleform::GFx::Value *, unsigned int)</c></summary>
    /// <remarks>Pass the address of a contiguous array of numArgs native GFx values, or zero for an empty array.</remarks>
    public void CreateObject(GFxValue? value, nint className, nint arguments, uint numArgs) =>
        Bindings.Scaleform.GFxMovie.CreateObject(Handle, value?.Handle ?? 0, className, arguments, numArgs);

    /// <summary><c>Scaleform::GFx::Movie::ForceCollectGarbage()</c></summary>
    public void ForceCollectGarbage() =>
        Bindings.Scaleform.GFxMovie.ForceCollectGarbage(Handle);

    /// <summary><c>Scaleform::GFx::Movie::ForceUpdateImages()</c></summary>
    public void ForceUpdateImages() =>
        Bindings.Scaleform.GFxMovie.ForceUpdateImages(Handle);

    /// <summary><c>Scaleform::GFx::Movie::GetASTimerMs() const</c></summary>
    public ulong GetASTimerMs() =>
        Bindings.Scaleform.GFxMovie.GetASTimerMs(Handle);

    /// <summary><c>Scaleform::GFx::Movie::GetBackgroundAlpha() const</c></summary>
    public float GetBackgroundAlpha() =>
        Bindings.Scaleform.GFxMovie.GetBackgroundAlpha(Handle);

    /// <summary><c>Scaleform::GFx::Movie::GetControllerCount() const</c></summary>
    public uint GetControllerCount() =>
        Bindings.Scaleform.GFxMovie.GetControllerCount(Handle);

    /// <summary><c>Scaleform::GFx::Movie::GetControllerFocusGroup(unsigned int) const</c></summary>
    public uint GetControllerFocusGroup(uint controllerIdx) =>
        Bindings.Scaleform.GFxMovie.GetControllerFocusGroup(Handle, controllerIdx);

    /// <summary><c>Scaleform::GFx::Movie::GetCurrentFrame() const</c></summary>
    public uint GetCurrentFrame() =>
        Bindings.Scaleform.GFxMovie.GetCurrentFrame(Handle);

    /// <summary><c>Scaleform::GFx::Movie::GetDirtyFlag(bool)</c></summary>
    public bool GetDirtyFlag(bool doReset) =>
        Bindings.Scaleform.GFxMovie.GetDirtyFlag(Handle, doReset);

    /// <summary><c>Scaleform::GFx::Movie::GetDisplayHandle() const</c></summary>
    public nint GetDisplayHandle() =>
        Bindings.Scaleform.GFxMovie.GetDisplayHandle(Handle);

    /// <summary><c>Scaleform::GFx::Movie::GetEdgeAAMode() const</c></summary>
    public NativeEnums.Scaleform__Render__EdgeAAMode GetEdgeAAMode() =>
        (NativeEnums.Scaleform__Render__EdgeAAMode)Bindings.Scaleform.GFxMovie.GetEdgeAAMode(Handle);

    /// <summary><c>Scaleform::GFx::Movie::GetHeap() const</c></summary>
    public MemoryHeap? GetHeap() =>
        ShareLifetime(MemoryHeap.FromHandle(Bindings.Scaleform.GFxMovie.GetHeap(Handle)));

    /// <summary><c>Scaleform::GFx::Movie::GetMouseCursorCount() const</c></summary>
    public uint GetMouseCursorCount() =>
        Bindings.Scaleform.GFxMovie.GetMouseCursorCount(Handle);

    /// <summary><c>Scaleform::GFx::Movie::GetMouseState(unsigned int, float *, float *, unsigned int *)</c></summary>
    public void GetMouseState(uint mouseIndex, nint x, nint y, nint buttons) =>
        Bindings.Scaleform.GFxMovie.GetMouseState(Handle, mouseIndex, x, y, buttons);

    /// <summary><c>Scaleform::GFx::Movie::GetMovieDef() const</c></summary>
    public GFxMovieDef? GetMovieDef() =>
        ShareLifetime(GFxMovieDef.FromHandle(Bindings.Scaleform.GFxMovie.GetMovieDef(Handle)));

    /// <summary><c>Scaleform::GFx::Movie::GetPlayState() const</c></summary>
    public NativeEnums.Scaleform__GFx__PlayState GetPlayState() =>
        (NativeEnums.Scaleform__GFx__PlayState)Bindings.Scaleform.GFxMovie.GetPlayState(Handle);

    /// <summary><c>Scaleform::GFx::Movie::GetProjectionMatrix3D(Scaleform::Render::Matrix4x4&lt;float&gt; *)</c></summary>
    public void GetProjectionMatrix3D(nint arg0) =>
        Bindings.Scaleform.GFxMovie.GetProjectionMatrix3D(Handle, arg0);

    /// <summary><c>Scaleform::GFx::Movie::GetSafeRect() const</c></summary>
    /// <returns>An owned native value. Dispose it after use.</returns>
    public NativeValue GetSafeRect() =>
        Bindings.Scaleform.GFxMovie.GetSafeRect(Handle);

    /// <summary><c>Scaleform::GFx::Movie::GetStats(Scaleform::StatBag *, bool)</c></summary>
    public void GetStats(nint bag, bool reset) =>
        Bindings.Scaleform.GFxMovie.GetStats(Handle, bag, reset);

    /// <summary><c>Scaleform::GFx::Movie::GetUserData() const</c></summary>
    public nint GetUserData() =>
        Bindings.Scaleform.GFxMovie.GetUserData(Handle);

    /// <summary><c>Scaleform::GFx::Movie::GetVariable(Scaleform::GFx::Value *, const char *) const</c></summary>
    public bool GetVariable(string path, GFxValue destination)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentException.ThrowIfNullOrEmpty(path);
        var nativePath = Marshal.StringToCoTaskMemUTF8(path);
        try
        {
            return Bindings.Scaleform.GFxMovie.GetVariable(Handle, destination.Handle, nativePath);
        }
        finally
        {
            Marshal.FreeCoTaskMem(nativePath);
        }
    }

    /// <summary><c>Scaleform::GFx::Movie::GetViewAlignment() const</c></summary>
    public NativeEnums.Scaleform__GFx__Movie__AlignType GetViewAlignment() =>
        (NativeEnums.Scaleform__GFx__Movie__AlignType)Bindings.Scaleform.GFxMovie.GetViewAlignment(Handle);

    /// <summary><c>Scaleform::GFx::Movie::GetViewMatrix3D(Scaleform::Render::Matrix3x4&lt;float&gt; *)</c></summary>
    public void GetViewMatrix3D(nint arg0) =>
        Bindings.Scaleform.GFxMovie.GetViewMatrix3D(Handle, arg0);

    /// <summary><c>Scaleform::GFx::Movie::GetViewScaleMode() const</c></summary>
    public NativeEnums.Scaleform__GFx__Movie__ScaleModeType GetViewScaleMode() =>
        (NativeEnums.Scaleform__GFx__Movie__ScaleModeType)Bindings.Scaleform.GFxMovie.GetViewScaleMode(Handle);

    /// <summary><c>Scaleform::GFx::Movie::GetViewport(Scaleform::GFx::Viewport *) const</c></summary>
    public void GetViewport(nint viewDesc) =>
        Bindings.Scaleform.GFxMovie.GetViewport(Handle, viewDesc);

    /// <summary><c>Scaleform::GFx::Movie::GetVisible() const</c></summary>
    public bool GetVisible() =>
        Bindings.Scaleform.GFxMovie.GetVisible(Handle);

    /// <summary><c>Scaleform::GFx::Movie::GetVisibleFrameRect() const</c></summary>
    /// <returns>An owned native value. Dispose it after use.</returns>
    public NativeValue GetVisibleFrameRect() =>
        Bindings.Scaleform.GFxMovie.GetVisibleFrameRect(Handle);

    /// <summary><c>Scaleform::GFx::Movie::GotoFrame(unsigned int)</c></summary>
    public void GotoFrame(uint frameNumber) =>
        Bindings.Scaleform.GFxMovie.GotoFrame(Handle, frameNumber);

    /// <summary><c>Scaleform::GFx::Movie::GotoLabeledFrame(const char *, int)</c></summary>
    public bool GotoLabeledFrame(nint label, int offset) =>
        Bindings.Scaleform.GFxMovie.GotoLabeledFrame(Handle, label, offset);

    /// <summary><c>Scaleform::GFx::Movie::HandleEvent(const Scaleform::GFx::Event &amp;)</c></summary>
    public uint HandleEvent(nint @event) =>
        Bindings.Scaleform.GFxMovie.HandleEvent(Handle, @event);

    /// <summary><c>Scaleform::GFx::Movie::HasLooped() const</c></summary>
    public bool HasLooped() =>
        Bindings.Scaleform.GFxMovie.HasLooped(Handle);

    /// <summary><c>Scaleform::GFx::Movie::HitTest(float, float, Scaleform::GFx::Movie::HitTestType, unsigned int)</c></summary>
    public bool HitTest(float x, float y, NativeEnums.Scaleform__GFx__Movie__HitTestType testCond, uint controllerIdx) =>
        Bindings.Scaleform.GFxMovie.HitTest(Handle, x, y, (int)testCond, controllerIdx);

    /// <summary><c>Scaleform::GFx::Movie::Invoke(const char *, Scaleform::GFx::Value *, const Scaleform::GFx::Value *, unsigned int)</c></summary>
    /// <remarks>Pass the address of a contiguous array of numArgs native GFx values, or zero for an empty array.</remarks>
    public bool Invoke(nint methodName, GFxValue? result, nint arguments, uint numArgs) =>
        Bindings.Scaleform.GFxMovie.InvokeOverload73dc1ce6301ecad3(Handle, methodName, result?.Handle ?? 0, arguments, numArgs);

    /// <summary><c>Scaleform::GFx::Movie::Invoke(const char *, Scaleform::GFx::Value *, const char *, ...)</c></summary>
    public bool Invoke(nint methodName, GFxValue? result, nint argFmt, params System.ReadOnlySpan<BridgeArgument> variableArguments) =>
        Bindings.Scaleform.GFxMovie.InvokeOverload408ade901b7bc883(Handle, methodName, result?.Handle ?? 0, argFmt, variableArguments);

    /// <summary><c>Scaleform::GFx::Movie::InvokeArgs(const char *, Scaleform::GFx::Value *, const char *, char *)</c></summary>
    public bool InvokeArgs(nint methodName, GFxValue? result, nint argFmt, nint args) =>
        Bindings.Scaleform.GFxMovie.InvokeArgs(Handle, methodName, result?.Handle ?? 0, argFmt, args);

    /// <summary><c>Scaleform::GFx::Movie::IsExitRequested() const</c></summary>
    public bool IsExitRequested() =>
        Bindings.Scaleform.GFxMovie.IsExitRequested(Handle);

    /// <summary><c>Scaleform::GFx::Movie::IsMovieFocused() const</c></summary>
    public bool IsMovieFocused() =>
        Bindings.Scaleform.GFxMovie.IsMovieFocused(Handle);

    /// <summary><c>Scaleform::GFx::Movie::IsPaused() const</c></summary>
    public bool IsPaused() =>
        Bindings.Scaleform.GFxMovie.IsPaused(Handle);

    /// <summary><c>Scaleform::GFx::Movie::IsShutdownRenderingComplete() const</c></summary>
    public bool IsShutdownRenderingComplete() =>
        Bindings.Scaleform.GFxMovie.IsShutdownRenderingComplete(Handle);

    /// <summary><c>Scaleform::GFx::Movie::IsValid()</c></summary>
    public bool IsValid() =>
        Bindings.Scaleform.GFxMovie.IsValid(Handle);

    /// <summary><c>Scaleform::GFx::Movie::MakeAreaVisible(const Scaleform::Render::Rect&lt;float&gt; &amp;, const Scaleform::Render::Rect&lt;float&gt; &amp;, Scaleform::GFx::Movie::MakeAllVisibleFlags)</c></summary>
    public void MakeAreaVisible(nint screenRect, nint box, NativeEnums.Scaleform__GFx__Movie__MakeAllVisibleFlags flags) =>
        Bindings.Scaleform.GFxMovie.MakeAreaVisible(Handle, screenRect, box, (uint)flags);

    /// <summary><c>Scaleform::GFx::Movie::NotifyMouseState(float, float, unsigned int, unsigned int)</c></summary>
    public void NotifyMouseState(float x, float y, uint buttons, uint mouseIndex) =>
        Bindings.Scaleform.GFxMovie.NotifyMouseState(Handle, x, y, buttons, mouseIndex);

    /// <summary><c>Scaleform::GFx::Movie::PrintObjectsReport(Scaleform::GFx::Movie::ReportFlags, Scaleform::GFx::Log *, const char *)</c></summary>
    public void PrintObjectsReport(NativeEnums.Scaleform__GFx__Movie__ReportFlags flags, nint log, nint swfName) =>
        Bindings.Scaleform.GFxMovie.PrintObjectsReport(Handle, (uint)flags, log, swfName);

    /// <summary><c>Scaleform::GFx::Movie::Release()</c></summary>
    public void Release() =>
        Bindings.Scaleform.GFxMovie.Release(Handle);

    /// <summary><c>Scaleform::GFx::Movie::ResetInputFocus(unsigned int)</c></summary>
    public void ResetInputFocus(uint controllerIdx) =>
        Bindings.Scaleform.GFxMovie.ResetInputFocus(Handle, controllerIdx);

    /// <summary><c>Scaleform::GFx::Movie::Restart(bool)</c></summary>
    public void Restart(bool advance0) =>
        Bindings.Scaleform.GFxMovie.Restart(Handle, advance0);

    /// <summary><c>Scaleform::GFx::Movie::RestoreViewport()</c></summary>
    public void RestoreViewport() =>
        Bindings.Scaleform.GFxMovie.RestoreViewport(Handle);

    /// <summary><c>Scaleform::GFx::Movie::ScheduleGC()</c></summary>
    public void ScheduleGC() =>
        Bindings.Scaleform.GFxMovie.ScheduleGC(Handle);

    /// <summary><c>Scaleform::GFx::Movie::SetBackgroundAlpha(float)</c></summary>
    public void SetBackgroundAlpha(float alpha) =>
        Bindings.Scaleform.GFxMovie.SetBackgroundAlpha(Handle, alpha);

    /// <summary><c>Scaleform::GFx::Movie::SetBackgroundColor(Scaleform::Render::Color)</c></summary>
    public void SetBackgroundColor(nint bgColor) =>
        Bindings.Scaleform.GFxMovie.SetBackgroundColor(Handle, bgColor);

    /// <summary><c>Scaleform::GFx::Movie::SetCaptureThread(void *)</c></summary>
    public void SetCaptureThread(nint captureThreadId) =>
        Bindings.Scaleform.GFxMovie.SetCaptureThread(Handle, captureThreadId);

    /// <summary><c>Scaleform::GFx::Movie::SetControllerCount(unsigned int)</c></summary>
    public void SetControllerCount(uint num) =>
        Bindings.Scaleform.GFxMovie.SetControllerCount(Handle, num);

    /// <summary><c>Scaleform::GFx::Movie::SetControllerFocusGroup(unsigned int, unsigned int)</c></summary>
    public bool SetControllerFocusGroup(uint controllerIdx, uint focusGroupIndex) =>
        Bindings.Scaleform.GFxMovie.SetControllerFocusGroup(Handle, controllerIdx, focusGroupIndex);

    /// <summary><c>Scaleform::GFx::Movie::SetEdgeAAMode(Scaleform::Render::EdgeAAMode)</c></summary>
    public void SetEdgeAAMode(NativeEnums.Scaleform__Render__EdgeAAMode edgeAA) =>
        Bindings.Scaleform.GFxMovie.SetEdgeAAMode(Handle, (int)edgeAA);

    /// <summary><c>Scaleform::GFx::Movie::SetMouseCursorCount(unsigned int)</c></summary>
    public void SetMouseCursorCount(uint num) =>
        Bindings.Scaleform.GFxMovie.SetMouseCursorCount(Handle, num);

    /// <summary><c>Scaleform::GFx::Movie::SetPause(bool)</c></summary>
    public void SetPause(bool pause) =>
        Bindings.Scaleform.GFxMovie.SetPause(Handle, pause);

    /// <summary><c>Scaleform::GFx::Movie::SetPlayState(Scaleform::GFx::PlayState)</c></summary>
    public void SetPlayState(NativeEnums.Scaleform__GFx__PlayState state) =>
        Bindings.Scaleform.GFxMovie.SetPlayState(Handle, (int)state);

    /// <summary><c>Scaleform::GFx::Movie::SetProjectionMatrix3D(const Scaleform::Render::Matrix4x4&lt;float&gt; &amp;)</c></summary>
    public void SetProjectionMatrix3D(nint matrix) =>
        Bindings.Scaleform.GFxMovie.SetProjectionMatrix3D(Handle, matrix);

    /// <summary><c>Scaleform::GFx::Movie::SetSafeRect(const Scaleform::Render::Rect&lt;float&gt; &amp;)</c></summary>
    public void SetSafeRect(nint rect) =>
        Bindings.Scaleform.GFxMovie.SetSafeRect(Handle, rect);

    /// <summary><c>Scaleform::GFx::Movie::SetStageAutoOrients(bool)</c></summary>
    public void SetStageAutoOrients(bool value) =>
        Bindings.Scaleform.GFxMovie.SetStageAutoOrients(Handle, value);

    /// <summary><c>Scaleform::GFx::Movie::SetUserData(void *)</c></summary>
    public void SetUserData(nint arg0) =>
        Bindings.Scaleform.GFxMovie.SetUserData(Handle, arg0);

    /// <summary><c>Scaleform::GFx::Movie::SetVariable(const char *, const Scaleform::GFx::Value &amp;, Scaleform::GFx::Movie::SetVarType)</c></summary>
    public bool SetVariable(string path, GFxValue value,
        NativeEnums.Scaleform__GFx__Movie__SetVarType setType = NativeEnums.Scaleform__GFx__Movie__SetVarType.kSticky)
    {
        ArgumentNullException.ThrowIfNull(value);
        ArgumentException.ThrowIfNullOrEmpty(path);
        var nativePath = Marshal.StringToCoTaskMemUTF8(path);
        try
        {
            return Bindings.Scaleform.GFxMovie.SetVariable(Handle, nativePath, value.Handle, (int)setType);
        }
        finally
        {
            Marshal.FreeCoTaskMem(nativePath);
        }
    }

    /// <summary><c>Scaleform::GFx::Movie::SetViewAlignment(Scaleform::GFx::Movie::AlignType)</c></summary>
    public void SetViewAlignment(NativeEnums.Scaleform__GFx__Movie__AlignType arg0) =>
        Bindings.Scaleform.GFxMovie.SetViewAlignment(Handle, (int)arg0);

    /// <summary><c>Scaleform::GFx::Movie::SetViewMatrix3D(const Scaleform::Render::Matrix3x4&lt;float&gt; &amp;)</c></summary>
    public void SetViewMatrix3D(nint matrix) =>
        Bindings.Scaleform.GFxMovie.SetViewMatrix3D(Handle, matrix);

    /// <summary><c>Scaleform::GFx::Movie::SetViewScaleMode(Scaleform::GFx::Movie::ScaleModeType)</c></summary>
    public void SetViewScaleMode(NativeEnums.Scaleform__GFx__Movie__ScaleModeType arg0) =>
        Bindings.Scaleform.GFxMovie.SetViewScaleMode(Handle, (int)arg0);

    /// <summary><c>Scaleform::GFx::Movie::SetViewport(const Scaleform::GFx::Viewport &amp;)</c></summary>
    public void SetViewport(nint viewDesc) =>
        Bindings.Scaleform.GFxMovie.SetViewport(Handle, viewDesc);

    /// <summary><c>Scaleform::GFx::Movie::SetVisible(bool)</c></summary>
    public void SetVisible(bool visible) =>
        Bindings.Scaleform.GFxMovie.SetVisible(Handle, visible);

    /// <summary><c>Scaleform::GFx::Movie::ShutdownRendering(bool)</c></summary>
    public void ShutdownRendering(bool wait) =>
        Bindings.Scaleform.GFxMovie.ShutdownRendering(Handle, wait);

    /// <summary><c>Scaleform::GFx::Movie::SuspendGC(bool)</c></summary>
    public void SuspendGC(bool suspend) =>
        Bindings.Scaleform.GFxMovie.SuspendGC(Handle, suspend);

    /// <summary><c>Scaleform::GFx::Movie::TranslateLocalToScreen(const char *, const Scaleform::Render::Point&lt;float&gt; &amp;, Scaleform::Render::Point&lt;float&gt; *, Scaleform::Render::Matrix2x4&lt;float&gt; *)</c></summary>
    public bool TranslateLocalToScreen(nint pathToCharacter, nint pt, nint presPt, nint userMatrix) =>
        Bindings.Scaleform.GFxMovie.TranslateLocalToScreen(Handle, pathToCharacter, pt, presPt, userMatrix);

    /// <summary><c>Scaleform::GFx::Movie::TranslateToScreen(const Scaleform::Render::Point&lt;float&gt; &amp;, Scaleform::Render::Matrix2x4&lt;float&gt; *)</c></summary>
    /// <returns>An owned native value. Dispose it after use.</returns>
    public NativeValue TranslateToScreenWithPointFloat(nint pt, nint userMatrix) =>
        Bindings.Scaleform.GFxMovie.TranslateToScreenOverload681156f29d0f4904(Handle, pt, userMatrix);

    /// <summary><c>Scaleform::GFx::Movie::TranslateToScreen(const Scaleform::Render::Rect&lt;float&gt; &amp;, Scaleform::Render::Matrix2x4&lt;float&gt; *)</c></summary>
    /// <returns>An owned native value. Dispose it after use.</returns>
    public NativeValue TranslateToScreenWithRectFloat(nint pt, nint userMatrix) =>
        Bindings.Scaleform.GFxMovie.TranslateToScreenOverloada828afef6514e7c8(Handle, pt, userMatrix);
}
