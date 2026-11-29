namespace F4Forge.Scripting;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::GameScript::SavePatcher</c>.</summary>
public sealed class GameScriptSavePatcher : CommonLibObject
{
    internal GameScriptSavePatcher(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static GameScriptSavePatcher? FromHandle(nint address) => address == 0 ? null : new GameScriptSavePatcher(address);

    /// <summary><c>RE::GameScript::SavePatcher::PatchStackFrame(RE::BSScript::StackFrame &amp;, RE::BSScript::IVirtualMachine &amp;)</c></summary>
    public void PatchStackFrame(BSScriptStackFrame arg0, BSScriptIVirtualMachine arg1)
    {
        ArgumentNullException.ThrowIfNull(arg0);
        ArgumentNullException.ThrowIfNull(arg1);

        Bindings.GameScriptSavePatcher.PatchStackFrame(Handle, arg0.Handle, arg1.Handle);
    }
}
