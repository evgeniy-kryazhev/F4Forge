using F4Forge.Net.Operations;

namespace F4Forge.Net.Game.Settings.Commands;

/// <summary>Invokes a native INI operation on a concrete collection.</summary>
/// <param name="Collection">The regular INI or INI preferences collection.</param>
/// <param name="Operation">The engine operation to execute.</param>
/// <param name="Name">A single key for read or write, or null to operate on the whole collection.</param>
public sealed record SynchronizeSettings(SettingCollection Collection, SettingFileOperation Operation, string? Name = null)
    : ICommand<bool>
{
    /// <inheritdoc />
    public string MethodName => "game.settings.synchronize";

    /// <inheritdoc />
    public object Arguments => new { Collection, Operation, Name };
}
