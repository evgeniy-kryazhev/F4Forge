namespace F4Forge.Weather;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::Sky</c>.</summary>
public sealed class Sky : CommonLibObject
{
    internal Sky(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static Sky? FromHandle(nint address) => address == 0 ? null : new Sky(address);

    /// <summary><c>RE::Sky::ForceWeather(RE::TESWeather*, bool)</c></summary>
    public void ForceWeather(TESWeather? weather, bool @override) =>
        Bindings.Sky.ForceWeather(Handle, weather?.Handle ?? 0, @override);

    /// <summary><c>RE::Sky::GetSingleton()</c></summary>
    public static Sky? GetSingleton()
    {
        var result = Bindings.Sky.GetSingleton();
        return Sky.FromHandle(result);
    }

    /// <summary><c>RE::Sky::ReleaseWeatherOverride()</c></summary>
    public void ReleaseWeatherOverride() =>
        Bindings.Sky.ReleaseWeatherOverride(Handle);

    /// <summary><c>RE::Sky::ResetWeather()</c></summary>
    public void ResetWeather() =>
        Bindings.Sky.ResetWeather(Handle);
}
