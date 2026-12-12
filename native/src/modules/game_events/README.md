# Game events

The `game_events` native component connects F4SE/CommonLib sources to the existing
event channel. The bridge and adapter registry live here; event implementations
belong to their game subsystems. All payloads use the channel's `IDataSerializer`.

| Subsystem | Native event files | SDK namespace and directory |
| --- | --- | --- |
| Game lifecycle | `native/src/modules/game/events/` | `F4Forge.Net.Game.Events` / `Game/Events/` |
| Saved games | `native/src/modules/saves/events/` | `F4Forge.Net.Saves.Events` / `Saves/Events/` |
| Actors | `native/src/modules/actors/events/` | `F4Forge.Net.Actors.Events` / `Actors/Events/` |
| Player movement | `native/src/modules/player/events/` | `F4Forge.Net.Player.Events` / `Player/Events/` |
| Menus and UI | `native/src/modules/ui/events/` | `F4Forge.Net.UI.Events` / `UI/Events/` |
| Inventory | `native/src/modules/inventory/events/` | `F4Forge.Net.Inventory.Events` / `Inventory/Events/` |
| Crafting | `native/src/modules/crafting/events/` | `F4Forge.Net.Crafting.Events` / `Crafting/Events/` |

The SDK paths above are relative to `sdk/dotnet/src/F4Forge.Net/`. Each notification
implements `IGameEvent` and declares its stable `EventName`. All subsystems use
the same three `context.Subscribe<TEvent>(handler)` overloads.

```csharp
using F4Forge.Net.Actors.Events;
using F4Forge.Net.Events;
using F4Forge.Net.Player.Events;
using F4Forge.Net.Saves.Events;
using F4Forge.Net.Logging;

// Inside IPlugin.StartAsync(PluginContext context, CancellationToken cancellationToken):
context.Subscribe<SaveLoadedEvent>(notification =>
{
    context.LogInfo($"Save loaded: {notification.Success}");
});

context.Subscribe<ActorDiedEvent>(notification =>
{
    if (notification.IsPlayer)
    {
        context.LogInfo("The player died");
    }
});

context.Subscribe<PlayerLocationChangedEvent>(notification =>
{
    context.LogInfo($"Location: {notification.NewLocationFormId:X8}");
});
```

All subscription overloads return `IDisposable`. Subscriptions made through `context.Events`
are removed when the plugin stops. Disposing a subscription early is also supported.

## Available notifications

| Channel name | SDK record | Payload |
| --- | --- | --- |
| `game.runtime.loaded` | `RuntimeLoadedEvent` | Empty; F4SE's one-time startup notification |
| `game.data.ready` | `GameDataReadyEvent` | `Ready`: true or false, as reported by F4SE |
| `game.new` | `NewGameEvent` | Empty; new game created, world may still be loading |
| `game.save.loading` | `SaveLoadingEvent` | `SaveName` |
| `game.save.loaded` | `SaveLoadedEvent` | `SaveName`, `Success` (including failed loads) |
| `game.save.saving` | `SaveSavingEvent` | `SaveName` |
| `game.save.saved` | `SaveSavedEvent` | `SaveName`; save routine returned, success is not guaranteed |
| `game.actor.died` | `ActorDiedEvent` | `ActorFormId`, `KillerFormId`, `IsPlayer` |
| `game.player.cell.changed` | `PlayerCellChangedEvent` | `PreviousCellFormId`, `NewCellFormId` |
| `game.player.location.changed` | `PlayerLocationChangedEvent` | `PreviousLocationFormId`, `NewLocationFormId` |
| `game.menu.changed` | `MenuChangedEvent` | `MenuName`, `Opening` |
| `game.container.changed` | `ContainerChangedEvent` | `OldContainerFormId`, `NewContainerFormId`, `ItemFormId`, `Count`, `ReferenceFormId` |
| `game.inventory.changed` | `InventoryChangedEvent` | `OwnerFormId`, `ChangeType`, `ItemFormId`, `Count`, `StackIndex`; player only |
| `game.actor.equip.changed` | `ActorEquipChangedEvent` | `ActorFormId`, `ItemFormId`, `StackIndex`, `Equipped` |
| `game.object.loaded` | `ObjectLoadedEvent` | `FormId`, `Loaded` |
| `game.item.crafted` | `ItemCraftedEvent` | `WorkbenchFormId`, `RecipeFormId`, `CreatedItemFormId` |
| `game.item.modded` | `ItemModdedEvent` | `OwnerFormId`, `ItemFormId`, `AddedModFormIds`, `RemovedModFormIds` |

