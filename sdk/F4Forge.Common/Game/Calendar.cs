namespace F4Forge.Game;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::Calendar</c>.</summary>
public sealed class Calendar : CommonLibObject
{
    internal Calendar(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static Calendar? FromHandle(nint address) => address == 0 ? null : new Calendar(address);

    /// <summary><c>RE::Calendar::GetHoursPassed() const</c></summary>
    public float GetHoursPassed() =>
        Bindings.Calendar.GetHoursPassed(Handle);

    /// <summary><c>RE::Calendar::GetMonth() const</c></summary>
    public uint GetMonth() =>
        Bindings.Calendar.GetMonth(Handle);

    /// <summary><c>RE::Calendar::GetSingleton()</c></summary>
    public static Calendar? GetSingleton()
    {
        var result = Bindings.Calendar.GetSingleton();
        return Calendar.FromHandle(result);
    }
}
