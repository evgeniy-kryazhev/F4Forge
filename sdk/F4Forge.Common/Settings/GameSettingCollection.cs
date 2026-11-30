namespace F4Forge.Settings;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::GameSettingCollection</c>.</summary>
public sealed class GameSettingCollection : CommonLibObject
{
    internal GameSettingCollection(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static GameSettingCollection? FromHandle(nint address) => address == 0 ? null : new GameSettingCollection(address);

    /// <summary><c>RE::GameSettingCollection::GetSetting(std::basic_string_view&lt;char, std::char_traits&lt;char&gt;&gt;)</c></summary>
    public Setting? GetSetting(nint name)
    {
        var result = Bindings.GameSettingCollection.GetSetting(Handle, name);
        return ShareLifetime(Setting.FromHandle(result));
    }

    /// <summary><c>RE::GameSettingCollection::GetSingleton()</c></summary>
    public static GameSettingCollection? GetSingleton()
    {
        var result = Bindings.GameSettingCollection.GetSingleton();
        return GameSettingCollection.FromHandle(result);
    }

    /// <summary><c>RE::GameSettingCollection::InitCollection()</c></summary>
    public static void InitCollection() =>
        Bindings.GameSettingCollection.InitCollection();
}