Wire properties use camelCase. IDs are unsigned 32-bit Form IDs; zero means absent or
unknown. `SaveName` is nullable and preserves F4SE's name, rather than constructing
a filesystem path. For load completion it is copied from the corresponding start
notification; an unmatched completion has a null name.

Death includes NPCs and the player, only when `TESDeathEvent.dead` is true. A missing
dying actor is ignored; a missing killer is zero. Cell events describe entry, suppress
duplicate IDs, and reset the previous ID to zero at a load/new-game boundary. The
first entry after that reset is reported with an unknown previous cell.

Cell boundaries and named `BGSLocation` boundaries are different. A named location
can change without the player changing cell, and either old/new location can be null.
The location adapter intercepts `TESActorLocationChangeEvent`, filters for the player,
copies IDs and calls the original handler before publishing. It does not poll.

Container changes come from `TESContainerChangedEvent` for every container, including
the player. A zero old container means the items came from the world or were created;
a zero new container means they were dropped or destroyed. `Count` is signed, as in
the engine.

Inventory changes come from `BGSInventoryListEvent::Event`. Every inventory list is
its own event source, so only the player's inventory is reported. The sink is moved
to the player's current list after a load or new game, because the list can be
replaced. It also moves when the player enters a cell, so entering the world without
a load or new game, for example with `coc` from the main menu, is covered, and when the
player's container changes, because the engine creates the player's list lazily on the
first change to an empty inventory. That first change is reported only as a container
change. During a save load the sink waits for `PostLoadGame`. `ChangeType` is one of `add_stack`, `changed_stack`, `add_new_item`,
`remove_item`, `clear` or `update_weight` (see `InventoryChangeType`); unknown engine
values are not published. Attaching or removing an object mod is reported as
`changed_stack`. `StackIndex` and `Count` are passed through as reported by the engine.

Equip changes come from the `ActorEquipManager` singleton, which is the
`ActorEquipManagerEvent::Event` source and reports the affected stack. `TESEquipEvent`
is not used: CommonLib exposes no event source for it, and it carries no stack
information. Object load events report a reference's 3D being loaded or unloaded.

Crafting uses `ItemCrafted::RegisterSink`. `WorkbenchFormId` is the base furniture,
not the workbench reference. `CreatedItemFormId` is the recipe's created object,
which can be a form list or leveled item; zero when absent.

`game.item.modded` intercepts `ExamineMenu::CreateModdedInventoryItem` (virtual slot
0x2A), which runs when a modification is confirmed at a workbench or inspect menu.
The adapter reads the stack the menu is modifying (`modItem` and `modStack`), calls
the original once, then reads the same menu position again and publishes the
difference of the attached mod lists. When the stack cannot be read after the change,
the item is still reported with empty mod lists. Power armor stations use their own
menu override of this slot and are not reported.

## Engine integration and extension

The F4SE listener is installed during component startup. Engine sources attach when
game data becomes ready; messages arriving later retry attachment if a singleton was
not yet available. Sources are detached when readiness becomes false and on shutdown.
F4SE exposes no listener removal, so its permanent callback becomes inactive after
shutdown. Shutdown waits for active adapter leases before releasing the channel.
Host shutdown must run outside event handlers, as for the rest of the SDK.

Callbacks start in the engine publisher's thread, which may differ between sources.
Async callbacks are tracked without making the publisher wait for their continuations.
No history is replayed and no automatic game-thread scheduling is performed.
Keep handlers short and never wait for another thread that needs the channel. A plugin
subscriber's exception is logged without preventing delivery to other subscribers.

