# F4Forge SDK

## Plugin configuration

A plugin registers its settings through `PluginContext.Configuration`. The context reflects public instance properties with public getters and setters, including inherited properties. Indexers and init-only properties are excluded. The returned object stays live for the plugin session.

```csharp
using F4Forge.Configuration;
using F4Forge.Plugins;

public sealed class LootSettings : IConfiguration
{
    public int Radius { get; set; } = 15;
}

public sealed class LootPlugin : IPlugin
{
    public void Start(PluginContext context)
    {
        var configuration = context.Configuration;
        var settings = configuration.AddConfiguration<LootSettings>();
        configuration.Changed += (_, change) =>
        {
            if (ReferenceEquals(change.Configuration, settings))
            {
                context.Log.Info($"{change.PropertyName} changed from {change.OldValue} to {change.NewValue}.");
            }
        };
        configuration.SetValue(settings, nameof(LootSettings.Radius), 30);
    }
}
```

Use `AddConfiguration(() => new LootSettings { Radius = 20 })` for custom construction. Registering the same type again returns the original instance. Registration restores saved values before returning. Context edits persist in a JSON file under `<assembly name>.settings` alongside the plugin DLL. A direct assignment updates the object only. `SetValue` raises `Changed` synchronously on the editing thread when the value returned by the setter's corresponding getter has changed. The event includes both values.

When Dear Modding UI is installed, each plugin with registered configurations gets its own settings page under **F4Forge**, named after its assembly. A single configuration shows its fields directly. Multiple configurations appear as sections on the plugin page. Edits use `SetValue`, so they update the running plugin, persist the new value and raise `Changed` just like an edit made by the plugin itself. Configurations also work without a UI.

To provide your own configuration UI, implement `IConfigurationView` alongside `IPlugin`. After discovery and each replacement, `Attach` receives the current contexts of successfully started plugins. Replace cached sections and release subscriptions to superseded contexts. A view uses `Sections` to discover settings, `GetValue` to read them, and `SetValue` to edit them. The loader uses the built-in Dear Modding UI view when no plugin supplies a view.

Add the `F4Forge.Net` NuGet package to your .NET 10 Windows x64 plugin project. Use the package version matching the installed F4Forge host. A plugin targeting host 0.4.0 uses this reference.

```xml
<PackageReference Include="F4Forge.Net" Version="0.4.0" ExcludeAssets="runtime" />
```

When developing against a source checkout, you can reference `sdk/src/F4Forge.Net.csproj` directly. Deploy the plugin DLL in `Data/F4Forge/` or a subfolder such as `Data/F4Forge/<plugin>/`. The host searches recursively and supplies the SDK assembly.

```csharp
using F4Forge.Actors;
using F4Forge.Plugins;

public sealed class DeathLogPlugin : IPlugin
{
    public void Start(PluginContext context)
    {
        context.Log.Info("DeathLog started.");
        void LogDeath(Actor victim)
        {
            if (Player.GetSingleton() is { } player && victim == player)
            {
                context.Log.Info($"Player {victim.FormId:X8} died.");
            }
        }
        ActorEvents.OnDeath += LogDeath;
    }
}
```

`context.Log.Debug`, `Info`, `Warn`, and `Error` append UTF-8 messages to `Data/F4SE/Plugins/F4Forge/Net.log`. Each plugin entry includes a UTC timestamp, severity and assembly name. Use `context.Log.Error("Loading settings failed.", exception)` to include exception details.

`Player.GetSingleton()` reads the current player and returns null when unavailable. `Actor.Handle` exposes the borrowed native address for calls through `Bridge.Invoke`. Use actor references only while their game objects are alive.

### Reloading one plugin

After copying the rebuilt DLL and its managed dependencies into their installation folder, a managed plugin can request a restart through its host-provided context. Pass the DLL path relative to `Data/F4Forge`.

```csharp
bool queued = context.RequestReload("HelloWorld/HelloWorld.dll");
```

