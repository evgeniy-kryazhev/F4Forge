# Typed Queries and Commands

Classify every concrete SDK operation by its effect:

- A **query** reads data without changing state. Put it in the owning subsystem's
  `Queries/` directory, implement `IQuery<TResult>`, and call it through
  `context.Messages.Query(query)`.
- A **command** changes state or causes another side effect, such as writing a log.
  Put it in the owning subsystem's `Commands/` directory, implement `ICommand<TResult>`,
  and call it through `context.Messages.Execute(command)`. A command can return a
  value as well as an acknowledgement.
- `IFormQuery<TForm>` extends a `FormSnapshot?` query; `GameObjects.Query(query)` also creates a typed object representation.

Give each concrete operation one contract so the compiler can distinguish calls
to `Query` and `Execute`. Both paths use `IMessageChannel` for calls and responses;
`IEventChannel` delivers notifications.
The console API is in `F4Forge.Net.Console`; console handlers are not
`ICommand<TResult>` commands and retain the synchronous `AddHandler` contract.

The `Form`, `Reference`, and `Actor` types store object identity within the plugin's scope.
`IFormType<T>` defines validation of the stored description through `Matches` and creation
of a typed wrapper through `Create`. The shared `GameObjects.Query` executor uses
this contract without a type table. `Is<T>()` and `As<T>()` check the stored description;
the native operation checks the current game state when the object is actually accessed.

The shared `IOperation` defines `MethodName`, `Arguments`, and an optional `Validate(IMessageChannel)` method. The executor validates arguments and the plugin scope, then calls the existing channel. Only `Arguments` are serialized. The compiler infers the result type from the contract; there is no reflection, method table, or additional interop export.

```csharp
using F4Forge.Net.Actors.Commands;
using F4Forge.Net.Actors.Queries;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;
using F4Forge.Net.Player.Queries;

var objects = new GameObjects(context.Messages);
var player = objects.Query(new GetPlayer());
var health = objects.Query(new FormByEditorId<ActorValue>("Health"));
if (player is not null && health is not null)
{
    float current = context.Messages.Query(new GetActorValue(player, health));
    ReferenceSnapshot snapshot = context.Messages.Query(new GetReferenceSnapshot(player));
    bool applied = context.Messages.Execute(new SetActorBaseValue(player, health, 150));
}
```

`Execute` returns the native handler's response. A `false` value is preserved and does not automatically become an exception. For an operation with a different response, specify the appropriate `TResult`, such as a custom record describing the outcome of a change. Argument validation exceptions occur before entering the transport. Native response errors are reported through `MessageException`; local serializer errors retain their original type. The shared executor does not catch or replace these exceptions.

## Adding a Feature

For arbitrary data, a record in the feature's module is sufficient:

```csharp
using F4Forge.Net.Operations;

public sealed record GetInventoryCount(uint OwnerFormId) : IQuery<int>
{
    public string MethodName => "myplugin.inventory.count";
    public object Arguments => new { OwnerFormId };
}

public sealed record SetInventoryLimit(int Limit) : ICommand<bool>
{
    public string MethodName => "myplugin.inventory.set_limit";
    public object Arguments => new { Limit };
}
```

Calls: `context.Messages.Query(new GetInventoryCount(ownerId))` and `context.Messages.Execute(new SetInventoryLimit(100))`. Handlers for these methods must be implemented and registered separately in the appropriate module. SDK contracts describe the call but do not implement the game feature.

Keep shared contracts, the executor, and abstract bases in the SDK's root
[`Operations/`](../sdk/dotnet/src/F4Forge.Net/Operations/) directory. `FormOperation`
checks that a form belongs to the plugin's channel. `ActorValueOperation` adds a check
that the actor and actor value definition share a session; both `GetActorValue`
and `SetActorBaseValue` reuse it while declaring their own query or command contract.

The native handler resolves the ID again and checks the session generation, actual
type, and world readiness. Pass only the required IDs, session, and parameters through
`Arguments`; keep the `Form`, channel, and operation object local.

Existing operations are organized by purpose:

