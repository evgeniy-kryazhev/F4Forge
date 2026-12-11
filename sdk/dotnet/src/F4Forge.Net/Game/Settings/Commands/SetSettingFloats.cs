using F4Forge.Net.Operations;

namespace F4Forge.Net.Game.Settings.Commands;

/// <summary>Validates an entire batch before updating any setting in memory.</summary>
/// <param name="Collection">The concrete collection containing the settings.</param>
/// <param name="Updates">The unique settings and their new values.</param>
public sealed record SetSettingFloats(SettingCollection Collection, IReadOnlyList<FloatSettingUpdate> Updates)
    : ICommand<int>
{
    /// <inheritdoc />
    public string MethodName => "game.settings.set_floats";

    /// <inheritdoc />
    public object Arguments => new { Collection, Updates };
}
