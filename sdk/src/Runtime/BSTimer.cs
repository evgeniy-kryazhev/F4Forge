namespace F4Forge.Runtime;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSTimer</c>.</summary>
public sealed class BSTimer : CommonLibObject
{
    internal BSTimer(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSTimer? FromHandle(nint address) => address == 0 ? null : new BSTimer(address);

    /// <summary><c>RE::BSTimer::GetSingleton()</c></summary>
    public static BSTimer? GetSingleton()
    {
        var result = Bindings.BSTimer.GetSingleton();
        return BSTimer.FromHandle(result);
    }

    /// <summary><c>RE::BSTimer::QGlobalTimeMultiplier()</c></summary>
    public static float QGlobalTimeMultiplier() =>
        Bindings.BSTimer.QGlobalTimeMultiplier();

    /// <summary><c>RE::BSTimer::QGlobalTimeMultiplierTarget()</c></summary>
    public static float QGlobalTimeMultiplierTarget() =>
        Bindings.BSTimer.QGlobalTimeMultiplierTarget();

    /// <summary><c>RE::BSTimer::SetGlobalTimeMultiplier(float, bool)</c></summary>
    public void SetGlobalTimeMultiplier(float mult, bool now) =>
        Bindings.BSTimer.SetGlobalTimeMultiplier(Handle, mult, now);
}
