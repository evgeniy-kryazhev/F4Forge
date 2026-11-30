namespace F4Forge.Scripting;

using F4Forge.Bridge;
using F4Forge.Forms;

/// <summary>Operations on <c>RE::GameScript</c>.</summary>
public static class GameScript
{
    /// <summary><c>RE::GameScript::BindCObject(const RE::BSTSmartPointer&lt;RE::BSScript::Object, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;, const RE::GameScript::RefrOrInventoryObj &amp;, RE::BSScript::IVirtualMachine &amp;)</c></summary>
    public static void BindCObject(nint scriptObj, GameScriptRefrOrInventoryObj cobj, BSScriptIVirtualMachine vm)
    {
        ArgumentNullException.ThrowIfNull(cobj);
        ArgumentNullException.ThrowIfNull(vm);

        Bindings.GameScript.BindCObject(scriptObj, cobj.Handle, vm.Handle);
    }

    /// <summary><c>RE::GameScript::LogFormError(const RE::TESForm*, const char *, RE::BSScript::IVirtualMachine *, unsigned int, RE::BSScript::ErrorLogger::Severity)</c></summary>
    public static void LogFormError(TESForm? obj, nint error, BSScriptIVirtualMachine? vm, uint stackID, int severity) =>
        Bindings.GameScript.LogFormError(obj?.Handle ?? 0, error, vm?.Handle ?? 0, stackID, severity);
}