The call returns true when the host queues the requested plugin. Repeated requests before processing coalesce. The F4SE game-thread task prepares the replacement, drains active SDK event handlers and calls `Stop()` on the old instance. The host unloads its context and calls `Start(context)` on a fresh instance. Check `Data/F4SE/Plugins/F4Forge/Net.log` for the result.

Every `IPlugin` supports this command. Override the optional `Stop()` to cancel and join background work, dispose timers and detach from external publishers. The SDK removes bridge subscriptions owned by the unloading plugin. In-memory fields start fresh and registered settings restore from the existing JSON files.

An unreadable DLL or invalid entry point leaves the current instance running. If `Stop()` throws, the host suspends SDK callbacks to that instance and retries its cleanup on the next request. If the replacement fails in `Start()`, the slot stays offline. Correct the DLL and repeat the command.

### Actors and the player

`Actor.Find(formId)` resolves a live actor reference. `Player.Current` exposes player-specific operations and its `Actor` property provides the shared actor API. For example, a plugin can read the player's position, level and perk rank from a game callback.

```csharp
if (Player.Current is { } player && Perk.Find(perkFormId) is { } perk)
{
    var actor = player.Actor;
    var (heading, looking) = actor.GetEyeAngles();
    context.Log.Info($"Level {actor.Level}, position {actor.Position}, eye angles {heading}/{looking}");
    context.Log.Info($"Perk rank {actor.GetPerkRank(perk)}, difficulty {player.Difficulty}");
}
```

The SDK covers the catalogued methods declared by `RE::Actor` and `RE::PlayerCharacter`. Some engine operations require borrowed native objects such as an equipment instance or a perk visitor. The corresponding SDK methods document their C++ argument types. Dispose returned `NativeValue` objects on the appropriate engine thread.

For actor-specific event sources, subscribe to an event such as `ActorEvents.OnPerkValueChanged` and call `actor.ObserveEvents()` on each live actor of interest. `player.ObserveEvents()` also enables the player's four additional sources. Registration is idempotent. Subscribers receive all observed sources, and the sender holds the native event-source address. Global events such as `ActorEvents.OnEnterSneaking` and `ActorEvents.OnDeath` are available without instance registration.

Import `F4Forge.Game` and subscribe in `IPlugin.Start` to receive game events on the thread that raised them.

```csharp
GameEvents.OnGameLoaded += (_, _) => context.Log.Info("Game loaded.");
GameEvents.OnBeforeNewOrLoadCompleted += (_, _) => context.Log.Debug("New game or load is about to complete.");
GameEvents.OnCellFullyLoaded += (_, args) => context.Log.Debug($"Loaded cell at 0x{args.Cell:X}.");
GameEvents.OnObjectLoadChanged += (_, args) =>
    context.Log.Debug($"Object {args.FormID:X8}: loaded={args.Loaded}");
```

`OnDeath` delivers the deceased actor on the thread that raised the event. Use `ActorEvents.OnDeath -= LogDeath` to unsubscribe. Import `F4Forge.Bridge` for `Bridge`, `Bindings`, and `Events`. A plugin that also needs the killer or the dying phase can subscribe to `Events.TESDeathEvent` through `Bridge.On`. Generated methods are available through `Bindings`, for example `Bindings.Actor.IsInCombat(victim.Handle)`.

## CommonLibF4 operations by feature

SDK types live in the namespace for their feature. For example, use `F4Forge.Camera.PlayerCamera`, `F4Forge.Weather.Sky`, `F4Forge.Inventory.BGSInventoryItem`, and `F4Forge.Audio.BSSoundHandle`. The corresponding directories under `sdk/src` use the same names. XML documentation on the typed operations gives the original C++ signature, including its parameter types and const qualifiers.

```csharp
using F4Forge.Camera;
using F4Forge.Game;

var calendar = Calendar.GetSingleton();
if (calendar is not null && PlayerCamera.GetSingleton() is { } camera
    && camera.TryGetPosition(out var position))
{
    context.Log.Info($"Month {calendar.GetMonth()}, camera at {position}");
}
```

