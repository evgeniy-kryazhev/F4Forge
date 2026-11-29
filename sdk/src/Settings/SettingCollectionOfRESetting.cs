namespace F4Forge.Settings;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::SettingCollection&lt;RE::Setting&gt;</c>.</summary>
public sealed class SettingCollectionOfRESetting : CommonLibObject
{
    internal SettingCollectionOfRESetting(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static SettingCollectionOfRESetting? FromHandle(nint address) => address == 0 ? null : new SettingCollectionOfRESetting(address);

    /// <summary><c>RE::SettingCollection&lt;RE::Setting&gt;::Add(RE::Setting*)</c></summary>
    public void Add(Setting? setting) =>
        Bindings.SettingCollectionOfRESetting.Add(Handle, setting?.Handle ?? 0);

    /// <summary><c>RE::SettingCollection&lt;RE::Setting&gt;::Close()</c></summary>
    public bool Close() =>
        Bindings.SettingCollectionOfRESetting.Close(Handle);

    /// <summary><c>RE::SettingCollection&lt;RE::Setting&gt;::Open(bool)</c></summary>
    public bool Open(bool write) =>
        Bindings.SettingCollectionOfRESetting.Open(Handle, write);

    /// <summary><c>RE::SettingCollection&lt;RE::Setting&gt;::ReadSetting(RE::Setting&amp;)</c></summary>
    public bool ReadSetting(Setting setting)
    {
        ArgumentNullException.ThrowIfNull(setting);

        return Bindings.SettingCollectionOfRESetting.ReadSetting(Handle, setting.Handle);
    }

    /// <summary><c>RE::SettingCollection&lt;RE::Setting&gt;::ReadSettings()</c></summary>
    public bool ReadSettings() =>
        Bindings.SettingCollectionOfRESetting.ReadSettings(Handle);

    /// <summary><c>RE::SettingCollection&lt;RE::Setting&gt;::ReadSettingsFromProfile()</c></summary>
    public bool ReadSettingsFromProfile() =>
        Bindings.SettingCollectionOfRESetting.ReadSettingsFromProfile(Handle);

    /// <summary><c>RE::SettingCollection&lt;RE::Setting&gt;::Remove(RE::Setting*)</c></summary>
    public void Remove(Setting? setting) =>
        Bindings.SettingCollectionOfRESetting.Remove(Handle, setting?.Handle ?? 0);

    /// <summary><c>RE::SettingCollection&lt;RE::Setting&gt;::WriteSetting(RE::Setting&amp;)</c></summary>
    public bool WriteSetting(Setting setting)
    {
        ArgumentNullException.ThrowIfNull(setting);

        return Bindings.SettingCollectionOfRESetting.WriteSetting(Handle, setting.Handle);
    }

    /// <summary><c>RE::SettingCollection&lt;RE::Setting&gt;::WriteSettings()</c></summary>
    public bool WriteSettings() =>
        Bindings.SettingCollectionOfRESetting.WriteSettings(Handle);
}
