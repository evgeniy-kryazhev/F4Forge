using F4Forge.Net.Operations;

namespace F4Forge.Net.Game.Settings.Commands;

/// <summary>Registers a new setting for the game process or until explicitly removed.</summary>
/// <param name="Collection">The concrete collection to add to.</param>
/// <param name="Name">A new key whose prefix matches the value's type.</param>
/// <param name="Value">The initial value.</param>
public sealed record AddSetting(SettingCollection Collection, string Name, SettingValue Value) : ICommand<SettingSnapshot>
{
    /// <inheritdoc />
    public string MethodName => "game.settings.add";

    /// <inheritdoc />
    public object Arguments => new { Collection, Name, Value };
}
