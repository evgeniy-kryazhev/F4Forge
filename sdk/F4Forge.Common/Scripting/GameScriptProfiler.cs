namespace F4Forge.Scripting;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::GameScript::Profiler</c>.</summary>
public sealed class GameScriptProfiler : CommonLibObject
{
    internal GameScriptProfiler(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static GameScriptProfiler? FromHandle(nint address) => address == 0 ? null : new GameScriptProfiler(address);

    /// <summary><c>RE::GameScript::Profiler::StackFramePopQueued(unsigned int, unsigned int, const RE::BSScript::Variable &amp;, const RE::detail::BSFixedString&lt;char, false&gt; &amp;, const RE::detail::BSFixedString&lt;char, false&gt; &amp;, const RE::detail::BSFixedString&lt;char, false&gt; &amp;)</c></summary>
    public void StackFramePopQueued(
        uint stackID,
        uint frameNumber,
        BSScriptVariable self2,
        DetailBSFixedStringOfCharAndFalse scriptName,
        DetailBSFixedStringOfCharAndFalse stateName,
        DetailBSFixedStringOfCharAndFalse functionName)
    {
        ArgumentNullException.ThrowIfNull(self2);
        ArgumentNullException.ThrowIfNull(scriptName);
        ArgumentNullException.ThrowIfNull(stateName);
        ArgumentNullException.ThrowIfNull(functionName);

        Bindings.GameScriptProfiler.StackFramePopQueued(
            Handle,
            stackID,
            frameNumber,
            self2.Handle,
            scriptName.Handle,
            stateName.Handle,
            functionName.Handle);
    }

    /// <summary><c>RE::GameScript::Profiler::StackFramePopped(unsigned int, unsigned int, const RE::BSScript::Variable &amp;, const RE::detail::BSFixedString&lt;char, false&gt; &amp;, const RE::detail::BSFixedString&lt;char, false&gt; &amp;, const RE::detail::BSFixedString&lt;char, false&gt; &amp;)</c></summary>
    public void StackFramePopped(
        uint stackID,
        uint frameNumber,
        BSScriptVariable self2,
        DetailBSFixedStringOfCharAndFalse scriptName,
        DetailBSFixedStringOfCharAndFalse stateName,
        DetailBSFixedStringOfCharAndFalse functionName)
    {
        ArgumentNullException.ThrowIfNull(self2);
        ArgumentNullException.ThrowIfNull(scriptName);
        ArgumentNullException.ThrowIfNull(stateName);
        ArgumentNullException.ThrowIfNull(functionName);

        Bindings.GameScriptProfiler.StackFramePopped(
            Handle,
            stackID,
            frameNumber,
            self2.Handle,
            scriptName.Handle,
            stateName.Handle,
            functionName.Handle);
    }

    /// <summary><c>RE::GameScript::Profiler::StackFramePushQueued(unsigned int, unsigned int, const RE::BSTSmartPointer&lt;RE::BSScript::Internal::IFuncCallQuery, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public void StackFramePushQueued(uint stackID, uint frameNumber, nint funcCallQuery) =>
        Bindings.GameScriptProfiler.StackFramePushQueued(Handle, stackID, frameNumber, funcCallQuery);

    /// <summary><c>RE::GameScript::Profiler::StackFramePushed(unsigned int, unsigned int, const RE::BSScript::Variable &amp;, const RE::detail::BSFixedString&lt;char, false&gt; &amp;, const RE::detail::BSFixedString&lt;char, false&gt; &amp;, const RE::detail::BSFixedString&lt;char, false&gt; &amp;)</c></summary>
    public void StackFramePushed(
        uint stackID,
        uint frameNumber,
        BSScriptVariable self2,
        DetailBSFixedStringOfCharAndFalse scriptName,
        DetailBSFixedStringOfCharAndFalse stateName,
        DetailBSFixedStringOfCharAndFalse functionName)
    {
        ArgumentNullException.ThrowIfNull(self2);
        ArgumentNullException.ThrowIfNull(scriptName);
        ArgumentNullException.ThrowIfNull(stateName);
        ArgumentNullException.ThrowIfNull(functionName);

        Bindings.GameScriptProfiler.StackFramePushed(
            Handle,
            stackID,
            frameNumber,
            self2.Handle,
            scriptName.Handle,
            stateName.Handle,
            functionName.Handle);
    }
}
