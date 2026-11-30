namespace F4Forge.Scripting;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSScript::Stack</c>.</summary>
public sealed class BSScriptStack : CommonLibObject
{
    internal BSScriptStack(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSScriptStack? FromHandle(nint address) => address == 0 ? null : new BSScriptStack(address);

    /// <summary><c>RE::BSScript::Stack::GetPageForFrame(const RE::BSScript::StackFrame *) const</c></summary>
    public uint GetPageForFrame(BSScriptStackFrame? frame) =>
        Bindings.BSScriptStack.GetPageForFrame(Handle, frame?.Handle ?? 0);

    /// <summary><c>RE::BSScript::Stack::GetStackFrameVariable(const RE::BSScript::StackFrame *, unsigned int, unsigned int)</c></summary>
    public BSScriptVariable GetStackFrameVariable(BSScriptStackFrame? frame, uint index, uint pageHint)
    {
        var result = Bindings.BSScriptStack.GetStackFrameVariable(Handle, frame?.Handle ?? 0, index, pageHint);
        return ShareLifetime(new BSScriptVariable(result));
    }
}
