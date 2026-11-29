namespace F4Forge.Settings;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::INIPrefSettingCollection</c>.</summary>
public sealed class INIPrefSettingCollection : CommonLibObject
{
    internal INIPrefSettingCollection(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static INIPrefSettingCollection? FromHandle(nint address) => address == 0 ? null : new INIPrefSettingCollection(address);

    /// <summary><c>RE::INIPrefSettingCollection::GetSingleton()</c></summary>
    public static INIPrefSettingCollection? GetSingleton()
    {
        var result = Bindings.INIPrefSettingCollection.GetSingleton();
        return INIPrefSettingCollection.FromHandle(result);
    }
}