Use `GameForm.Find<T>` and `LoadedMod.LookupForm<T>` for concrete records implementing `IGameForm<T>`, including `TESObjectWEAP`, `TESObjectCELL` and `TESWeather`. Existing SDK objects can also supply the exact native type for another operation, for example `actor.AsTESObjectREFR()` and `quest.AsTESQuest()`.

Pointer results are borrowed. Keep their source alive and follow the const, buffer length and thread contracts of the original operation. A method returning `OwnedValue<T>` constructs native storage. Read its typed object through `Value` and dispose it on the appropriate engine thread:

```csharp
using var axis = F4Forge.Geometry.NiPoint3.Create(0f, 0f, 1f);
float squaredLength = axis.Value.SqrLength();
```

Opaque records returned by value use `NativeValue`. Native callbacks, raw buffers and some engine-specific parameters still require a compatible native address. The allocation and deletion operators expose the original CommonLibF4 memory operations. Objects borrowed from the game remain game-owned.

Events are also grouped by feature. Use `WorldEvents.OnActivated`, `InventoryEvents.OnContainerChanged`, `InputEvents.OnThumbstick` or `PipboyEvents.OnPipboyLight` for their generated payloads. For an instance event, attach each live source on its notifying thread using the observer documented on the event, then handle notifications from the attached sources. For example:

```csharp
using F4Forge.Inventory;

if (ActorEquipManager.GetSingleton() is { } manager)
{
    InventoryEvents.OnEquipmentChanged += (_, change) =>
        context.Log.Info($"Equipment change {change.ChangeType}, stack {change.StackID}");
    manager.ObserveEquipmentChanges();
}
```

## Forms and loaded mods

Import `F4Forge.Forms` to resolve forms by runtime ID, editor ID or file-local ID after game data is ready. `GameForm.Find<T>`, `GameForm.FindByEditorId<T>` and `LoadedMod.LookupForm<T>` check the native record type and return null for a missing form or a type mismatch. The SDK supplies typed views for `Actor`, `Perk`, `Faction`, and `ActorAttribute`. Plugins can implement `IGameForm<T>` for additional record types.

```csharp
// The indices and local ID in this example stand for values from the current load order.
var regular = LoadedMod.FindRegular(0x02);
var light = LoadedMod.FindLight(0x123);
uint? runtimeId = light?.LookupFormId(0xABC);
Perk? perk = light?.LookupForm<Perk>(0xABC);
GameForm? record = regular?.LookupForm(0x12345);
if (runtimeId is uint id && LoadedMod.FindOwner(id) is { } owner)
{
    context.Log.Info($"Mod index {owner.Index:X}, light {owner.IsLight}");
}
```

Use at most 24 bits for a regular mod's local ID and 12 bits for a light mod's local ID. Resolving an ID uses the current load order. Looking up a form also checks the game's form table. Mod and form objects borrow engine addresses. Reacquire them when the game's data changes.

`LoadedMod.FindByNativeName` searches both loaded collections with a live `std::string_view`, such as the result of `Bindings.TESFile.GetFilename`. The caller owns this `NativeValue` and must dispose it. The current binding catalog has no general conversion between a managed filename and `std::string_view`.

## Quests

Import `F4Forge.Quests` and use `Quest.Find(runtimeFormId)` after game data is ready. For a quest defined in a mod, use `loadedMod.LookupForm<Quest>(localId)`. Both return null if the record is missing or has a different type.

```csharp
if (Quest.Find(questFormId) is { } quest && !quest.SetStage(20))
{
    context.Log.Warn("The game rejected quest stage 20.");
}
```

`SetStage` accepts a `ushort` stage number and returns the result of `TESQuest.SetStage`. Choose a stage defined by the quest.

## Actor inventory and equipment

