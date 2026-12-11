using F4Forge.Net.Game.Settings.Commands;
using F4Forge.Net.Game.Settings.Queries;
using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;
using F4Forge.Net.Plugins;
using F4Forge.Net.Threading;

namespace F4Forge.Net.Game.Settings;

/// <summary>Accesses native game settings and INI collections on the game thread after game data is ready.</summary>
public sealed class GameSettings
{
    private readonly IMessageChannel _messages;
    private readonly GameThread _gameThread;

    /// <summary>Creates a settings facade scoped to the owning plugin.</summary>
    /// <param name="context">The plugin context that owns requests and scheduled work.</param>
    public GameSettings(PluginContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _messages = context.Messages;
        _gameThread = new GameThread(context);
    }

    /// <summary>Looks up a setting by key.</summary>
    /// <param name="collection">The collection to search.</param>
    /// <param name="name">The engine setting key.</param>
    /// <param name="cancellationToken">Cancels work that has not started.</param>
    /// <returns>A snapshot, or null if the key does not exist.</returns>
    public Task<SettingSnapshot?> GetAsync(SettingCollection collection, string name, CancellationToken cancellationToken = default) =>
        _gameThread.RunAsync(() => _messages.Query(new GetSetting(collection, name)), cancellationToken);

    /// <summary>Updates a setting in memory.</summary>
    /// <param name="collection">The concrete collection containing the setting.</param>
    /// <param name="name">The engine setting key.</param>
    /// <param name="value">The value to store.</param>
    /// <param name="cancellationToken">Cancels work that has not started.</param>
    /// <returns>The resulting snapshot.</returns>
    public Task<SettingSnapshot> SetAsync(SettingCollection collection, string name, SettingValue value,
        CancellationToken cancellationToken = default) =>
        ExecuteAsync(new SetSetting(collection, name, value), cancellationToken);

    /// <summary>Updates floating-point values together after validating the entire batch.</summary>
    /// <param name="collection">The concrete collection containing every key.</param>
    /// <param name="updates">The unique keys and values to update.</param>
    /// <param name="cancellationToken">Cancels work that has not started.</param>
    /// <returns>The number of settings updated.</returns>
    public Task<int> SetFloatsAsync(SettingCollection collection, IReadOnlyList<FloatSettingUpdate> updates,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(updates);
        return ExecuteAsync(new SetSettingFloats(collection, updates.ToArray()), cancellationToken);
    }

    /// <summary>Registers a new setting in memory for the game process or until explicitly removed.</summary>
    /// <param name="collection">The concrete collection to add to.</param>
    /// <param name="name">The new key; its prefix must match the value type.</param>
    /// <param name="value">The initial value.</param>
    /// <param name="cancellationToken">Cancels work that has not started.</param>
    /// <returns>The newly registered setting.</returns>
    public Task<SettingSnapshot> AddAsync(SettingCollection collection, string name, SettingValue value,
        CancellationToken cancellationToken = default) =>
        ExecuteAsync(new AddSetting(collection, name, value), cancellationToken);

    /// <summary>Removes a setting registered through F4Forge.</summary>
    /// <param name="collection">The concrete collection containing the setting.</param>
    /// <param name="name">The setting to remove.</param>
    /// <param name="cancellationToken">Cancels work that has not started.</param>
    /// <returns>True if removed; false if absent.</returns>
    public Task<bool> RemoveAsync(SettingCollection collection, string name, CancellationToken cancellationToken = default) =>
        ExecuteAsync(new RemoveSetting(collection, name), cancellationToken);

    /// <summary>Synchronizes one INI setting or a whole INI collection using the engine.</summary>
    /// <param name="collection">The regular INI or INI preferences collection.</param>
    /// <param name="operation">The operation to perform.</param>
    /// <param name="name">A setting key, or null for a whole-collection operation.</param>
    /// <param name="cancellationToken">Cancels work that has not started.</param>
    /// <returns>The engine's success status.</returns>
    public Task<bool> SynchronizeAsync(SettingCollection collection, SettingFileOperation operation, string? name = null,
        CancellationToken cancellationToken = default) =>
        ExecuteAsync(new SynchronizeSettings(collection, operation, name), cancellationToken);

    private Task<TResult> ExecuteAsync<TResult>(ICommand<TResult> command, CancellationToken cancellationToken) =>
        _gameThread.RunAsync(() => _messages.Execute(command), cancellationToken);
}