| Module | Queries | Commands |
| --- | --- | --- |
| `Player/Queries` | `GetPlayer` | — |
| `Objects/Queries` | `FormById`, `FormByPlugin`, `FormByEditorId`, `DescribeForm`, `GetReferenceSnapshot` | — |
| `Objects/Queries` (keywords, object mods, lists) | `GetKeywords`, `HasKeyword`, `DescribeObjectMod`, `GetObjectModsForLooseMod`, `FormListContains` | — |
| `Objects/Queries` (paged, run with `QueryPage`) | `FormsByType<TForm>`, `GetFormListEntries<TForm>` | — |
| `Actors` | `GetActorValue` | `SetActorBaseValue` |
| `Actors` (equipment, via `InventoryItemInstance`) | — | `EquipItem`, `UnequipItem`, `DropItem`, `ResetActor3D` |
| `Inventory` (stacks, via `InventoryItemInstance`) | `GetInventoryItems`, `GetInventoryItem` | `RemoveInventoryItem`, `SetItemDisplayName` |
| `Inventory` (object mods on stacks) | `CanAttachObjectMod` | `AttachObjectMod`, `RemoveObjectMod`; `AddItem` accepts optional `Mods` |
| `Inventory` (owners, totals and default contents) | `GetInventoryItemTotals`, `GetGoldAmount`, `GetContainerEntries` | `MergeInventoryStacks`, `ResetInventory`, `SetItemHealth` |
| `Inventory` (stack details, via `InventoryItemInstance`) | `GetInventoryStackStatus`, `GetAdjustedItemWeight`, `GetItemDamageTypes`, `GetItemResistances` | `SetStackEquipLocked` |
| `Inventory` (inventory lists; changes send no container events) | `GetInventoryListEntry`, `GetInventoryItemStacks` | `AddInventoryListItem`, `RemoveInventoryListItem`, `RemoveInventoryListStack`, `ClearInventoryList`, `FillInventoryList`, `CreateInventoryList`, `DestroyInventoryList`, `SetInventoryItemHealth` |
| `Inventory` (engine inventory handles) | `FindInventoryHandle`, `GetInventoryHandleItem` | `MergeInventoryHandleStacks` |
| `Inventory` (default contents edits, in memory only) | — | `AddContainerEntry`, `AddContainerEntries`, `RemoveContainerEntry` |
| `Inventory` (reference inventory and worn items) | `GetWeightInContainer`, `HasContainer`, `DoArmorSlotsOverlap` | `AddInventoryItem`, `AddWornItem`, `SetItemEquipLocked`, `RemoveAllWornObjects`, `SendContainerChanged` |
| `Diagnostics/Queries` | `GetDiagnosticOperations`, `GetHookStatuses`, `GetRegisteredMethods` | — |
| `Saves` (co-save data, via `GameSaveData`) | `GetSaveData`, `ListSaveDataKeys`, `ListSaveDataPlugins`, `ResolveSavedFormId` | `SetSaveData`, `RemoveSaveData` |
| `Logging/Commands` | — | `WriteLog` |

The convenience methods `GameDiagnostics.GetOperations`, `GameDiagnostics.GetHooks`, and `LogInfo`/`LogWarning`/`LogError` use these same contracts. The low-level `Messages.Call<TResult>(name, arguments)` remains available for dynamic methods and the transport's internal registration, dispatch, and diagnostic protocols.

## Game Thread and Lifetime

Both calls are synchronous and run on the caller's thread. They do not enqueue work, wait for other threads, or add asynchronous console commands. After `await`, use the existing dispatcher:

```csharp
using F4Forge.Net.Actors.Commands;
using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;
using F4Forge.Net.Player.Queries;
using F4Forge.Net.Threading;
using ActorValue = F4Forge.Net.Objects.ActorValue;

var gameThread = new GameThread(context);
var objects = new GameObjects(context.Messages);
bool applied = await gameThread.RunAsync(() =>
{
    var player = objects.Query(new GetPlayer());
    var health = objects.Query(new FormByEditorId<ActorValue>("Health"));
    if (player is null || health is null)
    {
        return false;
    }

    return context.Messages.Execute(new SetActorBaseValue(player, health, 150));
}, cancellationToken);
```

Cancellation before the block starts prevents execution; a synchronous operation that has already started is not forcibly interrupted. The plugin's channel rejects calls after shutdown. A contract may hold a safe managed object representation, but not a native pointer. Resolve objects again after loading a save.