Pass the item's base `GameForm` to `actor.Inventory.GetItemCount(item)`, `actor.Equipment.Equip(item)` or `actor.Equipment.Unequip(item)`. For example, to equip one copy from the player's inventory:

```csharp
if (Player.GetSingleton() is { } actor && GameForm.Find(itemFormId) is { } item)
{
    if (actor.Inventory.GetItemCount(item) > 0 && actor.Equipment.Equip(item))
    {
        context.Log.Info($"Equipped item {item.Id:X8}.");
    }
}
```

`TryGetItemCount(item, out var count)` preserves the game's success flag and accepts `countComponent: true` for crafting components. Equipment calls default to one item from stack 0 and let the engine choose the slot. Use the optional `count` and `stackId` arguments to target another quantity or stack. Both operations request immediate processing with sounds and return false if the form is not a bound object, the equipment manager is unavailable, or the game rejects the request. Use these views on the game thread while the actor and form are alive.

## World objects

Import `F4Forge.World` to work with placed references. `WorldObject.Find(runtimeFormId)`, `GameForm.As<WorldObject>()` and `LoadedMod.LookupForm<WorldObject>(localId)` recognize reference-derived records, including actors. A missing reference or a base item record returns null. Use `Actor.AsWorldObject()` when you already have an actor.

```csharp
if (Player.GetSingleton() is { } player && WorldObject.Find(referenceFormId) is { } target)
{
    var origin = player.AsWorldObject();
    var distance = origin.DistanceTo(target);
    context.Log.Info($"Target {target.FormId:X8} at {target.Position}, distance {distance}");
}
```

`Position` reads and writes a `System.Numerics.Vector3` in game units. Both `DistanceTo` and `DistanceSquaredTo` accept a world object or a point. For reference-to-reference queries the SDK passes `disabled: false` and `sameSpace: true` by default. The squared variant also defaults to `diffZHeight: true`.

`WorldObject` wraps the 177 catalogued reference operations, including linked references, parent cells, inventory, ownership and 3D. The remaining 18 entries on `Bindings.TESObjectREFR` allocate or free C++ storage. World objects borrow their native references. For operations involving other native records, the method documentation gives the expected C++ types and identifies owned results that need disposal.

## Menus

Import `F4Forge.UI`. Use the engine menu name, such as `"PipboyMenu"` or `"PauseMenu"`. `Menus.IsOpen(name)` returns false when the menu is closed, unknown, or the UI is unavailable.

```csharp
bool pipboyOpen = Menus.IsOpen("PipboyMenu");
Menus.OnOpenClose += (_, change) =>
{
    if (change.MenuName == "PipboyMenu")
    {
        context.Log.Info(change.Opening ? "Pip-Boy opened." : "Pip-Boy closed.");
    }
};
```

Subscribe in `IPlugin.Start`. The SDK registers the UI source automatically. If startup precedes UI availability, it retries on menu updates. Delivery starts once the source is attached. Each handler runs synchronously on the notifying thread. Use `-=` with the same handler to unsubscribe.

## Keyboard and mouse input

Import `F4Forge.Input` and subscribe in `IPlugin.Start` to observe the input that Fallout 4 delivers to `MenuControls`. Button codes are specific to the device. The example logs the first press of a keyboard key (`Device == 0`) or mouse button (`Device == 1`).

```csharp
InputEvents.OnButton += (_, button) =>
{
    if (button.Device is 0 or 1 && button.Value != 0 && button.HeldDownSecs == 0)
    {
        context.Log.Info($"Device {button.Device} pressed button {button.IdCode}.");
    }
};
```

`OnCharacter` supplies `CharCode`, `OnMouseMove` supplies relative `MouseInputX` and `MouseInputY`, and `OnCursorMove` supplies `CursorPosX` and `CursorPosY`. All four handlers receive copied values synchronously with a null sender. Plugins can also subscribe directly, for example with `Bridge.On<Events.ButtonEvent>(Events.ButtonEvent.Name, handler)`.
