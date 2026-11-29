namespace F4Forge.Settings;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::INISettingCollection</c>.</summary>
public sealed class INISettingCollection : CommonLibObject
{
    internal INISettingCollection(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static INISettingCollection? FromHandle(nint address) => address == 0 ? null : new INISettingCollection(address);

    /// <summary><c>RE::INISettingCollection::GetSetting(std::basic_string_view&lt;char, std::char_traits&lt;char&gt;&gt;)</c></summary>
    public Setting? GetSetting(nint name)
    {
        var result = Bindings.INISettingCollection.GetSetting(Handle, name);
        return ShareLifetime(Setting.FromHandle(result));
    }

    /// <summary><c>RE::INISettingCollection::GetSingleton()</c></summary>
    public static INISettingCollection? GetSingleton()
    {
        var result = Bindings.INISettingCollection.GetSingleton();
        return INISettingCollection.FromHandle(result);
    }
}
