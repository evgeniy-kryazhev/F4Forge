namespace F4Forge.Scripting;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::SCRIPT_FUNCTION</c>.</summary>
public sealed class SCRIPTFUNCTION : CommonLibObject
{
    internal SCRIPTFUNCTION(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static SCRIPTFUNCTION? FromHandle(nint address) => address == 0 ? null : new SCRIPTFUNCTION(address);

    /// <summary><c>RE::SCRIPT_FUNCTION::GetConsoleFunctions()</c></summary>
    public static NativeValue GetConsoleFunctions() =>
        Bindings.SCRIPTFUNCTION.GetConsoleFunctions();

    /// <summary><c>RE::SCRIPT_FUNCTION::GetScriptFunctions()</c></summary>
    public static NativeValue GetScriptFunctions() =>
        Bindings.SCRIPTFUNCTION.GetScriptFunctions();

    /// <summary><c>RE::SCRIPT_FUNCTION::LocateConsoleCommand(const std::basic_string_view&lt;char, std::char_traits&lt;char&gt;&gt;)</c></summary>
    public static SCRIPTFUNCTION? LocateConsoleCommand(nint longName)
    {
        var result = Bindings.SCRIPTFUNCTION.LocateConsoleCommand(longName);
        return SCRIPTFUNCTION.FromHandle(result);
    }

    /// <summary><c>RE::SCRIPT_FUNCTION::LocateScriptCommand(const std::basic_string_view&lt;char, std::char_traits&lt;char&gt;&gt;)</c></summary>
    public static SCRIPTFUNCTION? LocateScriptCommand(nint longName)
    {
        var result = Bindings.SCRIPTFUNCTION.LocateScriptCommand(longName);
        return SCRIPTFUNCTION.FromHandle(result);
    }

    /// <summary><c>RE::SCRIPT_FUNCTION::SetParameters()</c></summary>
    public void SetParameters() =>
        Bindings.SCRIPTFUNCTION.SetParameters(Handle);
}
