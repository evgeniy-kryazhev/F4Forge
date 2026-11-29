using F4Forge.Actors;
using F4Forge.Forms;

namespace F4Forge.Tests;

public sealed class ActorInventoryEquipmentTests
{
    private readonly Actor _actor = Actor.FromHandle(0x1234)!;

    [Fact]
    public void InventoryRejectsMissingItemBeforeCallingTheGame()
    {
        Assert.Throws<ArgumentNullException>(() => _actor.Inventory.GetItemCount(null!));
        Assert.Throws<ArgumentNullException>(() => _actor.Inventory.TryGetItemCount(null!, out _));
    }

    [Fact]
    public void EquipmentRejectsMissingItemBeforeCallingTheGame()
    {
        Assert.Throws<ArgumentNullException>(() => _actor.Equipment.Equip(null!));
        Assert.Throws<ArgumentNullException>(() => _actor.Equipment.Unequip(null!));
    }

    [Fact]
    public void EquipmentRejectsZeroQuantityBeforeCallingTheGame()
    {
        var item = GameForm.FromHandle(0x5678)!;
        Assert.Throws<ArgumentOutOfRangeException>(() => _actor.Equipment.Equip(item, count: 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => _actor.Equipment.Unequip(item, count: 0));
    }
}
