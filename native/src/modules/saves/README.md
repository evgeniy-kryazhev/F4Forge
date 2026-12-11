# Saved plugin data

`save_data.cpp` lets plugins keep their own data with each saved game. The engine-free
store lives in `save_data_store.h/.cpp`, the routes in `save_data_routes.h/.cpp`; both
are tested by `native/src/tests/saves/`. Managed plugins use `GameSaveData` from
`F4Forge.Net.Saves`:

```csharp
var saveData = new GameSaveData(context);              // or new GameSaveData(context, "MyMod")

context.Subscribe<SaveLoadedEvent>(_ =>
{
    var progress = saveData.GetString("progress");     // null in a save without data
});

saveData.SetString("progress", "chapter-2");           // written on the next save
```

## Routes

`pluginId` is filled in by `GameSaveData`; `data` is base64, which is how .NET sends `byte[]`.

| Route | Arguments | Result |
| --- | --- | --- |
| `saves.set_data` | `pluginId`, `key`, `data` | `true` |
| `saves.get_data` | `pluginId`, `key` | `data`, or null when the key has no data |
| `saves.remove_data` | `pluginId`, `key` | `true` when an entry was removed |
| `saves.list_keys` | `pluginId` | Keys, sorted by UTF-8 bytes |
| `saves.list_plugins` | — | Save IDs with data, including plugins that are not installed |
| `saves.resolve_form_id` | `formId` | The form ID in the current load order, or null when its plugin is gone |

## Plugin identity

Each plugin's data belongs to its save ID: by default the plugin's assembly file name,
or a stable ID passed to `GameSaveData`. Pass one if the assembly may be renamed. An ID is
1–128 characters from `A–Z a–z 0–9 . _ -`. Every route works only inside the given ID.

Isolation is by convention. The native side cannot tell which plugin is calling, and
managed plugins run in the game process with full trust, so a plugin that calls the
routes by hand with another ID can read or change that plugin's data. The facade
exists to prevent accidents, not to stop a hostile plugin.

## Safety

1. **The game's save is never touched.** Data is written only to the F4SE co-save
   (`.f4se`, next to the save) under F4Forge's unique ID `F4FG` (`0x46344647`), which
   must never change. Removing a plugin, or F4Forge itself, leaves the game save
   loadable. Removing F4Forge drops all plugin data at the next save, because F4SE
   only writes records for installed F4SE plugins.
2. **Data of removed plugins is kept.** The store treats every entry as opaque bytes and
   writes all of them back, whether or not their plugin is installed, so removing and
   re-adding a plugin keeps its data. Nothing about a missing plugin can fail a load.
   `saves.list_plugins` shows every save ID with data; compare it with the installed
   plugins to find orphaned data, and use `saves.remove_data` to clean it up.
3. **Corrupt records are skipped.** Each entry is one co-save record, type `DATA`,
   version 1, with payload `u16 pluginIdLength, pluginId, u16 keyLength, key,
   u32 valueLength, value` (little-endian, UTF-8 without terminators). A record with an
   unknown type or version, lengths that do not match the record, or an invalid ID or key
   is skipped and logged to `F4Forge.log`; the other records still load. The callbacks
   catch every exception and never call the channel or managed code.
4. **Limits are checked when data is set,** never at save time: keys are 1–256 bytes of
   UTF-8 without NUL, one value is at most 256 KiB, and all data in a save, including
   that of removed plugins, is at most 16 MiB. A save never fails to load because of these
   limits: loading does not check the total.
5. **Data never leaks between saves.** F4SE's revert callback clears the store before
   another save loads and when a new game starts. Plugins should read their data after
   `game.save.loaded`, and must not expect it during `game.new`.
6. **Form IDs are the plugin's responsibility.** A form ID stored in plugin data keeps
   the load order of the moment it was saved. After each load, pass it to
   `saves.resolve_form_id` (`GameSaveData.ResolveFormId`), which wraps F4SE's
   `ResolveFormID`: it returns the current ID, or null if the form's plugin was removed.
   It fails until a saved game has been loaded, and after a new game starts.

The callbacks are registered once, when F4Forge loads, because F4SE cannot remove them.
They keep loading and writing the store even while the framework is stopped, so a save
made then loses nothing; only the routes are removed on shutdown.

## Verification

```powershell
xmake f -P native/src/tests/saves -m releasedbg -y
xmake -P native/src/tests/saves -j 2
xmake run -P native/src/tests/saves F4Forge.Saves.Tests
dotnet test tests/dotnet/F4Forge.Net.Tests/F4Forge.Net.Tests.csproj -c Release --filter SaveDataTests
```

**In-game verification is still required:** save and reload with data; load a save made
before F4Forge was installed; remove a plugin, save, re-add it and load; remove F4Forge
and load the save; load another save and start a new game to check that data is cleared;
and resolve a stored form ID after changing the load order.
