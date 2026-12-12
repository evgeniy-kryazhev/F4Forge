using System.Collections.Concurrent;
using F4Forge.Net.Inventory.Commands;
using F4Forge.Net.Inventory.Events;
using F4Forge.Net.Inventory.Queries;
using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;
using F4Forge.Net.Player.Queries;
using F4Forge.Testing;

namespace F4Forge.GameTests.Inventory;

[GameTestSuite("Inventory")]
public sealed class ItemCountTests
{
    // How long AddItemPublishesInventoryChanged waits for the event; shorter than its timeout.
    private static readonly TimeSpan EventWait = TimeSpan.FromSeconds(5);

    [GameTest]
    [Covers(typeof(AddItem)), Covers(typeof(GetItemCount))]
    public void AddItemIncreasesTheCount(GameTestContext test)
    {
        var (player, stimpak) = PlayerAndStimpak(test);
        var before = test.Messages.Query(new GetItemCount(player, stimpak)) ?? 0;
        test.OnCleanup(() => test.Messages.Call<bool>("console.execute", new { Command = $"player.removeitem {VanillaForms.Stimpak:X8} 2" }));

        test.Assert.True(test.Messages.Execute(new AddItem(player, stimpak, 2)));
        test.Assert.Equal(before + 2, test.Messages.Query(new GetItemCount(player, stimpak)) ?? 0);
    }

    [GameTest(TimeoutSeconds = 10)]
    [Covers(typeof(InventoryChangedEvent)), Covers(typeof(ContainerChangedEvent)), Covers(typeof(AddItem))]
    public async Task AddItemPublishesInventoryChanged(GameTestContext test)
    {
        // Every inventory and container notification is recorded so that a missing event
        // fails with what did arrive instead of a bare timeout.
        var inventoryChanges = new ConcurrentQueue<InventoryChangedEvent>();
        var containerChanges = new ConcurrentQueue<ContainerChangedEvent>();
        using var inventorySubscription = test.Events.Subscribe<InventoryChangedEvent>(
            InventoryChangedEvent.EventName, notification => inventoryChanges.Enqueue(notification));
        using var containerSubscription = test.Events.Subscribe<ContainerChangedEvent>(
            ContainerChangedEvent.EventName, notification => containerChanges.Enqueue(notification));

        test.OnCleanup(() => test.Messages.Call<bool>("console.execute", new { Command = $"player.removeitem {VanillaForms.Stimpak:X8} 2" }));

        // The engine creates the player's inventory list on the first change to an empty
        // inventory, and that change is reported only as a container change. A first item
        // makes sure the list exists, so the test does not depend on earlier tests.
        var primed = test.ExpectEvent<ContainerChangedEvent>(notification =>
            notification.NewContainerFormId == VanillaForms.Player && notification.ItemFormId == VanillaForms.Stimpak);
        await AddStimpak(test);
        await primed;

        var changed = test.ExpectEvent<InventoryChangedEvent>(notification =>
            notification.OwnerFormId == VanillaForms.Player && notification.ItemFormId == VanillaForms.Stimpak);
        await AddStimpak(test);

        // Wait less than the test timeout so the failure can still be reported with details.
        var first = await Task.WhenAny(changed, Task.Delay(EventWait, test.CancellationToken));
        if (first != changed)
        {
            test.Fail(
                $"No InventoryChangedEvent for owner {VanillaForms.Player:X8} and item {VanillaForms.Stimpak:X8} " +
                $"within {EventWait.TotalSeconds} s.\n" +
                $"Inventory changes received: {Describe(inventoryChanges, DescribeInventoryChange)}\n" +
                $"Container changes received: {Describe(containerChanges, DescribeContainerChange)}");
        }
        await changed;
    }

    private static Task AddStimpak(GameTestContext test)
    {
        return test.Game(() =>
        {
            var (player, stimpak) = PlayerAndStimpak(test);
            test.Assert.True(test.Messages.Execute(new AddItem(player, stimpak, 1)));
        });
    }

    private static string Describe<TEvent>(IEnumerable<TEvent> notifications, Func<TEvent, string> describe)
    {
        var lines = notifications.Select(describe).ToList();
        return lines.Count == 0 ? "none" : "\n  " + string.Join("\n  ", lines);
    }

    private static string DescribeInventoryChange(InventoryChangedEvent change) =>
        $"{change.ChangeType}: owner {change.OwnerFormId:X8}, item {change.ItemFormId:X8}, count {change.Count}, stack {change.StackIndex}";

    private static string DescribeContainerChange(ContainerChangedEvent change) =>
        $"from {change.OldContainerFormId:X8} to {change.NewContainerFormId:X8}: item {change.ItemFormId:X8}, " +
        $"count {change.Count}, reference {change.ReferenceFormId:X8}";

    private static (Actor Player, Form Stimpak) PlayerAndStimpak(GameTestContext test)
    {
        var player = test.Assert.NotNull(test.Objects.Query(new GetPlayer()));
        var stimpak = test.Assert.NotNull(test.Objects.Query(new FormById<Form>(VanillaForms.Stimpak)));
        return (player, stimpak);
    }
}