Location interception uses `RE::VTABLE::GameScript__BasicEventHandler[16]`, resolved by
`REL::ID` through Address Library, and the `ProcessEvent` virtual slot. Item modification
interception uses `RE::VTABLE::ExamineMenu[0]` and the same install and restore rules. Its original
return value is preserved. Detachment restores the slot only if it still belongs to
this module, preserving hooks installed later by other plugins. The Core DLL remains
loaded while chained wrappers exist. The missing event payload declaration is local
to this module and has size/offset assertions; CommonLib is not modified.

References: [F4SE messaging contract](https://github.com/ianpatt/f4se/blob/master/f4se/PluginAPI.h),
[actual save/load payloads](https://github.com/ianpatt/f4se/blob/master/f4se/Hooks_SaveLoad.cpp),
[location event layout](https://github.com/Neanka/f4se/blob/master/f4se/f4seee/f4seeeEvents.h).
Address Library supplies addresses; event layouts and virtual slots still follow the
CommonLib version used to build Core. This change does not extend supported runtimes.

To add another event adapter, add a file under its subsystem's `events/` directory and an
`AdapterRegistration` with a unique name, message callback and cleanup callback.
An adapter can attach a new engine sink after `Runtime::DataReady()` becomes true.
Use `Runtime::Invoke` at native callback boundaries and publish copied values through
`Runtime::Publish`. Never retain borrowed engine event pointers. Lifecycle publication
has order 100 so the other adapters attach before plugins receive readiness notifications.
Save correlation resets run at order 50, before general lifecycle notifications.
Add its record implementing `IGameEvent` under that subsystem's SDK `Events/`
directory, with `EventName` matching the native publication. No extra subscription
methods or central event table are needed.
Only infrastructure shared by subsystems belongs in `game_events`. No transport
switch is needed.

## Other events found in the current headers

These are candidates, not events exposed by this module yet:

- `TESActivateEvent`: activation of an object and its activator.
- `TESHitEvent`: target, cause, weapon/projectile IDs and hit data.
- `TESQuestEvent::Event`: quest and change type; source discovery needs work.
- `TESCellFullyLoadedEvent`: a cell completed loading, distinct from player entry.
- `TESLocationClearedEvent`: a location was cleared, distinct from entering it.
- `TESFurnitureEvent`, `TESHarvestEvent`, `TESMagicEffectApplyEvent`: furniture,
  harvesting and applied effects.
- F4SE also reports input readiness, plugin load phases and save deletion.

## Verification

From the repository root:

```powershell
xmake f -P native/src/tests/game_events -m releasedbg -y
xmake -P native/src/tests/game_events -j 2
xmake run -P native/src/tests/game_events F4Forge.GameEvents.Tests
xmake f -P native/src/tests/item_events -m releasedbg -y
xmake -P native/src/tests/item_events -j 2
xmake run -P native/src/tests/item_events F4Forge.ItemEvents.Tests
dotnet test tests/dotnet/F4Forge.Net.Tests/F4Forge.Net.Tests.csproj -c Release
.\scripts\build-archive.ps1
```

The standalone native tests use the production runtime, lifecycle adapter and payload
translation/forwarding helpers with fake engine inputs. They do not invoke real engine
addresses. The .NET tests exercise all eleven wire contracts through the native
transport, subscription disposal, nullable payloads and subscriber error isolation.
`ItemEventTests` covers the six item and inventory contracts, zero IDs and empty mod lists.

**In-game verification is still required.** A successful build and automated tests do
not verify the engine's location payload or the Address Library vtable selection in a
running game. Check new game, successful/failed load, saving, player/NPC death, interior
and exterior cell transitions, BGSLocation changes within a cell, opening/closing menus,
and continued Papyrus location callbacks with the hook enabled. For item events, check
picking up, dropping and transferring items, player inventory changes after a load and
a new game, equipping and unequipping on the player and an NPC, crafting at a chemistry
or cooking station, and modifying a weapon and armor at a workbench, including
removing a mod.
