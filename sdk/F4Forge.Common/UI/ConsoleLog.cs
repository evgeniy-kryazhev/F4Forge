namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::ConsoleLog</c>.</summary>
public sealed class ConsoleLog : CommonLibObject
{
    internal ConsoleLog(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ConsoleLog? FromHandle(nint address) => address == 0 ? null : new ConsoleLog(address);

    /// <summary><c>RE::ConsoleLog::AddString(const char *)</c></summary>
    public void AddString(nint str) =>
        Bindings.ConsoleLog.AddString(Handle, str);

    /// <summary><c>RE::ConsoleLog::GetSingleton()</c></summary>
    public static ConsoleLog? GetSingleton()
    {
        var result = Bindings.ConsoleLog.GetSingleton();
        return ConsoleLog.FromHandle(result);
    }

    /// <summary><c>RE::ConsoleLog::Print(const char *, char *)</c></summary>
    public void Print(nint fmt, nint args) =>
        Bindings.ConsoleLog.Print(Handle, fmt, args);

    /// <summary>Writes one UTF-8 line to the game console.</summary>
    public unsafe void PrintLine(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var bytes = System.Text.Encoding.UTF8.GetBytes(text + "\n\0");
        fixed (byte* line = bytes)
        {
            Bindings.ConsoleLog.AddString(Handle, (nint)line);
        }
    }

    /// <summary><c>RE::ConsoleLog::SetUseConsoleOverlay(bool)</c></summary>
    public void SetUseConsoleOverlay(bool @value) =>
        Bindings.ConsoleLog.SetUseConsoleOverlay(Handle, @value);
}
