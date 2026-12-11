using F4Forge.Net.Operations;

namespace F4Forge.Net.Game.Settings.Commands;

/// <summary>Removes a setting registered with <see cref="AddSetting"/>; returns false if absent.</summary>
/// <param name="Collection">The concrete collection to remove from.</param>
/// <param name="Name">The engine setting key.</param>
public sealed record RemoveSetting(SettingCollection Collection, string Name) : ICommand<bool>
{
    /// <inheritdoc />
    public string MethodName => "game.settings.remove";

    /// <inheritdoc />
    public object Arguments => new { Collection, Name };
}
