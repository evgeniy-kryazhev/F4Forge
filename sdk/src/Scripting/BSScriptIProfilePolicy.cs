namespace F4Forge.Scripting;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::BSScript::IProfilePolicy</c>.</summary>
public sealed class BSScriptIProfilePolicy : CommonLibObject
{
    internal BSScriptIProfilePolicy(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSScriptIProfilePolicy? FromHandle(nint address) => address == 0 ? null : new BSScriptIProfilePolicy(address);

    /// <summary><c>RE::BSScript::IProfilePolicy::StackFramePopQueued(unsigned int, unsigned int, const RE::BSScript::Variable &amp;, const RE::detail::BSFixedString&lt;char, false&gt; &amp;, const RE::detail::BSFixedString&lt;char, false&gt; &amp;, const RE::detail::BSFixedString&lt;char, false&gt; &amp;)</c></summary>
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

        Bindings.BSScriptIProfilePolicy.StackFramePopQueued(
            Handle,
            stackID,
            frameNumber,
            self2.Handle,
            scriptName.Handle,
            stateName.Handle,
            functionName.Handle);
    }

    /// <summary><c>RE::BSScript::IProfilePolicy::StackFramePopped(unsigned int, unsigned int, const RE::BSScript::Variable &amp;, const RE::detail::BSFixedString&lt;char, false&gt; &amp;, const RE::detail::BSFixedString&lt;char, false&gt; &amp;, const RE::detail::BSFixedString&lt;char, false&gt; &amp;)</c></summary>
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

        Bindings.BSScriptIProfilePolicy.StackFramePopped(
            Handle,
            stackID,
            frameNumber,
            self2.Handle,
            scriptName.Handle,
            stateName.Handle,
            functionName.Handle);
    }

    /// <summary><c>RE::BSScript::IProfilePolicy::StackFramePushQueued(unsigned int, unsigned int, const RE::BSTSmartPointer&lt;RE::BSScript::Internal::IFuncCallQuery, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public void StackFramePushQueued(uint stackID, uint frameNumber, nint funcCallQuery) =>
        Bindings.BSScriptIProfilePolicy.StackFramePushQueued(Handle, stackID, frameNumber, funcCallQuery);

    /// <summary><c>RE::BSScript::IProfilePolicy::StackFramePushed(unsigned int, unsigned int, const RE::BSScript::Variable &amp;, const RE::detail::BSFixedString&lt;char, false&gt; &amp;, const RE::detail::BSFixedString&lt;char, false&gt; &amp;, const RE::detail::BSFixedString&lt;char, false&gt; &amp;)</c></summary>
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

        Bindings.BSScriptIProfilePolicy.StackFramePushed(
            Handle,
            stackID,
            frameNumber,
            self2.Handle,
            scriptName.Handle,
            stateName.Handle,
            functionName.Handle);
    }
}
