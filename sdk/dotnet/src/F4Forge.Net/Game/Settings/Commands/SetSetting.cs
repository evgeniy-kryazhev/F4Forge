using F4Forge.Net.Operations;

namespace F4Forge.Net.Game.Settings.Commands;

/// <summary>Updates an existing setting in memory and returns its resulting state.</summary>
/// <param name="Collection">The concrete collection containing the setting.</param>
/// <param name="Name">The engine setting key.</param>
/// <param name="Value">The new value, matching the setting's native type.</param>
public sealed record SetSetting(SettingCollection Collection, string Name, SettingValue Value) : ICommand<SettingSnapshot>
{
    /// <inheritdoc />
    public string MethodName => "game.settings.set";

    /// <inheritdoc />
    public object Arguments => new { Collection, Name, Value };
}
