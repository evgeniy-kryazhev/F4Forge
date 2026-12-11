using System.Runtime.InteropServices;
using F4Forge.Net.Actors.Events;
using F4Forge.Net.Crafting.Events;
using F4Forge.Net.Events;
using F4Forge.Net.Interop;
using F4Forge.Net.Inventory.Events;
using F4Forge.Net.UI.Events;

namespace F4Forge.Net.Tests;

public sealed partial class ItemEventTests : IDisposable
{
    private readonly NativeChannel _channel = new(Create());

    [LibraryImport("F4Forge.TestTransport", EntryPoint = "TestCreate")]
    private static partial ChannelBinding Create();

    [LibraryImport("F4Forge.TestTransport", EntryPoint = "TestDestroy")]
    private static partial void Destroy();

    [Fact]
    public void ContainerChangedUsesNativeWireContract()
    {
        Verify("game.container.changed",
            new { oldContainerFormId = 0x14u, newContainerFormId = 0u, itemFormId = 0xFu, count = 25, referenceFormId = 0xFF000001u },
            new ContainerChangedEvent(0x14, 0, 0xF, 25, 0xFF000001));
    }

    [Fact]
    public void ContainerChangedKeepsZeroIdsAndSignedCount()
    {
        Verify("game.container.changed",
            new { oldContainerFormId = 0u, newContainerFormId = 0u, itemFormId = 0u, count = -1, referenceFormId = 0u },
            new ContainerChangedEvent(0, 0, 0, -1, 0));
    }

    [Theory]
    [InlineData("add_stack", InventoryChangeType.AddStack)]
    [InlineData("changed_stack", InventoryChangeType.ChangedStack)]
    [InlineData("add_new_item", InventoryChangeType.AddNewItem)]
    [InlineData("remove_item", InventoryChangeType.RemoveItem)]
    [InlineData("clear", InventoryChangeType.Clear)]
    [InlineData("update_weight", InventoryChangeType.UpdateWeight)]
    public void InventoryChangedUsesNativeWireContract(string wireType, string changeType)
    {
        Verify("game.inventory.changed",
            new { ownerFormId = 0x14u, changeType = wireType, itemFormId = 0x4822u, count = 1u, stackIndex = 2u },
            new InventoryChangedEvent(0x14, changeType, 0x4822, 1, 2));
    }

    [Fact]
    public void ActorEquipChangedUsesNativeWireContract()
    {
        Verify("game.actor.equip.changed",
            new { actorFormId = 0x14u, itemFormId = 0xDEu, stackIndex = 1u, equipped = true },
            new ActorEquipChangedEvent(0x14, 0xDE, 1, true));
        Verify("game.actor.equip.changed",
            new { actorFormId = 0x14u, itemFormId = 0u, stackIndex = 0u, equipped = false },
            new ActorEquipChangedEvent(0x14, 0, 0, false));
    }

    [Fact]
    public void ObjectLoadedUsesNativeWireContract()
    {
        Verify("game.object.loaded", new { formId = 0x1234u, loaded = false },
            new ObjectLoadedEvent(0x1234, false));
    }

    [Fact]
    public void ItemCraftedUsesNativeWireContract()
    {
        Verify("game.item.crafted", new { workbenchFormId = 0x10u, recipeFormId = 0x20u, createdItemFormId = 0x30u },
            new ItemCraftedEvent(0x10, 0x20, 0x30));
        Verify("game.item.crafted", new { workbenchFormId = 0u, recipeFormId = 0x20u, createdItemFormId = 0u },
            new ItemCraftedEvent(0, 0x20, 0));
    }

    [Fact]
    public void ItemModdedUsesNativeWireContract()
    {
        ItemModdedEvent? received = null;
        var count = 0;
        var subscription = _channel.Subscribe<ItemModdedEvent>(notification =>
        {
            received = notification;
            count++;
        });
        var payload = new { ownerFormId = 0x14u, itemFormId = 0xDEu, addedModFormIds = new[] { 0x300u }, removedModFormIds = new[] { 0x200u, 0x201u } };
        _channel.Publish("game.item.modded", payload);

        Assert.NotNull(received);
        Assert.Equal(0x14u, received.OwnerFormId);
        Assert.Equal(0xDEu, received.ItemFormId);
        Assert.Equal([0x300u], received.AddedModFormIds);
        Assert.Equal([0x200u, 0x201u], received.RemovedModFormIds);

        subscription.Dispose();
        _channel.Publish("game.item.modded", payload);
        Assert.Equal(1, count);
    }

    [Fact]
    public void ItemModdedAcceptsEmptyModLists()
    {
        ItemModdedEvent? received = null;
        using var subscription = _channel.Subscribe<ItemModdedEvent>(notification => received = notification);
        _channel.Publish("game.item.modded",
            new { ownerFormId = 0x14u, itemFormId = 0xDEu, addedModFormIds = Array.Empty<uint>(), removedModFormIds = Array.Empty<uint>() });

        Assert.NotNull(received);
        Assert.Empty(received.AddedModFormIds);
        Assert.Empty(received.RemovedModFormIds);
    }

    [Fact]
    public void EventNamesAreStable()
    {
        Assert.Equal("game.container.changed", ContainerChangedEvent.EventName);
        Assert.Equal("game.inventory.changed", InventoryChangedEvent.EventName);
        Assert.Equal("game.actor.equip.changed", ActorEquipChangedEvent.EventName);
        Assert.Equal("game.object.loaded", ObjectLoadedEvent.EventName);
        Assert.Equal("game.item.crafted", ItemCraftedEvent.EventName);
        Assert.Equal("game.item.modded", ItemModdedEvent.EventName);
    }

    private void Verify<T>(string name, object nativePayload, T expected) where T : class, IGameEvent
    {
        T? received = null;
        var count = 0;
        using var subscription = _channel.Subscribe<T>(notification =>
        {
            received = notification;
            count++;
        });
        _channel.Publish("unrelated.event", nativePayload);
        Assert.Null(received);
        _channel.Publish(name, nativePayload);
        Assert.Equal(expected, received);
        subscription.Dispose();
        _channel.Publish(name, nativePayload);
        Assert.Equal(1, count);
    }

    public void Dispose()
    {
        Destroy();
    }
}
