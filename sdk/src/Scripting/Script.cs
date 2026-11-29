namespace F4Forge.Scripting;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;
using F4Forge.World;

/// <summary>Typed view of <c>RE::Script</c>.</summary>
public sealed class Script : CommonLibObject, IGameForm<Script>
{
    internal Script(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static Script? FromHandle(nint address) => address == 0 ? null : new Script(address);

    /// <summary>Views the same native address as its primary TESForm base subobject.</summary>
    public TESForm AsTESForm() => ShareLifetime(new TESForm(Handle));

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary>The native form record type used for typed game and mod lookup.</summary>
    public static int FormTypeId => 0x16;

    /// <summary><c>RE::Script::CompileAndRun(RE::ScriptCompiler*, RE::COMPILER_NAME, RE::TESObjectREFR*)</c></summary>
    public void CompileAndRun(nint compiler, int compilerIndex, TESObjectREFR? ownerObject) =>
        Bindings.Script.CompileAndRun(Handle, compiler, compilerIndex, ownerObject?.Handle ?? 0);

    /// <summary><c>RE::Script::GetProcessScripts()</c></summary>
    public static bool GetProcessScripts() =>
        Bindings.Script.GetProcessScripts();

    /// <summary><c>RE::Script::SetProcessScripts(bool)</c></summary>
    public static void SetProcessScripts(bool processScripts) =>
        Bindings.Script.SetProcessScripts(processScripts);

    /// <summary><c>RE::Script::SetText(std::basic_string_view&lt;char, std::char_traits&lt;char&gt;&gt;)</c></summary>
    public void SetText(nint text) =>
        Bindings.Script.SetText(Handle, text);
}
