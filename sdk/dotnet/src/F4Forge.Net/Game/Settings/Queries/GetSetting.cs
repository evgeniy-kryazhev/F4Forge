using F4Forge.Net.Operations;

namespace F4Forge.Net.Game.Settings.Queries;

/// <summary>Looks up a setting by name; returns null if the setting does not exist.</summary>
/// <param name="Collection">The collection to search.</param>
/// <param name="Name">The engine setting key.</param>
public sealed record GetSetting(SettingCollection Collection, string Name) : IQuery<SettingSnapshot?>
{
    /// <inheritdoc />
    public string MethodName => "game.settings.get";

    /// <inheritdoc />
    public object Arguments => new { Collection, Name };
}
