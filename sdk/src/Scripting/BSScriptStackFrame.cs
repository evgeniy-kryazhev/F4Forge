namespace F4Forge.Scripting;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSScript::StackFrame</c>.</summary>
public sealed class BSScriptStackFrame : CommonLibObject
{
    internal BSScriptStackFrame(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSScriptStackFrame? FromHandle(nint address) => address == 0 ? null : new BSScriptStackFrame(address);

    /// <summary><c>RE::BSScript::StackFrame::GetPageForFrame() const</c></summary>
    public uint GetPageForFrame() =>
        Bindings.BSScriptStackFrame.GetPageForFrame(Handle);

    /// <summary><c>RE::BSScript::StackFrame::GetStackFrameVariable(unsigned int, unsigned int) const</c></summary>
    public BSScriptVariable GetStackFrameVariable(uint index, uint pageHint)
    {
        var result = Bindings.BSScriptStackFrame.GetStackFrameVariable(Handle, index, pageHint);
        return ShareLifetime(new BSScriptVariable(result));
    }
}
